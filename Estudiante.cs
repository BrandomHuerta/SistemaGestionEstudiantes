using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGestionEstudiantes
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Calificacion { get; set; }

        public Estudiante(int id, string nombre, int edad, double calificacion)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
            Calificacion = calificacion;
        }
    }
}
