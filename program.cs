using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GestionTareasUE
{
    // tipo enum
    public enum TipoTarea { Persona, Trabajo, Ocio }

    public class Tarea
    {
        private static int contadorId = 1; // Para que el ID sea único
        public int Id { get; private set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public TipoTarea Tipo { get; set; }
        public bool Prioritaria { get; set; } 

        public Tarea(string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = contadorId++;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            Prioritaria = prioridad;
        }

        public Tarea(int id, string nombre, string descripcion, TipoTarea tipo, bool prioridad)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Tipo = tipo;
            Prioritaria = prioridad;
            if (id >= contadorId) contadorId = id + 1;
        }
    }
    class Program
    {
        static List<Tarea> listaTareas = new List<Tarea>(); // la lista para gestionar la app

        static void Main(string[] args)
        {
            int opcion = -1;
            while (opcion != 0)
            {
                Console.WriteLine("\n=== GESTIÓN DE TAREAS ===");
                Console.WriteLine("1. Crear Tarea");
                Console.WriteLine("2. Buscar por Tipo");
                Console.WriteLine("3. Eliminar Tarea");
                Console.WriteLine("4. Exportar a TXT");
                Console.WriteLine("5. Importar de TXT");
                Console.WriteLine("0. Salir");
                Console.Write("Elige una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    if (opcion == 1) CrearTarea();
                    if (opcion == 2) BuscarPorTipo();
                    if (opcion == 3) EliminarTarea();
                    if (opcion == 4) Exportar();
                    if (opcion == 5) Importar();
                }
            }
        }

        static void CrearTarea()
        {
            Console.Write("Nombre: "); string nom = Console.ReadLine();
            Console.Write("Descripción: "); string desc = Console.ReadLine();
            Console.Write("Tipo (0: Persona, 1: Trabajo, 2: Ocio): ");
            TipoTarea tipo = (TipoTarea)int.Parse(Console.ReadLine());
            Console.Write("Es prioritaria? (true/false): ");
            bool prio = bool.Parse(Console.ReadLine());

            listaTareas.Add(new Tarea(nom, desc, tipo, prio));
            Console.WriteLine("--> Tarea creada.");
        }

        static void BuscarPorTipo()
        {
            Console.Write("Tipo a buscar (0: Persona, 1: Trabajo, 2: Ocio): ");
            TipoTarea buscado = (TipoTarea)int.Parse(Console.ReadLine());
            
            Console.WriteLine("\n--- Resultados ---");
            foreach (var t in listaTareas.Where(x => x.Tipo == buscado))
            {
                Console.WriteLine($"ID: {t.Id} | {t.Nombre} | Prioridad: {t.Prioritaria}");
            }
        }
        static void Exportar()
        {
            using (StreamWriter sw = new StreamWriter("tareas.txt"))
            {
                foreach (var t in listaTareas)
                {
                    // Formato: id;nombre;descripcion;tipo;prioridad
                    sw.WriteLine($"{t.Id};{t.Nombre};{t.Descripcion};{t.Tipo};{t.Prioritaria}");
                }
            }
            Console.WriteLine("--> Tareas exportadas a tareas.txt correctamente.");
        }

        static void Importar()
        {
            if (File.Exists("tareas.txt"))
            {
                listaTareas.Clear(); // Borro la lista actual para no duplicar
                string[] lineas = File.ReadAllLines("tareas.txt");
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(';');
                    listaTareas.Add(new Tarea(
                        int.Parse(datos[0]), 
                        datos[1], 
                        datos[2], 
                        (TipoTarea)Enum.Parse(typeof(TipoTarea), datos[3]), 
                        bool.Parse(datos[4])
                    ));
                }
                Console.WriteLine("--> Tareas importadas desde el fichero.");
            }
            else
            {
                Console.WriteLine("--> El fichero tareas.txt no existe aún.");
            }
        }
        static void EliminarTarea()
        {
            Console.Write("Introduce el ID de la tarea a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int idBorrar))
            {
                int eliminados = listaTareas.RemoveAll(t => t.Id == idBorrar);
                if (eliminados > 0) Console.WriteLine("--> Tarea eliminada.");
                else Console.WriteLine("--> No se encontró ninguna tarea con ese ID.");
            }
        }
    }
}