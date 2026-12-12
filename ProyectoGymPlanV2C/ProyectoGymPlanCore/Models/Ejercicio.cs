///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;

namespace ProyectoGymPlan.Models
{
    public class Ejercicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public double Peso { get; set; }
        public int DuracionMinutos { get; set; }
        public int RutinaId { get; set; }

        public Ejercicio()
        {
        }

        public Ejercicio(string nombre, int series, int repeticiones, double peso, int duracionMinutos = 0)
        {
            Nombre = nombre;
            Series = series;
            Repeticiones = repeticiones;
            Peso = peso;
            DuracionMinutos = duracionMinutos;
        }
    }
}