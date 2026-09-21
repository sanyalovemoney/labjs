using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

public class Client
{
    public static void Run()
    {
        Console.WriteLine("Клієнт [Метеостанція] запускається...");
        TcpClient client = new TcpClient("127.0.0.1", 5050);
        NetworkStream stream = client.GetStream();

        string stationId = "WS-UA09"; 
        float temperature = 24.5f;
        float humidity = 58.2f;
        float pressure = 1011.5f;
        byte[] password = { 1, 2, 3, 4, 5, 6 }; 

        byte[] packet;

        // Формуємо бінарний пакет у пам'яті
        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter writer = new BinaryWriter(ms))
        {
            writer.Write((byte)1);      
            writer.Write(password);     
            
            byte[] idBytes = Encoding.ASCII.GetBytes(stationId);
            writer.Write((byte)idBytes.Length); 
            writer.Write(idBytes);             
            
            writer.Write(temperature);  
            writer.Write(humidity);     
            writer.Write(pressure);    

            packet = ms.ToArray();
        }

        ushort packetLength = (ushort)packet.Length;
        byte[] lengthPrefix = BitConverter.GetBytes(packetLength);

        stream.Write(lengthPrefix, 0, lengthPrefix.Length);
        stream.Write(packet, 0, packet.Length);

        byte[] ack = new byte[2];
        int total = 0;
        while (total < ack.Length)
        {
            int read = stream.Read(ack, total, ack.Length - total);
            if (read == 0) throw new Exception("З'єднання розірвано сервером");
            total += read;
        }

        if (ack[1] == 1)
            Console.WriteLine("ACK від сервера: Дані успішно прийнято (Авторизація успішна)!");
        else
            Console.WriteLine("ACK від сервера: Помилка авторизації!");

        client.Close();
    }
}