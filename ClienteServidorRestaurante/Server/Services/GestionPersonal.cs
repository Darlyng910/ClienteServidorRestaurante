using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClienteServidorRestaurante.Server.Domain.Entitys;


namespace ClienteServidorRestaurante.Server.Services
{
    public class GestionPersonal
    {
            public List<Empleado> Empleados = new();
        public List<Turno> Turnos = new();

        public void AgregarEmpleado(Empleado e) => Empleados.Add(e);

        public void AsignarTurno(Turno t) => Turnos.Add(t);

        public string ListarEmpleadosConTurnos()
        {
            StringBuilder sb = new();
            foreach (var e in Empleados)
            {
                sb.AppendLine($"Empleado: {e.Id} - {e.Nombre} ({e.Cargo})");
                var misTurnos = Turnos.FindAll(t => t.IdEmpleado == e.Id);
                foreach (var t in misTurnos)
                    sb.AppendLine($"\tTurno: {t.FechaInicio} - {t.FechaFin}");
            }
            return sb.ToString();
        }

        public string BuscarEmpleadoMostrarTurno(int id)
        {
            var e = Empleados.Find(emp => emp.Id == id);
            if (e == null) return "Empleado no encontrado.";
            StringBuilder sb = new();
            sb.AppendLine($"Empleado: {e.Id} - {e.Nombre} ({e.Cargo})");
            var misTurnos = Turnos.FindAll(t => t.IdEmpleado == e.Id);
            foreach (var t in misTurnos)
                sb.AppendLine($"\tTurno: {t.FechaInicio} - {t.FechaFin}");
            if (misTurnos.Count == 0) sb.AppendLine("\tNo tiene turnos asignados.");
            return sb.ToString();
        }
    }
}