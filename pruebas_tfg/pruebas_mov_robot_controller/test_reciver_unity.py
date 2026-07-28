import socket

UDP_IP = "0.0.0.0"
UDP_PORT = 5005

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

try:
    # Añadimos un tiempo de espera para que no se bloquee para siempre
    sock.settimeout(5.0) 
    sock.bind((UDP_IP, UDP_PORT))
    print(f"Escuchando en {UDP_IP}:{UDP_PORT}...")
    
    while True:
        try:
            data, addr = sock.recvfrom(1024)
            print(f"¡RECIBIDO! desde {addr}: {data.decode('utf-8')}")
        except socket.timeout:
            print("Sigo esperando datos... (asegúrate de que Unity esté en PLAY)")

except Exception as e:
    print(f"Error al abrir el puerto: {e}")
finally:
    sock.close()
