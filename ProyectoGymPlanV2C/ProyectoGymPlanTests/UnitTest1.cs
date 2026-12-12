
using System;
using System.Collections.Generic;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;
using ProyectoGymPlan.Controllers;
using Xunit;

namespace ProyectoGymPlanTests
{
    public class UnitTest1
    {
        // PRUEBAS DE PAGOS Y FACTURAS

        [Fact]
        public void PagoMensualidad_CalculaIVACorrectamente()
        {
            UsuarioBasico usuario = CrearUsuario();

            PagoMensualidad factura = new PagoMensualidad(
                "FAC-001", usuario, 25000m, "SINPE Móvil");

            Assert.Equal(3250m, factura.ImpuestoIva);
        }

        [Fact]
        public void PagoMensualidad_CalculaTotalCorrectamente()
        {
            UsuarioBasico usuario = CrearUsuario();

            PagoMensualidad factura = new PagoMensualidad(
                "FAC-002", usuario, 25000m, "Efectivo");

            Assert.Equal(28250m, factura.MontoTotal);
        }

        [Fact]
        public void PagoMensualidad_GuardaDatosDelCliente()
        {
            UsuarioBasico usuario = CrearUsuario();

            PagoMensualidad factura = new PagoMensualidad(
                "FAC-003", usuario, 25000m, "Tarjeta");

            Assert.Equal(usuario.Id, factura.UsuarioBasicoId);
            Assert.Equal(usuario.Nombre, factura.NombreCliente);
            Assert.Equal(usuario.NombreUsuario, factura.NombreUsuario);
            Assert.Equal("FAC-003", factura.NumeroFactura);
        }

        [Fact]
        public void PagoMensualidad_RenuevaFechaCorrectamente()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(10);

            PagoMensualidad factura = new PagoMensualidad(
                "FAC-004", usuario, 25000m, "SINPE Móvil");

            Assert.Equal(
                usuario.FechaProximoPago.AddMonths(1),
                factura.PeriodoHasta);
        }

        [Fact]
        public void PagoMensualidad_RenuevaDesdeHoySiEstaVencido()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(-5);

            PagoMensualidad factura = new PagoMensualidad(
                "FAC-005", usuario, 25000m, "Efectivo");

            Assert.Equal(
                DateTime.Today.AddMonths(1),
                factura.PeriodoHasta);
        }

        // PRUEBAS DE NOTIFICACIONES DE MEDICIONES

        [Fact]
        public void Notificaciones_GeneraAvisoDeMedicionProxima()
        {
            UsuarioBasico usuario = CrearUsuario();

            usuario.HistorialMediciones.Clear();

            usuario.HistorialMediciones.Add(
                new Medicion(
                    DateTime.Today.AddDays(-23),
                    70,
                    1.70,
                    22));

            List<Notificacion> resultado =
                Notificaciones.GenerarMedicionesProximas(
                    new List<UsuarioBasico> { usuario });

            Assert.Single(resultado);
            Assert.Equal("Pendiente", resultado[0].Estado);
            Assert.Contains("7 día(s)", resultado[0].Mensaje);
        }

        [Fact]
        public void Notificaciones_GeneraAvisoDeMedicionAtrasada()
        {
            UsuarioBasico usuario = CrearUsuario();

            usuario.HistorialMediciones.Clear();

            usuario.HistorialMediciones.Add(
                new Medicion(
                    DateTime.Today.AddDays(-35),
                    70,
                    1.70,
                    22));

            List<Notificacion> resultado =
                Notificaciones.GenerarMedicionesProximas(
                    new List<UsuarioBasico> { usuario });

            Assert.Single(resultado);
            Assert.Equal("Pendiente", resultado[0].Estado);
            Assert.Contains("5 día(s) de retraso", resultado[0].Mensaje);
        }

        [Fact]
        public void Notificaciones_NoGeneraAvisoSiNoHayMediciones()
        {
            UsuarioBasico usuario = CrearUsuario();

            usuario.HistorialMediciones.Clear();

            List<Notificacion> resultado =
                Notificaciones.GenerarMedicionesProximas(
                    new List<UsuarioBasico> { usuario });

            Assert.Empty(resultado);
        }

        // PRUEBAS DE NOTIFICACIONES DE MENSUALIDADES

        [Fact]
        public void Notificaciones_GeneraAvisoCuandoPagoEstaProximo()
        {
            UsuarioBasico usuario = CrearUsuario();

            usuario.FechaProximoPago = DateTime.Today.AddDays(3);

            Notificaciones controlador = new Notificaciones();

            List<Notificacion> resultado =
                controlador.GenerarParaUsuario(
                    usuario,
                    new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n =>
                n.Estado == "Cobro Próximo");
        }

        [Fact]
        public void Notificaciones_GeneraAvisoCuandoPagoEstaVencido()
        {
            UsuarioBasico usuario = CrearUsuario();

            usuario.FechaProximoPago = DateTime.Today.AddDays(-3);

            Notificaciones controlador = new Notificaciones();

            List<Notificacion> resultado =
                controlador.GenerarParaUsuario(
                    usuario,
                    new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n =>
                n.Estado == "Vencida");
        }

        // MÉTODO AUXILIAR

        private UsuarioBasico CrearUsuario()
        {
            return new UsuarioBasico(
                "Cliente de prueba",
                "clienteprueba",
                "1234",
                25,
                70,
                22);
        }
    }
}
