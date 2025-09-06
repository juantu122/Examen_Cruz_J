using System;
using System.Linq;
using System.Net.NetworkInformation;
using Examen_Cruz_J.Context;
using Examen_Cruz_J.Models;

namespace Examen_Cruz_J
{
    class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ FUTBOLISTAS ===");
                Console.WriteLine("1. Crear futbolista");
                Console.WriteLine("2. Consultar todos");
                Console.WriteLine("3. Buscar por ID");
                Console.WriteLine("4. Actualizar futbolista");
                Console.WriteLine("5. Eliminar futbolista");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Crear();
                        break;
                    case "2":
                        ConsultarTodos();
                        break;
                    case "3":
                        BuscarPorId();
                        break;
                    case "4":
                        Actualizar();
                        break;
                    case "5":
                        Eliminar();
                        break;
                    case "6":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Presiona Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void Crear()
        {
            using var db = new General_Context();
            Console.WriteLine("--- CREAR FUTBOLISTA ---");
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine();
            Console.Write("Alimentación: ");
            var alim = Console.ReadLine();
            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Ciudadanía: ");
            var ciu = Console.ReadLine();
            Console.Write("Peso: ");
            decimal peso = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Género: ");
            var gen = Console.ReadLine();
            Console.Write("País de origen: ");
            var pais = Console.ReadLine();
            Console.Write("Liga: ");
            var liga = Console.ReadLine();
            Console.Write("Partidos jugados: ");
            int pj = int.Parse(Console.ReadLine() ?? "0");

            var f = new Futbol(nombre!, alim!, edad, ciu!, peso, gen!, pais!, liga!, pj);
            db.Futbolista.Add(f);
            db.SaveChanges();
            Console.WriteLine($"Creado con ID {f.Id}. Presiona Enter.");
            Console.ReadLine();
        }

        static void ConsultarTodos()
        {
            using var db = new General_Context();
            var lista = db.Futbolista
                          .OrderBy(f => f.Id)
                          .ToList();

            Console.WriteLine("--- TODOS LOS FUTBOLISTAS  ---");
            foreach (var f in lista)
            {
                Console.WriteLine(
                    $"{f.Id}. {f.Nombre} | {f.Alimentacion} | Edad: {f.Edad} | " +
                    $"{f.Ciudadania} | Peso: {f.Peso}kg | Género: {f.Genero} | " +
                    $"{f.PaisOrigen} | Liga: {f.Liga} | Partidos: {f.PartidosJugados}"
                );
            }
            Console.WriteLine("Presiona Enter para continuar...");
            Console.ReadLine();
        }

        static void BuscarPorId()
        {
            using var db = new General_Context();
            Console.Write("ID a buscar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                Console.ReadLine();
                return;
            }

            var f = db.Futbolista.Find(id);
            if (f == null)
            {
                Console.WriteLine("No se encontró ningún futbolista con ese ID.");
            }
            else
            {
                Console.WriteLine("--- DETALLE DEL FUTBOLISTA ---");
                Console.WriteLine($"ID: {f.Id}");
                Console.WriteLine($"Nombre: {f.Nombre}");
                Console.WriteLine($"Alimentación: {f.Alimentacion}");
                Console.WriteLine($"Edad: {f.Edad}");
                Console.WriteLine($"Ciudadanía: {f.Ciudadania}");
                Console.WriteLine($"Peso: {f.Peso}kg");
                Console.WriteLine($"Género: {f.Genero}");
                Console.WriteLine($"Lugar de nacimiento: {f.PaisOrigen}");
                Console.WriteLine($"Liga: {f.Liga}");
                Console.WriteLine($"Partidos jugados: {f.PartidosJugados}");
            }
            Console.WriteLine("Presiona Enter para continuar...");
            Console.ReadLine();
        }

        static void Actualizar()
        {
            using var db = new General_Context();
            Console.Write("--- ID a actualizar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido. Presiona Enter.");
                Console.ReadLine();
                return;
            }

            var f = db.Futbolista.Find(id);
            if (f == null)
            {
                Console.WriteLine("No existe un futbolista con ese ID. Presiona Enter.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Deja en blanco para conservar el valor actual.");

            Console.Write($"Nombre ({f.Nombre}): ");
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.Nombre = input;

            Console.Write($"Alimentación ({f.Alimentacion}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.Alimentacion = input;

            Console.Write($"Edad ({f.Edad}): ");
            input = Console.ReadLine();
            if (int.TryParse(input, out int edad)) f.Edad = edad;

            Console.Write($"Ciudadanía ({f.Ciudadania}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.Ciudadania = input;

            Console.Write($"Fecha de registro ({f.FechaRegistro:yyyy-MM-dd HH:mm}): ");
            input = Console.ReadLine();
            if (DateTime.TryParse(input, out DateTime fecha)) f.FechaRegistro = fecha;

            Console.Write($"Peso ({f.Peso}): ");
            input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal peso)) f.Peso = peso;

            Console.Write($"Género ({f.Genero}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.Genero = input;

            Console.Write($"Lugar de nacimiento ({f.PaisOrigen}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.PaisOrigen = input;

            Console.Write($"Liga ({f.Liga}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) f.Liga = input;

            Console.Write($"Partidos jugados ({f.PartidosJugados}): ");
            input = Console.ReadLine();
            if (int.TryParse(input, out int pj)) f.PartidosJugados = pj;

            db.SaveChanges();
            Console.WriteLine("Registro actualizado. Presiona Enter.");
            Console.ReadLine();
        }

        static void Eliminar()
        {
            using var db = new General_Context();
            Console.Write("--- ID a eliminar: ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            var f = db.Futbolista.Find(id);
            if (f == null)
            {
                Console.WriteLine("No existe.");
            }
            else
            {
                db.Futbolista.Remove(f);
                db.SaveChanges();
                Console.WriteLine("Eliminado.");
            }
            Console.WriteLine("Presiona Enter.");
            Console.ReadLine();
        }
    }
}
