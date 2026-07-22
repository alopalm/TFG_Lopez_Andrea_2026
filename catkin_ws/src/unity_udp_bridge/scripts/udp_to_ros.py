#!/usr/bin/env python3
import socket
import rospy
import time
from geometry_msgs.msg import Point

UDP_IP = "0.0.0.0"
UDP_PORT = 5005

#!/usr/bin/env python3
import socket
import rospy
import time
from geometry_msgs.msg import Point

UDP_IP = "0.0.0.0"
UDP_PORT = 5005

def main():
    rospy.init_node("udp_to_ros_bridge")

    # Publicamos ÚNICAMENTE la posición en /unity_hand_target
    pub_pos = rospy.Publisher("/unity_hand_target", Point, queue_size=1)
    
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.bind((UDP_IP, UDP_PORT))
    
    # Truco de red para eliminar latencias: Búfer de recepción muy pequeño
    # Al ponerlo a 1024 bytes, el sistema operativo no acumulará minutos de historial
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 1024)
    sock.settimeout(0.01)

    rospy.loginfo(f"Escuchando UDP en {UDP_IP}:{UDP_PORT} y publicando solo POSICIÓN.")
    rospy.loginfo("--- MODO TELEMETRÍA DE LATENCIA Y ANTI-LAG ACTIVO ---")

    # Variables para controlar los logs cada 5 segundos
    tiempo_ultimo_log = time.time()
    contador_paquetes = 0

    while not rospy.is_shutdown():
        try:
            # ── ANTI-LATENCIA CRÍTICO: Vaciar la cola del pasado ──
            # Leemos en bucle rápido hasta quedarnos con el ÚLTIMO paquete que haya llegado
            data = None
            addr = None
            while True:
                try:
                    # MSG_DONTWAIT hace que si no hay más paquetes en cola, salte inmediatamente
                    packet, address = sock.recvfrom(1024, socket.MSG_DONTWAIT)
                    data = packet
                    addr = address
                except BlockingIOError: # Importante: La 'B' va en mayúscula en Python 3
                    break
                except socket.error:
                    break

            # Si en este ciclo de reloj no se ha leído ningún paquete nuevo, continuamos
            if data is None:
                continue

            text = data.decode("utf-8").strip()
            parts = text.split(",")

            # Validamos que lleguen los 7 datos de Unity (aunque ignoremos los giros)
            if len(parts) != 7:
                rospy.logwarn_throttle(2, f"Paquete incompleto o corrupto: '{text}'")
                continue

            # Extraemos EXCLUSIVAMENTE las posiciones (Ignoramos los giros parts[3..6])
            x, y, z = float(parts[0]), float(parts[1]), float(parts[2])
            contador_paquetes += 1

            # ── IMPRESIÓN DINÁMICA / SALTO CADA 5 SEGUNDOS ──
            tiempo_actual = time.time()
            if tiempo_actual - tiempo_ultimo_log >= 5.0:
                # Han pasado 5 segundos: imprimimos los datos finales y hacemos un salto de línea real
                print(f"\r[NUEVO BLOQUE] Desde {addr[0]} | POS -> X: {x:+.3f} Y: {y:+.3f} Z: {z:+.3f} | Paquetes en estos 5s: {contador_paquetes}")
                tiempo_ultimo_log = tiempo_actual
                contador_paquetes = 0
            else:
                # Durante los 5 segundos, se refresca limpiamente en la misma línea
                print(f"\r[STREAMING] POS -> X: {x:+.3f} Y: {y:+.3f} Z: {z:+.3f}", end="", flush=True)

            # Publicamos el mensaje de ROS sin rotaciones
            msg_pos = Point()
            msg_pos.x = x
            msg_pos.y = y
            msg_pos.z = z
            pub_pos.publish(msg_pos)

        except socket.timeout:
            pass
        except Exception as e:
            print("") 
            rospy.logerr(f"Error en bridge UDP->ROS: {e}")

    sock.close()
    print("\nSocket cerrado.")

if __name__ == "__main__":
    main()
