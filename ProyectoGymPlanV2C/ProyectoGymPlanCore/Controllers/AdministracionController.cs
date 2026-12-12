///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProyectoGymPlan.Data;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Controllers
{
    public class AdministracionController
    {
        private readonly GymPlanDbContext db;

        public AdministracionController(GymPlanDbContext db)
        {
            this.db = db;
        }

        // Obtiene todos los usuarios del sistema (Básicos, Entrenadores y Administradores)
        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            return db.Usuarios
                .OrderBy(u => u.NombreUsuario)
                .ToList();
        }

        // Obtiene los usuarios básicos ordenados por fecha de pago más próxima o vencida
        public List<UsuarioBasico> ObtenerUsuariosParaCobro()
        {
            return db.UsuariosBasicos
                .Include(u => u.Pagos)
                .OrderBy(u => u.FechaProximoPago)
                .ToList();
        }

        // Obtiene el historial completo de facturas emitidas
        public List<PagoMensualidad> ObtenerFacturas()
        {
            return db.Pagos
                .OrderByDescending(p => p.FechaEmision)
                .ToList();
        }

        // Obtiene las facturas de un usuario básico específico
        public List<PagoMensualidad> ObtenerFacturasPorUsuario(int usuarioBasicoId)
        {
            return db.Pagos
                .Where(p => p.UsuarioBasicoId == usuarioBasicoId)
                .OrderByDescending(p => p.FechaEmision)
                .ToList();
        }

        // Mantenimiento: Activar o desactivar cuentas de usuarios
        public bool CambiarEstadoUsuario(int usuarioId, bool activo, out string mensaje)
        {
            Usuario? usuario = db.Usuarios.FirstOrDefault(u => u.Id == usuarioId);

            if (usuario == null)
            {
                mensaje = "No se encontró el usuario seleccionado.";
                return false;
            }

            if (usuario is Administrador && !activo)
            {
                mensaje = "Por seguridad, no se puede desactivar una cuenta de administrador.";
                return false;
            }

            usuario.Activo = activo;
            db.SaveChanges();

            string estadoTexto = activo ? "activado" : "desactivado";
            mensaje = $"El usuario '{usuario.NombreUsuario}' fue {estadoTexto} correctamente.";
            return true;
        }

        // Mantenimiento: Reset de contraseñas por parte del administrador
        public bool ResetearContrasena(int usuarioId, string nuevaContrasena, out string mensaje)
        {
            if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Length < 4)
            {
                mensaje = "La nueva contraseña debe tener al menos 4 caracteres.";
                return false;
            }

            Usuario? usuario = db.Usuarios.FirstOrDefault(u => u.Id == usuarioId);

            if (usuario == null)
            {
                mensaje = "No se encontró el usuario seleccionado.";
                return false;
            }

            usuario.Contrasena = nuevaContrasena;
            db.SaveChanges();

            mensaje = $"La contraseña de '{usuario.NombreUsuario}' fue restablecida exitosamente.";
            return true;
        }

        // Control de pagos: Cobra la mensualidad, renueva la fecha de pago por 1 mes y genera la factura
        public PagoMensualidad? CobrarMensualidad(
            int usuarioBasicoId,
            decimal montoSubtotal,
            string metodoPago,
            out string mensaje)
        {
            if (montoSubtotal <= 0)
            {
                mensaje = "El monto de la mensualidad debe ser mayor a cero.";
                return null;
            }

            UsuarioBasico? usuario = db.UsuariosBasicos
                .Include(u => u.Pagos)
                .FirstOrDefault(u => u.Id == usuarioBasicoId);

            if (usuario == null)
            {
                mensaje = "No se encontró el cliente.";
                return null;
            }

            string metodoLimpio = string.IsNullOrWhiteSpace(metodoPago) ? "SINPE Móvil" : metodoPago.Trim();
            string consecutivo = $"FAC-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

            PagoMensualidad factura = new PagoMensualidad(
                consecutivo,
                usuario,
                montoSubtotal,
                metodoLimpio);

            usuario.MontoMensualidad = montoSubtotal;
            usuario.FechaProximoPago = factura.PeriodoHasta;

            db.Pagos.Add(factura);
            db.SaveChanges();

            mensaje = $"Pago registrado. Factura {consecutivo} generada correctamente.";
            return factura;
        }
    }
}