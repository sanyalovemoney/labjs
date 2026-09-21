using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class Server
{
    public static void Run()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5050);
        server.Start();

        Console.WriteLine("Сервер [Центр обробки даних] запущено на порту 5050...");

        byte[] correctPassword = { 1, 2, 3, 4, 5, 6 };

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            NetworkStream stream = client.GetStream();

            try
            {
                byte[] lengthBuffer = new byte[2];
                int readLength = stream.Read(lengthBuffer, 0, 2);
                if (readLength < 2) throw new Exception("Неповний заголовок довжини");

                ushort packetLength = BitConverter.ToUInt16(lengthBuffer, 0);

                byte[] packetBuffer = new byte[packetLength];
                int total = 0;
                while (total < packetLength)
                {
                    int read = stream.Read(packetBuffer, total, packetLength - total);
                    if (read == 0) throw new Exception("З'єднання закрилося під час передачі пакету");
                    total += read;
                }

                using (MemoryStream ms = new MemoryStream(packetBuffer))
                using (BinaryReader reader = new BinaryReader(ms))
                {
                    byte version = reader.ReadByte();
                    byte[] clientPassword = reader.ReadBytes(6);

                    bool auth = true;
                    for (int i = 0; i < 6; i++)
                    {
                        if (clientPassword[i] != correctPassword[i])
                            auth = false;
                    }

                    byte idLength = reader.ReadByte();
                    byte[] idBytes = reader.ReadBytes(idLength);
                    string stationId = Encoding.ASCII.GetString(idBytes);


                    float temperature = reader.ReadSingle();
                    float humidity = reader.ReadSingle();
                    float pressure = reader.ReadSingle();

                    if (auth)
                    {
                        Console.WriteLine($"\n[ОТРИМАНО ДАНІ] ID Станції: {stationId}");
                        Console.WriteLine($"Температура: {temperature} °C");
                        Console.WriteLine($"Вологість:   {humidity} %");
                        Console.WriteLine($"Тиск:        {pressure} hPa");
                    }
                    else
                    {
                        Console.WriteLine("\n[ПОМИЛКА] Спроба підключення з невірним паролем.");
                    }

                    byte[] ack = new byte[2];
                    ack[0] = version;
                    ack[1] = auth ? (byte)1 : (byte)2;

                    stream.Write(ack, 0, ack.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка обробки клієнта: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }
    }
}