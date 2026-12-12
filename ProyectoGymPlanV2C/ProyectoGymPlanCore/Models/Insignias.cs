///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

namespace ProyectoGymPlan.Models
{
    public enum TipoInsignia
    {
        Logro,
        Verguenza
    }

    public class Insignias
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public TipoInsignia TipoInsignia { get; set; }
        public int UsuarioBasicoId { get; set; }

        public Insignias()
        {
        }

        public Insignias(string nombre, TipoInsignia tipoInsignia)
        {
            Nombre = nombre;
            TipoInsignia = tipoInsignia;
        }
    }
}