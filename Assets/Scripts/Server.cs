using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Unity.VisualScripting;

public class Server
{
    private TcpListener listener; 
    private List<TcpClient> clients = new List<TcpClient>();
    private bool isStopping = false;
    
    public static List<float> listOfXY;
    public static bool ClientConnected = false;
    
    public List<List<float>> referenceFrames = new List<List<float>>();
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
                Debug.Log("Message Received " + message);

                if (message == "reference_reset")
                {
                    referenceFrames.Clear();
                }
                else if (message.StartsWith("REFERENCE:"))
                {
                    string koordinates = message.Substring(10);
                    SplitIntoKoordinates koorSplitter = new SplitIntoKoordinates();
                    referenceFrames.Add(koorSplitter.SplitString(koordinates));
                }
                else                
                {SplitIntoKoordinates koorSplitter = new SplitIntoKoordinates();
                listOfXY = koorSplitter.SplitString(message);}
                
                if (message == "whisper: Go To Sleep")
                {
                    DisconnectClient(stream, client);
                    break;
                }
                
                byte[] response = Encoding.UTF8.GetBytes("Echo: " + message); 
                stream.Write(response, 0, response.Length);
            }
        }
        catch (Exception e) 
        { 
            Debug.Log("Error communication with client: " + e.Message);
        }
    }

    private void DisconnectClient(NetworkStream stream, TcpClient client)
    {
        stream.Close(); 
        client.Close(); 
        clients.Remove(client); 
        Debug.Log("Client Disconnected");
        ClientConnected = false;
    }
}

