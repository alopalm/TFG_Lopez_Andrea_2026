#!/usr/bin/env python3

# ============================================================
# Teleoperación Ned 2 — Perfil Robusto con Freno Progresivo
# Escucha los tópicos del puente UDP -> Control por velocidad continuo
# ============================================================

import rospy
import math
from geometry_msgs.msg import Point
from niryo_robot_python_ros_wrapper import NiryoRosWrapper
import roslib.message

class UnityTopicFollowerRobust:
    def __init__(self):
        rospy.init_node("unity_jog_follower_3d")

        self.robot = NiryoRosWrapper()

        self.last_x = None
        self.last_y = None
        self.last_z = None

        self.filt_x = None
        self.filt_y = None
        self.filt_z = None

        # ── AJUSTES DE ROBUSTEZ ──────────────────────────
        self.alpha = 0.15          # Filtro suave
        self.deadband = 0.008      # Zona muerta (8mm)
        self.max_shift = 0.008     # Límite de velocidad
        self.control_hz = 15.0     # Frecuencia
        self.kp = 0.3              # Freno progresivo al acercarse al objetivo

        # ── Límites cartesianos (NiryoStudio Home) ───────
        self.lim = {
            "x": (0.10, 0.35),  
            "y": (-0.18, 0.18), 
            "z": (0.15, 0.38),  
        }

        rospy.loginfo("Esperando servicios de Jog del Niryo...")
        rospy.wait_for_service("/niryo_robot/jog_interface/jog_shift_commander")
        rospy.wait_for_service("/niryo_robot/jog_interface/enable")

        jog_cls    = roslib.message.get_service_class("niryo_robot_arm_commander/JogShift")
        enable_cls = roslib.message.get_service_class("niryo_robot_msgs/SetBool")

        self.jog_srv    = rospy.ServiceProxy("/niryo_robot/jog_interface/jog_shift_commander", jog_cls)
        self.enable_srv = rospy.ServiceProxy("/niryo_robot/jog_interface/enable", enable_cls)

        rospy.Subscriber("/unity_hand_target", Point, self.cb_target_pos, queue_size=1)
        rospy.loginfo("Suscrito a /unity_hand_target.")

    def cb_target_pos(self, msg):
        self.last_x = msg.x
        self.last_y = msg.y
        self.last_z = msg.z

    def ema(self, new, prev, alpha):
        if prev is None: return new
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
            if hasattr(req, 'value'): req.value = enable
            elif hasattr(req, 'data'): req.data = enable
            self.enable_srv(req)
            return True
        except:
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
        except Exception as e:
            return False

    def run(self):
        try:
            self.robot.calibrate_auto()
        except:
            pass

        if not self.set_jog(True):
            return

        rate = rospy.Rate(self.control_hz)
        rospy.loginfo(">> BUCLE DE TELEOPERACIÓN INICIADO (FRENO ACTIVO) <<")

        # Variable para controlar si ya hemos frenado los motores
        esta_frenado = False 

        while not rospy.is_shutdown():
            if self.last_x is None:
                rate.sleep()
                continue

            try:
                self.filt_x = self.ema(self.last_x, self.filt_x, self.alpha)
                self.filt_y = self.ema(self.last_y, self.filt_y, self.alpha)
                self.filt_z = self.ema(self.last_z, self.filt_z, self.alpha)

                pose = self.robot.get_pose()
                cx, cy, cz = pose.position.x, pose.position.y, pose.position.z

                # Calculamos distancia
                ex = self.filt_x - cx
                ey = self.filt_y - cy
                ez = self.filt_z - cz

                # --- FRENO PROGRESIVO ---
                ex *= self.kp
                ey *= self.kp
                ez *= self.kp

                # Zona muerta
                if abs(ex) < self.deadband: ex = 0.0
                if abs(ey) < self.deadband: ey = 0.0
                if abs(ez) < self.deadband: ez = 0.0

                # --- CLAVAR FRENOS SI ESTÁ EN EL SITIO O EL BOTÓN ESTÁ SUELTO ---
                if ex == 0.0 and ey == 0.0 and ez == 0.0:
                    if not esta_frenado:
                        self.jog_shift(0.0, 0.0, 0.0)
                        esta_frenado = True
                        
                    print(f"\r[ESTÁTICO] Target: ({self.last_x:+.3f}, {self.last_y:+.3f}, {self.last_z:+.3f}) | Robot: ({cx:.3f}, {cy:.3f}, {cz:.3f})", end="", flush=True)
                    rate.sleep()
                    continue

                # Si llegamos aquí, hay movimiento
                esta_frenado = False

                dx = self.clamp(ex, -self.max_shift, self.max_shift)
                dy = self.clamp(ey, -self.max_shift, self.max_shift)
                dz = self.clamp(ez, -self.max_shift, self.max_shift)

                if not self.in_limits(cx + dx, cy + dy, cz + dz):
                    print(f"\n[LÍMITE ALCANZADO] Freno automático en: X={cx+dx:.3f} Y={cy+dy:.3f} Z={cz+dz:.3f}")
                    if not esta_frenado:
                        self.jog_shift(0.0, 0.0, 0.0)
                        esta_frenado = True
                    rate.sleep()
                    continue

                print(f"\r[Moviendo] dx: {dx:+.4f} dy: {dy:+.4f} dz: {dz:+.4f} | Error: {math.sqrt(ex**2 + ey**2 + ez**2):.3f}m", end="", flush=True)
                self.jog_shift(dx, dy, dz)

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
