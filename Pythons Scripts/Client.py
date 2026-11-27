import socket

def start_client():
    target_host = "127.0.0.1"
    target_port = 5000
    client = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    client.connect((target_host, target_port))
    return client

def stop_client(client):
    client.send("whisper: Go To Sleep".encode())

def send_data(client, data):
    # sending data
    client.send(str(data).encode())
    # receiving the data
    response = client.recv(4096)
    print ("here" + response.decode())

    return response