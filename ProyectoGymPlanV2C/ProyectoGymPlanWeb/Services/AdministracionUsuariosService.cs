
using System.Collections.Generic;
using ProyectoGymPlan.Controllers;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Web.Services
{
    public class AdministracionUsuariosService
    {
        private readonly AdministracionController administracionController;

        public AdministracionUsuariosService(
            AdministracionController administracionController)
        {
            this.administracionController = administracionController;
        }

        // ADMINISTRACION DE USUARIOS
        public List<Usuario> ObtenerUsuarios()
        {
            return administracionController.ObtenerTodosLosUsuarios();
        }

        public bool CambiarEstado(
            int usuarioId,
            bool activo,
            out string mensaje)
        {
            return administracionController.CambiarEstadoUsuario(
                usuarioId, activo, out mensaje);
        }

        public bool RestablecerContrasena(
            int usuarioId,
            string nuevaContrasena,
            out string mensaje)
        {
            return administracionController.ResetearContrasena(
                usuarioId, nuevaContrasena, out mensaje);
        }

        // ADMINISTRACION DE MENSUALIDADES
        public List<UsuarioBasico> ObtenerUsuariosParaCobro()
        {
            return administracionController.ObtenerUsuariosParaCobro();
        }

        public PagoMensualidad? CobrarMensualidad(
            int usuarioBasicoId,
            decimal montoSubtotal,
            string metodoPago,
            out string mensaje)
        {
            return administracionController.CobrarMensualidad(
                usuarioBasicoId,
                montoSubtotal,
                metodoPago,
                out mensaje);
        }

        // CONSULTA DE FACTURAS
        public List<PagoMensualidad> ObtenerFacturas()
        {
            return administracionController.ObtenerFacturas();
        }

        public List<PagoMensualidad> ObtenerFacturasPorUsuario(
            int usuarioBasicoId)
        {
            return administracionController.ObtenerFacturasPorUsuario(
                usuarioBasicoId);
        }
    }
}
