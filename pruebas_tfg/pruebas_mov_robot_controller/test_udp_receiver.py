import socket

UDP_IP = "0.0.0.0"
UDP_PORT = 5005

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

try:
    sock.settimeout(5.0)
    sock.bind((UDP_IP, UDP_PORT))
    print(f"NSOCKET Escuchando en {UDP_IP}:{UDP_PORT}...")

    while True:
        try:
            data, addr = sock.recvfrom(1024)
            text = data.decode("utf-8")
            print(f"NSOCKET RECIBIDO desde {addr}: {text}")
        except socket.timeout:
            print("NSOCKET Sigo esperando datos...")

except Exception as e:
    print(f"NSOCKET Error al abrir el puerto: {e}")

finally:
    sock.close()
    print("NSOCKET Socket cerrado")
