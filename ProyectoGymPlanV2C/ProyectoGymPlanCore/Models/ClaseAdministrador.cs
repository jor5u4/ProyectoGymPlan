///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

namespace ProyectoGymPlan.Models
{
    public class Administrador : Usuario
    {
        public string Cargo { get; set; } = "Administrador General";

        public Administrador()
        {
        }

        public Administrador(
            string nombre,
            string nombreUsuario,
            string contrasena,
            int edad,
            double peso = 70.0,
            double imc = 22.0,
            string cargo = "Administrador General")
            : base(nombre, nombreUsuario, contrasena, edad, peso, imc)
        {
            Cargo = cargo;
        }

        public override string ObtenerPerfil()
        {
            return $"Administrador: {Nombre} | Cargo: {Cargo}";
        }
    }
}