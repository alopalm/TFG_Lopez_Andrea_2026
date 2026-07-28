from pyniryo import NiryoRobot
import time

robot = NiryoRobot("192.168.1.104")

try:
    print("Conectado")

    print("Need calibration:", robot.need_calibration())
    print("Learning mode antes:", robot.get_learning_mode())
    print("Joints actuales:", robot.get_joints())

    robot.set_learning_mode(False)
    print("Learning mode despues:", robot.get_learning_mode())

    robot.set_arm_max_velocity(30)
    time.sleep(0.5)

    # mueve a una pose de juntas claramente distinta
    target = [0.3, -0.4, 0.2, 0.0, 0.0, 0.0]
    print("Enviando target:", target)
    robot.move_joints(target)

    time.sleep(2)
    print("Joints finales:", robot.get_joints())

finally:
    robot.close_connection()
    print("Conexión cerrada")
