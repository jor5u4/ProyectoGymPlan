///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;
using System.Collections.Generic;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Models
{
    public class UsuarioBasico : Usuario
    {
        public DateTime FechaProximoPago { get; set; } = DateTime.Today.AddDays(30);
        public decimal MontoMensualidad { get; set; } = 25000m;

        public List<Rutina> Rutinas { get; set; } = new List<Rutina>();
        public List<Insignias> Insignias { get; set; } = new List<Insignias>();
        public List<ClaseVisitaGimnasio> HistorialVisitas { get; set; } = new List<ClaseVisitaGimnasio>();
        public List<Medicion> HistorialMediciones { get; set; } = new List<Medicion>();
        public List<PagoMensualidad> Pagos { get; set; } = new List<PagoMensualidad>();

        public UsuarioBasico()
        {
        }

        public UsuarioBasico(
            string nombre,
            string nombreUsuario,
            string contrasena,
            int edad,
            double peso,
            double imc)
            : base(nombre, nombreUsuario, contrasena, edad, peso, imc)
        {
            FechaProximoPago = DateTime.Today.AddDays(30);
            MontoMensualidad = 25000m;
            HistorialMediciones.Add(
                new Medicion(DateTime.Now, peso, Altura, imc)
            );
        }
    }
}