import socket

UDP_IP = "0.0.0.0"
UDP_PORT = 5005

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

def convert_unity_to_niryo(x, y, z):
    niryo_x = x
    niryo_y = y
    niryo_z = z
    return niryo_x, niryo_y, niryo_z

try:
    sock.settimeout(5.0)
    sock.bind((UDP_IP, UDP_PORT))
    print(f"NSOCKET Escuchando en {UDP_IP}:{UDP_PORT}...")

    while True:
        try:
            data, addr = sock.recvfrom(1024)
            text = data.decode("utf-8").strip()

            print(f"NSOCKET RAW desde {addr}: {text}")

            parts = text.split(",")
            if len(parts) != 3:
                print("NSOCKET ERROR formato inválido, esperaba x,y,z")
                continue

            ux = float(parts[0])
            uy = float(parts[1])
            uz = float(parts[2])

            nx, ny, nz = convert_unity_to_niryo(ux, uy, uz)

            print("NSOCKET ------------------------------------------")
            print(f"NSOCKET UNITY -> x={ux:.4f}, y={uy:.4f}, z={uz:.4f}")
            print(f"NSOCKET NIRYO -> x={nx:.4f}, y={ny:.4f}, z={nz:.4f}")
            print("NSOCKET ------------------------------------------")

        except socket.timeout:
            print("NSOCKET Sigo esperando datos...")

except Exception as e:
    print(f"NSOCKET Error al abrir el puerto: {e}")

finally:
    sock.close()
    print("NSOCKET Socket cerrado")
