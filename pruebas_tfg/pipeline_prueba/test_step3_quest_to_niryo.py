import socket
import json
import time
from pyniryo import NiryoRobot

ROBOT_IP = "192.168.1.104"
UDP_IP = "0.0.0.0"
UDP_PORT = 5055

robot = None

def connect_robot():
    global robot
    robot = NiryoRobot(ROBOT_IP)
    print(f"Conectado con robot en {ROBOT_IP}")

    try:
        robot.calibrate_auto()
        print("Calibración OK")
    except Exception as e:
        print(f"Calibración omitida o no necesaria: {e}")

    try:
        robot.clear_collision_detected()
        print("Colisión limpiada")
    except Exception as e:
        print(f"No hizo falta limpiar colisión o no está disponible: {e}")

    time.sleep(1)

def handle_message(msg):
    cmd = msg.get("cmd")

    if cmd == "move_joints":
        j1 = float(msg["j1"])
        j2 = float(msg["j2"])
        j3 = float(msg["j3"])
        j4 = float(msg["j4"])
        j5 = float(msg["j5"])
        j6 = float(msg["j6"])

        print(f"MOVE_JOINTS -> {j1}, {j2}, {j3}, {j4}, {j5}, {j6}")
        robot.move_joints(j1, j2, j3, j4, j5, j6)
        print("MOVE_JOINTS OK")

    elif cmd == "move_pose":
        x = float(msg["x"])
        y = float(msg["y"])
        z = float(msg["z"])
        roll = float(msg["roll"])
        pitch = float(msg["pitch"])
        yaw = float(msg["yaw"])

        print(f"MOVE_POSE -> x={x}, y={y}, z={z}, roll={roll}, pitch={pitch}, yaw={yaw}")
        robot.move_pose(x, y, z, roll, pitch, yaw)
        print("MOVE_POSE OK")

    else:
        print(f"Comando desconocido: {cmd}")

def main():
    connect_robot()

    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.bind((UDP_IP, UDP_PORT))

    print(f"Escuchando UDP en {UDP_IP}:{UDP_PORT}")

    try:
        while True:
            data, addr = sock.recvfrom(4096)
            text = data.decode("utf-8")
            print(f"Recibido desde {addr}: {text}")

            try:
                msg = json.loads(text)
                handle_message(msg)
            except Exception as e:
                print(f"ERROR procesando mensaje: {e}")

    finally:
        sock.close()
        if robot is not None:
            robot.close_connection()
            print("Conexión cerrada")

if __name__ == "__main__":
    main()
