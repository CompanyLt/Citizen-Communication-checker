using System.IO.Ports;

namespace Communication_checker
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string[] ports = SerialPort.GetPortNames();

            if (ports.Length == 0)
            {
                Console.WriteLine("Nerasta jokių COM portų.");
                return;
            }


            // COM pasirinkimas
            Console.WriteLine("Galimi COM portai:");

            for (int i = 0; i < ports.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {ports[i]}");
            }

            Console.Write("Pasirinkite portą: ");
            int portChoice = int.Parse(Console.ReadLine());

            string selectedPort = ports[portChoice - 1];


            // Baud rate pasirinkimas
            int[] baudRates =
            {
                9600,
                19200,
                38400,
                57600,
                115200
            };


            Console.WriteLine("\nGalimi greičiai:");

            for (int i = 0; i < baudRates.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {baudRates[i]}");
            }


            Console.Write("Pasirinkite greitį: ");
            int baudChoice = int.Parse(Console.ReadLine());

            int selectedBaudRate = baudRates[baudChoice - 1];


            // Tekstas
            Console.Write("\nĮveskite tekstą spausdinimui: ");
            string printText = Console.ReadLine();


            // Intervalas
            int intervalMinutes;

            while (true)
            {
                Console.Write("Įveskite intervalą minutėmis: ");

                if (int.TryParse(Console.ReadLine(), out intervalMinutes)
                    && intervalMinutes > 0)
                {
                    break;
                }

                Console.WriteLine(
                    "❌ Intervalas turi būti didesnis už 0."
                );
            }


            Console.WriteLine();
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Portas: {selectedPort}");
            Console.WriteLine($"Greitis: {selectedBaudRate}");
            Console.WriteLine($"Tekstas: {printText}");
            Console.WriteLine($"Intervalas: {intervalMinutes} min.");
            Console.WriteLine("----------------------------");


            while (true)
            {
                using SerialPort port = new SerialPort(
                    selectedPort,
                    selectedBaudRate
                );


                port.ReadTimeout = 2000;
                port.WriteTimeout = 2000;
                int index = 0;  

                try
                {
                    port.Open();

                    Console.WriteLine(
                        $"[{DateTime.Now}] ✅ Prisijungta prie spausdintuvo"
                    );


                    while (true)
                    {
                        index+= 1;
                        try
                        {
                            if (!port.IsOpen)
                            {
                                Console.WriteLine(
                                    $"[{DateTime.Now}] ❌ COM portas uždarytas"
                                );

                                break;
                            }


                            // =============================
                            // STATUS CHECK
                            // =============================

                            port.DiscardInBuffer();


                            byte[] statusCommand =
                            {
                                0x10,
                                0x04,
                                0x01
                            };


                            port.Write(
                                statusCommand,
                                0,
                                statusCommand.Length
                            );


                            await Task.Delay(200);


                            if (port.BytesToRead == 0)
                            {
                                Console.WriteLine(
                                    $"[{DateTime.Now}] ❌ Spausdintuvas neatsako"
                                );

                                break;
                            }


                            int status = port.ReadByte();


                            Console.WriteLine(
                                $"[{DateTime.Now}] Printer status: {GetPrinterStatus(status)}"
                            );


                            // =============================
                            // SPAUSDINIMAS
                            // =============================

                            port.WriteLine($"{printText}: {index}");


                            Console.WriteLine(
                                $"[{DateTime.Now}] ✅ Išsiųsta: {printText}"
                            );

                        }
                        catch (TimeoutException)
                        {
                            Console.WriteLine(
                                $"[{DateTime.Now}] ❌ Timeout - nėra atsakymo"
                            );

                            break;
                        }
                        catch (IOException ex)
                        {
                            Console.WriteLine(
                                $"[{DateTime.Now}] ❌ Ryšio klaida: {ex.Message}"
                            );

                            break;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(
                                $"[{DateTime.Now}] ❌ Klaida: {ex.Message}"
                            );

                            break;
                        }


                        await Task.Delay(
                            TimeSpan.FromMinutes(intervalMinutes)
                        );
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"[{DateTime.Now}] ❌ Nepavyko prisijungti: {ex.Message}"
                    );
                }


                // Uždaryti seną portą
                try
                {
                    if (port.IsOpen)
                        port.Close();
                }
                catch
                {

                }


                Console.WriteLine(
                    $"[{DateTime.Now}] 🔄 Laukiama ryšio atstatymo..."
                );


                // Bandom prisijungti iš naujo kas 10 sekundžių
                await Task.Delay(10000);
            }
        }


        static string GetPrinterStatus(int status)
        {
            return status switch
            {
                22 => "OK",
                _ => $"Nežinoma būsena ({status})"
            };
        }
    }
}