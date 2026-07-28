#!/usr/bin/env python3

import math
import rospy
from geometry_msgs.msg import Point
from niryo_robot_python_ros_wrapper import NiryoRosWrapper


class UnityTargetFollowerLatestOnly:
    def __init__(self):
        rospy.init_node("unity_target_follower_latest_only")

        self.robot = NiryoRosWrapper()

        # Última referencia recibida
        self.last_target_x = None

        # Señal filtrada
        self.filtered_x = None

        # Parámetros
        self.alpha = 0.35
        self.deadband_x = 0.01
        self.max_jump_x = 0.02

        # Pose fija
        self.base_y = 0.0000
        self.base_z = 0.4455
        self.roll = 0.0
        self.pitch = math.pi / 2.0
        self.yaw = 0.0

        # Límites
        self.min_x = 0.15
        self.max_x = 0.35
        self.min_y = -0.25
        self.max_y = 0.05
        self.min_z = 0.35
        self.max_z = 0.55

        rospy.Subscriber("/unity_hand_target", Point, self.target_callback, queue_size=1)

        rospy.loginfo("Nodo unity_target_follower_latest_only iniciado.")
        rospy.loginfo("Escuchando /unity_hand_target ...")

    def target_callback(self, msg):
        self.last_target_x = msg.x

    def apply_ema(self, new_value, prev_filtered, alpha):
        if prev_filtered is None:
            return new_value
        return alpha * new_value + (1.0 - alpha) * prev_filtered

    def clamp(self, value, vmin, vmax):
        return max(vmin, min(value, vmax))

    def in_safe_range(self, x, y, z):
        return (
            self.min_x <= x <= self.max_x and
            self.min_y <= y <= self.max_y and
            self.min_z <= z <= self.max_z
        )

    def run(self):
        try:
            self.robot.calibrate_auto()
            rospy.loginfo("Calibración OK")
        except Exception as e:
            rospy.logwarn(f"Calibración omitida o no necesaria: {e}")

        rate = rospy.Rate(5)

        while not rospy.is_shutdown():
            if self.last_target_x is None:
                rate.sleep()
                continue

            try:
                current_pose = self.robot.get_pose()
                current_x = current_pose.position.x

                self.filtered_x = self.apply_ema(self.last_target_x, self.filtered_x, self.alpha)

                error_x = self.filtered_x - current_x

                if abs(error_x) < self.deadband_x:
                    rate.sleep()
                    continue

                target_x = self.clamp(self.filtered_x, self.min_x, self.max_x)
                target_y = self.base_y
                target_z = self.base_z

                if not self.in_safe_range(target_x, target_y, target_z):
                    rospy.logwarn("Target fuera de rango, se ignora.")
                    rate.sleep()
                    continue

                jump = target_x - current_x
                if abs(jump) > self.max_jump_x:
                    target_x = current_x + self.clamp(jump, -self.max_jump_x, self.max_jump_x)

                rospy.loginfo(
                    f"RAW_X={self.last_target_x:.4f} | "
                    f"FILT_X={self.filtered_x:.4f} | "
                    f"CUR_X={current_x:.4f} | "
                    f"ERR_X={error_x:.4f} | "
                    f"CMD_X={target_x:.4f}"
                )

                self.robot.move_pose(
                    target_x,
                    target_y,
                    target_z,
                    self.roll,
                    self.pitch,
                    self.yaw
                )

            except Exception as e:
                rospy.logerr(f"Error en el bucle de control: {e}")

            rate.sleep()


if __name__ == "__main__":
    try:
        node = UnityTargetFollowerLatestOnly()
        node.run()
    except rospy.ROSInterruptException:
        pass
