
///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 1 Tecnicas de programacion
///Universidad Politecnica Internacional

using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;
using System;
using System.Windows.Forms;

namespace ProyectoGymPlan.Views
{
    public partial class FrmHistorialVisitas : Form
    {
        private UsuarioBasico usuario;

        public FrmHistorialVisitas(UsuarioBasico usuario)
        {
            InitializeComponent();
            this.usuario = usuario;
            Load += FrmHistorialVisitas_Load;
        }

        private void FrmHistorialVisitas_Load(object sender, EventArgs e)
        {
            lblTitulo.Text = "HISTORIAL DE VISITAS";

            dgvVisitas.Rows.Clear();

            if (usuario.HistorialVisitas == null)
            {
                return;
            }

            foreach (ClaseVisitaGimnasio visita in usuario.HistorialVisitas)
            {
                dgvVisitas.Rows.Add(visita.Fecha.ToShortDateString());
            }
        }
    }
}
