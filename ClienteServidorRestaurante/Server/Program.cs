using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ClienteServidorRestaurante.Server.Domain.Entitys;
using ClienteServidorRestaurante.Server.Services;

class Server
{
    static void Main()
    {
        var gestion = new GestionPersonal();
        TcpListener server = new TcpListener(IPAddress.Loopback, 5000);
        server.Start();
        Console.WriteLine("Servidor iniciado. Esperando cliente...");

        TcpClient client = server.AcceptTcpClient();
        Console.WriteLine("Cliente conectado.");
        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[4096];
        while (true)
        {
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            if (bytesRead == 0) break;
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            string response = "";
            var partes = request.Split('|');

            switch (partes[0])
            {
                case "AgregarEmpleado":
                    var emp = JsonSerializer.Deserialize<Empleado>(partes[1]);
                    gestion.AgregarEmpleado(emp!);
                    response = "Empleado agregado.";
                    break;

                case "AsignarTurno":
                    var turno = JsonSerializer.Deserialize<Turno>(partes[1]);
                    gestion.AsignarTurno(turno!);
                    response = "Turno asignado.";
                    break;

                case "Listar":
                    response = gestion.ListarEmpleadosConTurnos();
                    break;

                case "Buscar":
                    int id = int.Parse(partes[1]);
                    response = gestion.BuscarEmpleadoMostrarTurno(id);
                    break;

                case "Salir":
                    response = "Servidor cerrado.";
                    byte[] salida = Encoding.UTF8.GetBytes(response);
                    stream.Write(salida, 0, salida.Length);
                    client.Close();
                    server.Stop();
                    return;

                default:
                    response = "Comando desconocido.";
                    break;
            }

            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);
        }
    }
}
