///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;

namespace ProyectoGymPlanCore.Models
{
    public class ClaseVisitaGimnasio
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int UsuarioBasicoId { get; set; }

        public ClaseVisitaGimnasio()
        {
            Fecha = DateTime.Now;
        }

        public ClaseVisitaGimnasio(DateTime fecha)
        {
            Fecha = fecha;
        }
    }
}