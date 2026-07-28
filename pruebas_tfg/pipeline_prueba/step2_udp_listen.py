import socket

UDP_IP = "0.0.0.0"
UDP_PORT = 5055

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
sock.bind((UDP_IP, UDP_PORT))

print(f"Escuchando UDP en {UDP_IP}:{UDP_PORT}")

while True:
    data, addr = sock.recvfrom(4096)
    text = data.decode("utf-8")
    print(f"Recibido desde {addr}: {text}")
