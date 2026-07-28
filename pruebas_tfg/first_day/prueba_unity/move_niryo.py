from pyniryo import NiryoRobot
import sys
import time

ROBOT_IP = "192.168.1.104"

def main():
    if len(sys.argv) != 7:
        print("ERROR: expected 6 joint values")
        sys.exit(1)

    try:
        joints = [float(x) for x in sys.argv[1:7]]
        print("Target joints:", joints)

        robot = NiryoRobot(ROBOT_IP)
        print("Connected")

        print("Current joints:", robot.get_joints())
        robot.set_learning_mode(False)
        robot.move_joints(joints)
        time.sleep(2)
        print("Final joints:", robot.get_joints())

        robot.close_connection()
        print("Done")
        sys.exit(0)

    except Exception as e:
        print("ERROR:", str(e))
        try:
            robot.close_connection()
        except:
            pass
        sys.exit(2)

if __name__ == "__main__":
    main()
