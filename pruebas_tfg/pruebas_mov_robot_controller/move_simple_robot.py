import socket
import time
from pyniryo import NiryoRobot

UDP_IP = "0.0.0.0"
UDP_PORT = 5005
ROBOT_IP = "192.168.1.101"

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
robot = None

ALPHA = 0.60
MOVE_DELAY = 0.02
MIN_DELTA_MOVE = 0.002

BASE_Y = 0.0000
BASE_Z = 0.4455

target_x = None
filtered_x = None
last_sent_x = None

def in_safe_range(x, y, z):
    if not (0.15 <= x <= 0.45):
        print(f"NSOCKET [SEGURIDAD] X fuera de rango: {x}")
        return False
    if not (-0.25 <= y <= 0.05):
        print(f"NSOCKET [SEGURIDAD] Y fuera de rango: {y}")
        return False
    if not (0.35 <= z <= 0.55):
        print(f"NSOCKET [SEGURIDAD] Z fuera de rango: {z}")
        return False
    return True

def apply_ema(new_value, prev_filtered, alpha):
    if prev_filtered is None:
        return new_value
    return alpha * new_value + (1.0 - alpha) * prev_filtered

try:
    robot = NiryoRobot(ROBOT_IP)
    print(f"NSOCKET Conectado con robot en {ROBOT_IP}")

    try:
        robot.calibrate_auto()
        print("NSOCKET Calibración OK")
    except Exception as e:
        print(f"NSOCKET Calibración omitida o no necesaria: {e}")

    sock.settimeout(MOVE_DELAY)
    sock.bind((UDP_IP, UDP_PORT))
    print(f"NSOCKET Escuchando en {UDP_IP}:{UDP_PORT}...")
    print(f"NSOCKET EMA alpha={ALPHA}")
    print(f"NSOCKET BASE FIJA -> y={BASE_Y:.4f}, z={BASE_Z:.4f}")

    while True:
        try:
            data, addr = sock.recvfrom(1024)
            text = data.decode("utf-8").strip()

            parts = text.split(",")
            if len(parts) != 3:
                print("NSOCKET ERROR formato inválido")
                continue

            x = float(parts[0])
            unity_y = float(parts[1])
            unity_z = float(parts[2])

            target_x = x

            print(f"NSOCKET RAW desde {addr}: {text}")
            print(f"NSOCKET UNITY -> x={x:.4f}, y={unity_y:.4f}, z={unity_z:.4f}")

        except socket.timeout:
            pass

        if target_x is None:
            continue

        filtered_x = apply_ema(target_x, filtered_x, ALPHA)

        target_y = BASE_Y
        target_z = BASE_Z

        if not in_safe_range(filtered_x, target_y, target_z):
            print("NSOCKET Pose filtrada bloqueada por seguridad")
            continue

        if last_sent_x is not None and abs(filtered_x - last_sent_x) < MIN_DELTA_MOVE:
            print(f"NSOCKET EMA_X={filtered_x:.4f} cambio pequeño, no muevo")
            continue

        current = robot.get_pose()

        print("NSOCKET ------------------------------------------")
        print(f"NSOCKET TARGET_X_RAW  -> {target_x:.4f}")
        print(f"NSOCKET TARGET_X_EMA  -> {filtered_x:.4f}")
        print(f"NSOCKET CURRENT_POSE  -> {current}")
        print(f"NSOCKET MOVE X EMA    -> x={filtered_x:.4f}, y={target_y:.4f}, z={target_z:.4f}")
        print("NSOCKET ------------------------------------------")

        robot.move_pose(
            filtered_x,
            target_y,
            target_z,
            current.roll,
            current.pitch,
            current.yaw
        )

        last_sent_x = filtered_x
        print("NSOCKET MOVE_POSE OK")

        time.sleep(MOVE_DELAY)

except Exception as e:
    print(f"NSOCKET Error general: {e}")

finally:
    sock.close()
    if robot is not None:
        robot.close_connection()
    print("NSOCKET Cerrado")
