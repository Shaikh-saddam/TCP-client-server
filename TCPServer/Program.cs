using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class TcpServer
{
    static void Main()
    {
        
        try
        {
            // 2. Start TCP Server
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();
            Console.WriteLine("Server is passively listening...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Client Connected");
                Task.Run(() => HandleClient(client));
            }
        }
        catch (Exception ex)
        {

        }
    }

    static void HandleClient(TcpClient client) {
        // 1. Create data collection
        var data = new Dictionary<string, Dictionary<string, int>>()
        {
            { "SetA", new Dictionary<string, int>{{"One",1},{"Two",2}} },
            { "SetB", new Dictionary<string, int>{{"Three",3},{"Four",4}} },
            { "SetC", new Dictionary<string, int>{{"Five",5},{"Six",6}} },
            { "SetD", new Dictionary<string, int>{{"Seven",7},{"Eight",8}} },
            { "SetE", new Dictionary<string, int>{{"Nine",9},{"Ten",10}} }
        };
        try
        {
            using (client)
            {
                NetworkStream stream = client.GetStream();
                // 3. Read message from client
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine("Encrypted message received: " + request);
                request = EncryptDecrypt.Decrypt(request);
                Console.WriteLine("Decrypted message received: " + request);

                // 4. Split received string
                string[] parts = request.Split('-');

                if (parts.Length == 2 &&
                    data.ContainsKey(parts[0]) &&
                    data[parts[0]].ContainsKey(parts[1]))
                {
                    int n = data[parts[0]][parts[1]];

                    // 5. Send time n times
                    for (int i = 0; i < n; i++)
                    {
                        string timeMsg = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                        timeMsg = EncryptDecrypt.Encrypt(timeMsg);
                        byte[] response = Encoding.UTF8.GetBytes(timeMsg);
                        stream.Write(response, 0, response.Length);

                        Thread.Sleep(1000); // 1 second
                    }
                }
                else
                {
                    // 6. Send EMPTY
                    string resp = "EMPTY";
                    resp = EncryptDecrypt.Encrypt(resp);
                    byte[] response = Encoding.UTF8.GetBytes(resp);
                    stream.Write(response, 0, response.Length);
                }
            }
            
        }
        catch (Exception ex)
        {
            
            throw;
        }
        
    }

}
