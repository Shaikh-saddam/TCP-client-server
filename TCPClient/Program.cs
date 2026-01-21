using System;
using System.Net.Sockets;
using System.Text;

class TcpClientApp
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        Console.Write("Enter message: "); 
        // 1. Send message
        string message = Console.ReadLine(); // Try SetB-Four, SetC-Five, SetX-Test
        message = EncryptDecrypt.Encrypt(message);
        Console.WriteLine("Message Encrypted message is: " + message);

        byte[] data = Encoding.UTF8.GetBytes(message);
        stream.Write(data, 0, data.Length);

        // Console.WriteLine("Sent: " + message);

        // 2. Receive response(s)
        byte[] buffer = new byte[1024];
        int bytesRead;

        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            response = EncryptDecrypt.Decrypt(response);
            Console.WriteLine("Received: " + response);
        }

        client.Close();
    }
}
