
///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using System;

namespace ProyectoGymPlan.Models
{
    public class PagoMensualidad
    {
        public int Id { get; set; }

        public string NumeroFactura { get; set; } = string.Empty;

        public int UsuarioBasicoId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal ImpuestoIva { get; set; }

        public decimal MontoTotal { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public DateTime PeriodoHasta { get; set; }

        public string MetodoPago { get; set; } = "SINPE Móvil";

        public PagoMensualidad()
        {
        }

        public PagoMensualidad(
            string numeroFactura,
            UsuarioBasico usuario,
            decimal subtotal,
            string metodoPago)
        {
            NumeroFactura = numeroFactura;
            UsuarioBasicoId = usuario.Id;
            NombreUsuario = usuario.NombreUsuario;
            NombreCliente = usuario.Nombre;

            Subtotal = subtotal;

            // Cálculo del IVA del 13 %
            ImpuestoIva = Math.Round(
                subtotal * 0.13m,
                2,
                MidpointRounding.AwayFromZero);

            // Total de la factura
            MontoTotal = Subtotal + ImpuestoIva;

            // Fecha de emisión
            FechaEmision = DateTime.Now;

            // Renovación de la mensualidad por un mes
            DateTime fechaBase = usuario.FechaProximoPago.Date < DateTime.Today
                ? DateTime.Today
                : usuario.FechaProximoPago.Date;

            PeriodoHasta = fechaBase.AddMonths(1);

            MetodoPago = metodoPago;
        }
    }
}
