using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class Server
{
    private TcpListener listener; 
    private List<TcpClient> clients = new List<TcpClient>();
    private bool isStopping = false;
    
    public static List<float> listOfXY;
    public static bool ClientConnected = false;
        
    public void Start(int port)
    { 
        IPAddress ipAddress = IPAddress.Parse("127.0.0.1"); 
        listener = new TcpListener(ipAddress, port); 
        listener.Start(); 
        Debug.Log("Server Started, Waiting for Client on Address: " + ipAddress); 
        Thread acceptThread = new Thread(AcceptClients); 
        acceptThread.Start();
    }

    public void Stop()
    {
        isStopping = true;
        listener.Stop();
        Debug.Log("Server Stopped");
    }
    
    private void AcceptClients() 
    { 
        while(true) 
        { 
            try 
            { 
                TcpClient client = listener.AcceptTcpClient(); 
                clients.Add(client); Debug.Log("Client Connected");
                ClientConnected = true;
                Thread clientThread = new Thread(() => HandleClient(client)); 
                clientThread.Start();
            }
            catch (Exception e) 
            {
                if (!isStopping)
                {
                    Debug.Log("ERROR: " + e.Message);   
                }
            }
        }
    } 
    private void HandleClient(TcpClient client) 
    { 
        NetworkStream stream = client.GetStream(); 
        byte[] buffer = new byte[1024]; 
        int bytesRead;
        try 
        { 
            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0) 
            { 
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead); 
                //Debug.Log("Message Received " + message);
                
                if (message == "whisper: Go To Sleep")
                {
                    DisconnectClient(stream, client);
                    break;
                }
                
                SplitIntoKoordinates koorSplitter = new SplitIntoKoordinates();
                listOfXY = koorSplitter.SplitString(message);
                
                byte[] response = Encoding.UTF8.GetBytes("Echo: " + message); 
                stream.Write(response, 0, response.Length);
                
                if (StartUp.nextSceneMessage == "New scene")
                {
                    string newMessage = StartUp.nextSceneMessage;
                    byte[] newResponse = Encoding.UTF8.GetBytes("Echo: " + newMessage); 
                    stream.Write(newResponse, 0, newResponse.Length);
                }
                if (CheckPointScript.findAngleMessage == "Find angle")
                {
                    string newMessage = "Angle";
                    byte[] newResponse = Encoding.UTF8.GetBytes(newMessage + ":"); 
                    stream.Write(newResponse, 0, newResponse.Length);
                }
            }
        }
        catch (Exception e) 
        { 
            Debug.Log("Error communication with client: " + e.Message);
        }
    }

    private void DisconnectClient(NetworkStream stream, TcpClient client)
    {
        RunPython.KillProcess();
        stream.Close(); 
        client.Close(); 
        clients.Remove(client); 
        Debug.Log("Client Disconnected");
        ClientConnected = false;
    }
}

