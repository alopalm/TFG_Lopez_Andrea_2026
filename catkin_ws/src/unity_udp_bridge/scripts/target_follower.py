#!/usr/bin/env python3
import rospy
from geometry_msgs.msg import Point

# Wrapper ROS de Niryo
from niryo_robot_python_ros_wrapper.ros_wrapper import NiryoRosWrapper
from niryo_robot_utils.dataclasses.Pose import PoseObject


class UnityTargetFollower:
    def __init__(self):
        rospy.init_node("unity_target_follower")

        # Robot
        self.robot = NiryoRosWrapper()

        # Última referencia recibida desde Unity
        self.last_target = None

        # Pose cartesiana fija base
        self.base_y = 0.0000
        self.base_z = 0.4455

        # Orientación fija del TCP
        self.roll = 0.0
        self.pitch = 1.57
        self.yaw = 0.0

        # Parámetros de control
        self.control_hz = 10.0
        self.max_step_x = 0.01      # máximo cambio en X por ciclo
        self.deadband_x = 0.003     # si el error es menor, no corregimos
        self.alpha = 0.4            # suavizado de la referencia

        self.filtered_x = None

        # Suscriptor al target procedente de Unity
        rospy.Subscriber("/unity_hand_target", Point, self.target_callback, queue_size=1)

        rospy.loginfo("unity_target_follower listo. Esperando /unity_hand_target ...")

    def target_callback(self, msg):
        self.last_target = msg.x

    def apply_ema(self, new_value, prev_value, alpha):
        if prev_value is None:
            return new_value
        return alpha * new_value + (1.0 - alpha) * prev_value

    def clamp(self, value, vmin, vmax):
        return max(vmin, min(value, vmax))

    def in_safe_range(self, x, y, z):
        if not (0.15 <= x <= 0.45):
            rospy.logwarn(f"X fuera de rango: {x:.4f}")
            return False
        if not (-0.25 <= y <= 0.05):
            rospy.logwarn(f"Y fuera de rango: {y:.4f}")
            return False
        if not (0.35 <= z <= 0.55):
            rospy.logwarn(f"Z fuera de rango: {z:.4f}")
            return False
        return True

    def run(self):
        rate = rospy.Rate(self.control_hz)

        while not rospy.is_shutdown():
            if self.last_target is None:
                rate.sleep()
                continue

            # Suavizamos la X recibida
            self.filtered_x = self.apply_ema(self.last_target, self.filtered_x, self.alpha)

            try:
                # Leer pose actual del robot
                current_pose = self.robot.get_pose()

                # Error solo en X
                error_x = self.filtered_x - current_pose.x

                # Si el error es muy pequeño, no hacemos nada
                if abs(error_x) < self.deadband_x:
                    rate.sleep()
                    continue

                # Paso incremental limitado
                step_x = self.clamp(error_x, -self.max_step_x, self.max_step_x)

                # Nuevo objetivo pequeño, no el target final completo
                target_x = current_pose.x + step_x
                target_y = self.base_y
                target_z = self.base_z

                if not self.in_safe_range(target_x, target_y, target_z):
                    rate.sleep()
                    continue

                rospy.loginfo(
                    f"RAW_X={self.last_target:.4f} | FILT_X={self.filtered_x:.4f} | "
                    f"CUR_X={current_pose.x:.4f} | ERR_X={error_x:.4f} | STEP_X={step_x:.4f}"
                )

                # Construimos pose objetivo incremental
                pose = PoseObject(
                    x=target_x,
                    y=target_y,
                    z=target_z,
                    roll=self.roll,
                    pitch=self.pitch,
                    yaw=self.yaw
                )

                # Movimiento pequeño hacia el último target
                self.robot.move(pose)

            except Exception as e:
                rospy.logerr(f"Error en control: {e}")

            rate.sleep()


if __name__ == "__main__":
    try:
        follower = UnityTargetFollower()
        follower.run()
    except rospy.ROSInterruptException:
        pass
