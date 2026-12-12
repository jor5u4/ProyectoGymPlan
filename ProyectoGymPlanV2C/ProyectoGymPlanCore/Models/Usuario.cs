///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;

namespace ProyectoGymPlan.Models
{
    public abstract class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;

        public int Edad { get; set; }
        public double Peso { get; set; }
        public double Altura { get; set; }
        public double Imc { get; set; }
        public bool Activo { get; set; } = true;

#pragma warning disable S3442
        public Usuario()
#pragma warning restore S3442
        {
        }

#pragma warning disable S3442
        public Usuario(string nombre, string nombreUsuario, string contrasena, int edad, double peso, double imc)
#pragma warning restore S3442
        {
            Nombre = nombre;
            NombreUsuario = nombreUsuario;
            Contrasena = contrasena;
            Edad = edad;
            Peso = peso;
            Imc = imc;
            Activo = true;
        }

        public virtual string ObtenerPerfil()
        {
            return $"Perfil de: {Nombre} | IMC: {Imc:0.00}";
        }
    }
}