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
}