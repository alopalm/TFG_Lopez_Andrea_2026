from pyniryo import NiryoRobot
import time

robot = NiryoRobot("192.168.1.104")

try:
    print("Conectado")
    
    # juntas muy conservadoras (dentro de límites del Ned2)
    joints_safe = [0.0, 0.3, 0.4, 0.0, 0.0, 0.3]
    
    print("Juntas actuales:", robot.get_joints())
    print("Enviando:", joints_safe)
    
    robot.move_joints(joints_safe)
    time.sleep(2)
    
    print("Juntas finales:", robot.get_joints())
    
finally:
    robot.close_connection()
