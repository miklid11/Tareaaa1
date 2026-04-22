using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareaaa1
{
    /// <summary>
    /// NAHR 21042026
    /// Programa de asistencia de empleados 
    /// </summary>


    class Empleado
    {
        public int Id;
        public string Nombre;
        public string Puesto;

        public Empleado(int id, string nombre, string puesto)
        {
            Id = id;
            Nombre = nombre;
            Puesto = puesto;
        }
    }

    class Asistencia
    {
        public int Id;
        public int IdEmpleado;
        public DateTime Fecha;
        public DateTime Entrada;
        public DateTime? Salida;

        public Asistencia(int id, int idEmp, DateTime fecha, DateTime entrada)
        {
            Id = id;
            IdEmpleado = idEmp;
            Fecha = fecha;
            Entrada = entrada;
            Salida = null;
        }

        public void RegistrarSalida() => Salida = DateTime.Now;

        public double? Horas()
        {
            if (Salida.HasValue)
                return (Salida.Value - Entrada).TotalHours;

            return null;
        }
    }

    class Program
    {
        static void Main()
        {
            var empleados = new List<Empleado>
        {
            new Empleado(1,"Juan","Dev"),
            new Empleado(2,"Ana","Diseño"),
            new Empleado(3,"Carlos","Gerente"),
            new Empleado(4,"Maria","QA"),
            new Empleado(5,"Luis","Soporte"),
            new Empleado(6,"Elena","RH")
        };

            var asistencias = new List<Asistencia>
        {
            new Asistencia(1,1,DateTime.Today,DateTime.Today.AddHours(8)),
            new Asistencia(2,2,DateTime.Today,DateTime.Today.AddHours(9)),
            new Asistencia(3,3,DateTime.Today.AddDays(-1),DateTime.Today.AddDays(-1).AddHours(8))
        };

            asistencias[2].RegistrarSalida();

            int op;
            do
            {
                Console.WriteLine("\n SISTEMA DE ASISTENCIA ");
                Console.WriteLine("1. Empleados");
                Console.WriteLine("2. Asistencias");
                Console.WriteLine("3. Asistencias (completo)");
                Console.WriteLine("4. Buscar por empleado");
                Console.WriteLine("5. Buscar por fecha");
                Console.WriteLine("6. Sin salida");
                Console.WriteLine("7. Registrar salida");
                Console.WriteLine("8. Salir");

                int.TryParse(Console.ReadLine(), out op);

                switch (op)
                {
                    case 1:
                        empleados.ForEach(e =>
                            Console.WriteLine($"{e.Id} - {e.Nombre} ({e.Puesto})"));
                        break;

                    case 2:
                        asistencias.ForEach(a =>
                            Console.WriteLine($"Emp:{a.IdEmpleado} Fecha:{a.Fecha.ToShortDateString()}"));
                        break;

                    case 3: 
                        var join = empleados.Join(asistencias,
                            e => e.Id,
                            a => a.IdEmpleado,
                            (e, a) => new
                            {
                                e.Nombre,
                                e.Puesto,
                                a.Fecha,
                                a.Entrada,
                                a.Salida,
                                Horas = a.Horas()
                            });

                        foreach (var x in join)
                        {
                            Console.WriteLine($"{x.Nombre} | {x.Puesto}");
                            Console.WriteLine($"{x.Fecha.ToShortDateString()} {x.Entrada.ToShortTimeString()}");
                            Console.WriteLine($"Salida: {(x.Salida.HasValue ? x.Salida.Value.ToShortTimeString() : "Pendiente")}");
                            Console.WriteLine($"Horas: {(x.Horas.HasValue ? x.Horas.Value.ToString("0.0") : "En curso")}");
                            Console.WriteLine("---");
                        }
                        break;

                    case 4:
                    
                        Console.WriteLine("Lista de empleados:");
                        empleados.ForEach(e =>
                            Console.WriteLine($"ID: {e.Id} - {e.Nombre}"));

                        Console.Write("Ingrese ID empleado: ");
                        int id = int.Parse(Console.ReadLine());

                        var res = asistencias.Where(a => a.IdEmpleado == id);

                        foreach (var a in res)
                            Console.WriteLine($"{a.Fecha.ToShortDateString()} - {a.Entrada.ToShortTimeString()}");

                        break;

                    case 5: 
                        Console.Write("Fecha (yyyy-mm-dd): ");
                        DateTime f = DateTime.Parse(Console.ReadLine());

                        var porFecha = asistencias.Where(a => a.Fecha.Date == f.Date);
                        foreach (var a in porFecha)
                            Console.WriteLine($"Emp:{a.IdEmpleado} {a.Entrada}");
                        break;

                    case 6: 
                        var sinSalida = asistencias.Where(a => a.Salida == null);
                        foreach (var a in sinSalida)
                            Console.WriteLine($"Emp:{a.IdEmpleado} trabajando...");
                        break;

                    case 7: 
                        Console.Write("ID asistencia: ");
                        int ida = int.Parse(Console.ReadLine());

                        var asi = asistencias.FirstOrDefault(a => a.Id == ida);
                        if (asi != null)
                        {
                            asi.RegistrarSalida();
                            Console.WriteLine("Salida registrada");
                        }
                        else Console.WriteLine("No existe");
                        break;
                }

            } while (op != 8);
        }
    }
}