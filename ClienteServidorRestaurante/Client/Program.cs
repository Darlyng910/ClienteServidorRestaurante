using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

class Client
{
    static void Main()
    {
        TcpClient client = new TcpClient();
        client.Connect("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        while (true)
        {
            Console.WriteLine("\nOpciones:");
            Console.WriteLine("1. Agregar empleado");
            Console.WriteLine("2. Asignar turno");
            Console.WriteLine("3. Listar empleados con turnos");
            Console.WriteLine("4. Buscar empleado");
            Console.WriteLine("0. Salir");

            var opcion = Console.ReadLine();
            string request = "";

            switch (opcion)
            {
                case "1":
                    Console.Write("Id: "); int id = int.Parse(Console.ReadLine()!);
                    Console.Write("Nombre: "); string nombre = Console.ReadLine()!;
                    Console.Write("Cargo: "); string cargo = Console.ReadLine()!;
                    var emp = new { Id = id, Nombre = nombre, Cargo = cargo };
                    request = "AgregarEmpleado|" + JsonSerializer.Serialize(emp);
                    break;

                case "2":
                    Console.Write("IdEmpleado: "); int idEmp = int.Parse(Console.ReadLine()!);
                    Console.Write("Fecha inicio (yyyy-MM-dd HH:mm): "); DateTime inicio = DateTime.Parse(Console.ReadLine()!);
                    Console.Write("Fecha fin (yyyy-MM-dd HH:mm): "); DateTime fin = DateTime.Parse(Console.ReadLine()!);
                    var turno = new { Id = 0, IdEmpleado = idEmp, FechaInicio = inicio, FechaFin = fin };
                    request = "AsignarTurno|" + JsonSerializer.Serialize(turno);
                    break;

                case "3":
                    request = "Listar|";
                    break;

                case "4":
                    Console.Write("Id del empleado: "); int buscarId = int.Parse(Console.ReadLine()!);
                    request = "Buscar|" + buscarId;
                    break;

                case "0":
                    request = "Salir|";
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    continue;
            }

            byte[] data = Encoding.UTF8.GetBytes(request);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine(respuesta);

            if (opcion == "0") break;
        }

        client.Close();
    }
}
