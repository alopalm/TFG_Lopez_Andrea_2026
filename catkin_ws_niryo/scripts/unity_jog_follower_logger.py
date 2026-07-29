#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import csv
import math
import rospy
import roslib.message
from datetime import datetime
from geometry_msgs.msg import Point
from niryo_robot_python_ros_wrapper import NiryoRosWrapper

class UnityTopicFollowerRobust:
    def __init__(self):
        rospy.init_node("unity_jog_follower_3d_logger")

        self.robot = NiryoRosWrapper()

        self.last_x = None
        self.last_y = None
        self.last_z = None

        self.filt_x = None
        self.filt_y = None
        self.filt_z = None

        self.alpha = rospy.get_param("~alpha", 0.15)
        self.deadband = rospy.get_param("~deadband", 0.008)
        self.max_shift = rospy.get_param("~max_shift", 0.008)
        self.control_hz = rospy.get_param("~control_hz", 15.0)
        self.kp = rospy.get_param("~kp", 0.3)

        self.lim = {
            "x": (0.10, 0.35),
            "y": (-0.18, 0.18),
            "z": (0.15, 0.38),
        }

        self.start_time = rospy.Time.now().to_sec()
        self.sample_idx = 0

        default_dir = os.path.expanduser("~/niryo_tracking_logs")
        self.log_dir = rospy.get_param("~log_dir", default_dir)
        os.makedirs(self.log_dir, exist_ok=True)

        timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
        self.csv_path = os.path.join(self.log_dir, f"tracking_log_{timestamp}.csv")
        self.csv_file = open(self.csv_path, "w", newline="")
        self.csv_writer = csv.writer(self.csv_file)

        self.csv_writer.writerow([
            "sample_idx",
            "t_ros",
            "t_rel",
            "target_x_raw", "target_y_raw", "target_z_raw",
            "target_x_filt", "target_y_filt", "target_z_filt",
            "robot_x", "robot_y", "robot_z",
            "error_x_raw", "error_y_raw", "error_z_raw",
            "error_norm_raw",
            "control_error_x", "control_error_y", "control_error_z",
            "dx_cmd", "dy_cmd", "dz_cmd",
            "jog_applied",
            "in_deadband",
            "at_limits",
            "is_static"
        ])

        rospy.loginfo(f"CSV de seguimiento: {self.csv_path}")

        rospy.loginfo("Esperando servicios de Jog del Niryo...")
        rospy.wait_for_service("/niryo_robot/jog_interface/jog_shift_commander")
        rospy.wait_for_service("/niryo_robot/jog_interface/enable")

        jog_cls = roslib.message.get_service_class("niryo_robot_arm_commander/JogShift")
        enable_cls = roslib.message.get_service_class("niryo_robot_msgs/SetBool")

        self.jog_srv = rospy.ServiceProxy("/niryo_robot/jog_interface/jog_shift_commander", jog_cls)
        self.enable_srv = rospy.ServiceProxy("/niryo_robot/jog_interface/enable", enable_cls)

        rospy.Subscriber("/unity_hand_target", Point, self.cb_target_pos, queue_size=1)
        rospy.loginfo("Suscrito a /unity_hand_target.")

        rospy.on_shutdown(self.on_shutdown)

    def cb_target_pos(self, msg):
        self.last_x = msg.x
        self.last_y = msg.y
        self.last_z = msg.z

    def ema(self, new, prev, alpha):
        if prev is None:
            return new
        return alpha * new + (1.0 - alpha) * prev

    def clamp(self, v, vmin, vmax):
        return max(vmin, min(v, vmax))

    def in_limits(self, x, y, z):
        return (
            self.lim["x"][0] <= x <= self.lim["x"][1] and
            self.lim["y"][0] <= y <= self.lim["y"][1] and
            self.lim["z"][0] <= z <= self.lim["z"][1]
        )

    def set_jog(self, enable):
        try:
            req = self.enable_srv.request_class()
            if hasattr(req, "value"):
                req.value = enable
            elif hasattr(req, "data"):
                req.data = enable
            self.enable_srv(req)
            return True
        except Exception:
            try:
                self.enable_srv(enable)
                return True
            except Exception as e:
                rospy.logerr(f"Error crítico al activar Jog: {e}")
                return False

    def jog_shift(self, dx, dy, dz):
        try:
            req = self.jog_srv.request_class()
            req.cmd = 2
            req.shift_values = [float(dx), float(dy), float(dz), 0.0, 0.0, 0.0]
            resp = self.jog_srv(req)
            return resp.status == 1
        except Exception:
            return False

    def write_row(
        self, t_ros, t_rel,
        tx_raw, ty_raw, tz_raw,
        tx_f, ty_f, tz_f,
        cx, cy, cz,
        ex_raw, ey_raw, ez_raw, e_norm_raw,
        ex_ctrl, ey_ctrl, ez_ctrl,
        dx, dy, dz,
        jog_applied, in_deadband, at_limits, is_static
    ):
        self.csv_writer.writerow([
            self.sample_idx,
            t_ros,
            t_rel,
            tx_raw, ty_raw, tz_raw,
            tx_f, ty_f, tz_f,
            cx, cy, cz,
            ex_raw, ey_raw, ez_raw,
            e_norm_raw,
            ex_ctrl, ey_ctrl, ez_ctrl,
            dx, dy, dz,
            int(jog_applied),
            int(in_deadband),
            int(at_limits),
            int(is_static)
        ])
        self.sample_idx += 1

    def on_shutdown(self):
        try:
            self.set_jog(False)
        except Exception:
            pass
        try:
            if hasattr(self, "csv_file") and self.csv_file:
                self.csv_file.close()
                rospy.loginfo(f"CSV guardado en: {self.csv_path}")
        except Exception as e:
            rospy.logwarn(f"No se pudo cerrar el CSV correctamente: {e}")

    def run(self):
        try:
            self.robot.calibrate_auto()
        except Exception:
            pass

        if not self.set_jog(True):
            return

        rate = rospy.Rate(self.control_hz)
        rospy.loginfo(">> BUCLE DE TELEOPERACIÓN INICIADO (LOGGING ACTIVO) <<")

        esta_frenado = False

        while not rospy.is_shutdown():
            if self.last_x is None:
                rate.sleep()
                continue

            try:
                t_ros = rospy.Time.now().to_sec()
                t_rel = t_ros - self.start_time

                tx_raw = self.last_x
                ty_raw = self.last_y
                tz_raw = self.last_z

                self.filt_x = self.ema(tx_raw, self.filt_x, self.alpha)
                self.filt_y = self.ema(ty_raw, self.filt_y, self.alpha)
                self.filt_z = self.ema(tz_raw, self.filt_z, self.alpha)

                tx_f = self.filt_x
                ty_f = self.filt_y
                tz_f = self.filt_z

                pose = self.robot.get_pose()
                cx, cy, cz = pose.position.x, pose.position.y, pose.position.z

                ex_raw = tx_f - cx
                ey_raw = ty_f - cy
                ez_raw = tz_f - cz
                e_norm_raw = math.sqrt(ex_raw**2 + ey_raw**2 + ez_raw**2)

                ex_ctrl = ex_raw * self.kp
                ey_ctrl = ey_raw * self.kp
                ez_ctrl = ez_raw * self.kp

                in_deadband = False
                if abs(ex_ctrl) < self.deadband:
                    ex_ctrl = 0.0
                if abs(ey_ctrl) < self.deadband:
                    ey_ctrl = 0.0
                if abs(ez_ctrl) < self.deadband:
                    ez_ctrl = 0.0

                if ex_ctrl == 0.0 and ey_ctrl == 0.0 and ez_ctrl == 0.0:
                    in_deadband = True

                dx = 0.0
                dy = 0.0
                dz = 0.0
                jog_applied = False
                at_limits = False
                is_static = False

                if in_deadband:
                    is_static = True
                    if not esta_frenado:
                        jog_applied = self.jog_shift(0.0, 0.0, 0.0)
                        esta_frenado = True

                    self.write_row(
                        t_ros, t_rel,
                        tx_raw, ty_raw, tz_raw,
                        tx_f, ty_f, tz_f,
                        cx, cy, cz,
                        ex_raw, ey_raw, ez_raw, e_norm_raw,
                        ex_ctrl, ey_ctrl, ez_ctrl,
                        dx, dy, dz,
                        jog_applied, in_deadband, at_limits, is_static
                    )

                    print(
                        f"\r[ESTÁTICO] Target filt: ({tx_f:+.3f}, {ty_f:+.3f}, {tz_f:+.3f}) | "
                        f"Robot: ({cx:.3f}, {cy:.3f}, {cz:.3f}) | Error raw: {e_norm_raw:.4f} m",
                        end="", flush=True
                    )
                    rate.sleep()
                    continue

                esta_frenado = False

                dx = self.clamp(ex_ctrl, -self.max_shift, self.max_shift)
                dy = self.clamp(ey_ctrl, -self.max_shift, self.max_shift)
                dz = self.clamp(ez_ctrl, -self.max_shift, self.max_shift)

                if not self.in_limits(cx + dx, cy + dy, cz + dz):
                    at_limits = True
                    is_static = True
                    if not esta_frenado:
                        jog_applied = self.jog_shift(0.0, 0.0, 0.0)
                        esta_frenado = True

                    self.write_row(
                        t_ros, t_rel,
                        tx_raw, ty_raw, tz_raw,
                        tx_f, ty_f, tz_f,
                        cx, cy, cz,
                        ex_raw, ey_raw, ez_raw, e_norm_raw,
                        ex_ctrl, ey_ctrl, ez_ctrl,
                        0.0, 0.0, 0.0,
                        jog_applied, in_deadband, at_limits, is_static
                    )

                    print(
                        f"\n[LÍMITE ALCANZADO] X={cx+dx:.3f} Y={cy+dy:.3f} Z={cz+dz:.3f} | "
                        f"Error raw: {e_norm_raw:.4f} m"
                    )
                    rate.sleep()
                    continue

                jog_applied = self.jog_shift(dx, dy, dz)

                self.write_row(
                    t_ros, t_rel,
                    tx_raw, ty_raw, tz_raw,
                    tx_f, ty_f, tz_f,
                    cx, cy, cz,
                    ex_raw, ey_raw, ez_raw, e_norm_raw,
                    ex_ctrl, ey_ctrl, ez_ctrl,
                    dx, dy, dz,
                    jog_applied, in_deadband, at_limits, is_static
                )

                print(
                    f"\r[Moviendo] dx: {dx:+.4f} dy: {dy:+.4f} dz: {dz:+.4f} | "
                    f"Error raw: {e_norm_raw:.4f} m",
                    end="", flush=True
                )

            except Exception as e:
                print("")
                rospy.logerr(f"Error en bucle: {e}")

            rate.sleep()

        self.set_jog(False)

if __name__ == "__main__":
    try:
        node = UnityTopicFollowerRobust()
        node.run()
    except rospy.ROSInterruptException:
        pass
