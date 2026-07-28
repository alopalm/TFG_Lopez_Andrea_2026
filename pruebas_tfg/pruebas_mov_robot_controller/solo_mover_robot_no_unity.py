from pyniryo import NiryoRobot
import time

robot = NiryoRobot("192.168.1.104")

try:
    print("POSE INICIAL:", robot.get_pose())

    p = robot.get_pose()
    robot.move_pose(p.x + 0.02, p.y, p.z, p.roll, p.pitch, p.yaw)

    time.sleep(2)

    print("POSE FINAL:", robot.get_pose())

finally:
    robot.close_connection()
