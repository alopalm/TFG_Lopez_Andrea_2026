#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import csv
import socket
import time
import rospy
from datetime import datetime
from geometry_msgs.msg import Point
from std_msgs.msg import Float64MultiArray

UDP_IP = "0.0.0.0"
UDP_PORT = 5005


def main():
    rospy.init_node("udp_to_ros_bridge")

    pub_pos = rospy.Publisher("/unity_hand_target", Point, queue_size=1)
    pub_meta = rospy.Publisher("/unity_hand_target_meta", Float64MultiArray, queue_size=1)

    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.bind((UDP_IP, UDP_PORT))

    sock.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 1024)
    sock.settimeout(0.01)

    log_dir = os.path.expanduser("~/niryo_tracking_logs")
    os.makedirs(log_dir, exist_ok=True)
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    csv_path = os.path.join(log_dir, f"udp_bridge_log_{timestamp}.csv")

    csv_file = open(csv_path, "w", newline="")
    csv_writer = csv.writer(csv_file)
    csv_writer.writerow([
        "seq",
        "t_unity_send",
        "t_ros_recv",
        "latency_udp_s",
        "x", "y", "z",
        "lost_since_prev",
        "lost_total",
        "src_ip"
    ])

    rospy.loginfo(f"Escuchando UDP en {UDP_IP}:{UDP_PORT} y publicando POSICIÓN + METADATOS.")
    rospy.loginfo("--- MODO TELEMETRÍA DE LATENCIA Y ANTI-LAG ACTIVO ---")
    rospy.loginfo(f"CSV bridge: {csv_path}")

    tiempo_ultimo_log = time.time()
    contador_paquetes = 0
    last_seq = None
    lost_packets_total = 0

    try:
        while not rospy.is_shutdown():
            try:
                data = None
                addr = None

                while True:
                    try:
                        packet, address = sock.recvfrom(1024, socket.MSG_DONTWAIT)
                        data = packet
                        addr = address
                    except BlockingIOError:
                        break
                    except socket.error:
                        break

                if data is None:
                    continue

                text = data.decode("utf-8").strip()
                parts = text.split(",")

                if len(parts) != 9:
                    rospy.logwarn_throttle(2, f"Paquete incompleto o corrupto: '{text}'")
                    continue

                seq = int(parts[0])
                t_unity_send = float(parts[1])
                x = float(parts[2])
                y = float(parts[3])
                z = float(parts[4])

                t_ros_recv = rospy.Time.now().to_sec()
                latency_udp_s = t_ros_recv - t_unity_send

                lost_since_prev = 0
                if last_seq is not None and seq > last_seq + 1:
                    lost_since_prev = seq - last_seq - 1
                    lost_packets_total += lost_since_prev
                last_seq = seq

                contador_paquetes += 1

                tiempo_actual = time.time()
                if tiempo_actual - tiempo_ultimo_log >= 5.0:
                    print(
                        f"\r[NUEVO BLOQUE] Desde {addr[0]} | "
                        f"SEQ {seq} | POS -> X: {x:+.3f} Y: {y:+.3f} Z: {z:+.3f} | "
                        f"Lat: {latency_udp_s*1000:.1f} ms | "
                        f"Perdidos acumulados: {lost_packets_total} | "
                        f"Paquetes en estos 5s: {contador_paquetes}"
                    )
                    tiempo_ultimo_log = tiempo_actual
                    contador_paquetes = 0
                else:
                    print(
                        f"\r[STREAMING] SEQ {seq} | POS -> X: {x:+.3f} Y: {y:+.3f} Z: {z:+.3f} | "
                        f"Lat: {latency_udp_s*1000:.1f} ms | Perdidos: {lost_packets_total}",
                        end="",
                        flush=True
                    )

                msg_pos = Point()
                msg_pos.x = x
                msg_pos.y = y
                msg_pos.z = z
                pub_pos.publish(msg_pos)

                msg_meta = Float64MultiArray()
                msg_meta.data = [
                    float(seq),
                    t_unity_send,
                    t_ros_recv,
                    latency_udp_s,
                    float(lost_packets_total)
                ]
                pub_meta.publish(msg_meta)

                csv_writer.writerow([
                    seq,
                    t_unity_send,
                    t_ros_recv,
                    latency_udp_s,
                    x, y, z,
                    lost_since_prev,
                    lost_packets_total,
                    addr[0]
                ])
                csv_file.flush()

            except socket.timeout:
                pass
            except Exception as e:
                print("")
                rospy.logerr(f"Error en bridge UDP->ROS: {e}")

    finally:
        try:
            csv_file.close()
        except Exception:
            pass
        sock.close()
        print("\nSocket cerrado.")


if __name__ == "__main__":
    main()
