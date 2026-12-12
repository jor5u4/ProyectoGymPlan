using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoGymPlan.Controllers;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;
using Xunit;

using Microsoft.EntityFrameworkCore;
using ProyectoGymPlan.Data;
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

        // PRUEBAS ADICIONALES DE NOTIFICACIONES

        [Fact]
        public void Notificaciones_GeneraAvisoDeInsigniaLogroYDescanso()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(20);
            usuario.HistorialMediciones.Clear();
            usuario.HistorialVisitas.Clear();
            usuario.Insignias.Clear();

            usuario.Insignias.Add(new Insignias("Constancia", TipoInsignia.Logro));

            for (int i = 0; i < 5; i++)
            {
                usuario.HistorialVisitas.Add(new ClaseVisitaGimnasio
                {
                    Fecha = DateTime.Today.AddDays(-i)
                });
            }

            Notificaciones controlador = new Notificaciones();
            List<Notificacion> resultado = controlador.GenerarParaUsuario(
                usuario,
                new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n => n.Estado == "Logro");
            Assert.Contains(resultado, n => n.Estado == "Descanso");
        }

        [Fact]
        public void Notificaciones_GeneraAvisoDeRutinaNueva()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(20);
            usuario.HistorialMediciones.Clear();
            usuario.Rutinas.Clear();

            usuario.Rutinas.Add(new Rutina(
                "Rutina Semanal",
                "Fuerza",
                DateTime.Today.AddDays(-1),
                DateTime.Today.AddDays(15)));

            Notificaciones controlador = new Notificaciones();
            List<Notificacion> resultado = controlador.GenerarParaUsuario(
                usuario,
                new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n => n.Estado == "Nueva");
        }

        [Fact]
        public void Notificaciones_GeneraAvisoDeInsigniaVerguenzaYPocasVisitas()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(20);
            usuario.HistorialMediciones.Clear();
            usuario.HistorialVisitas.Clear();
            usuario.Insignias.Clear();

            usuario.Insignias.Add(new Insignias("Inconstancia", TipoInsignia.Verguenza));
            usuario.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Today.AddDays(-4) });

            Notificaciones controlador = new Notificaciones();
            List<Notificacion> resultado = controlador.GenerarParaUsuario(
                usuario,
                new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n => n.Estado == "Vergüenza" && n.Mensaje.Contains("Inconstancia"));
            Assert.Contains(resultado, n => n.Mensaje.Contains("1 visita(s) en los últimos 30 días"));
            Assert.Contains(resultado, n => n.Mensaje.Contains("top 10 de ausentes"));
        }

        [Fact]
        public void Notificaciones_GeneraAvisoDeMedicionAtrasadaEnGenerarParaUsuario()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.FechaProximoPago = DateTime.Today.AddDays(20);
            usuario.HistorialMediciones.Clear();
            usuario.HistorialMediciones.Add(
                new Medicion(DateTime.Today.AddDays(-34), 70, 1.70, 24.2));

            Notificaciones controlador = new Notificaciones();
            List<Notificacion> resultado = controlador.GenerarParaUsuario(
                usuario,
                new List<UsuarioBasico> { usuario });

            Assert.Contains(resultado, n => n.Estado == "Vergüenza" && n.Mensaje.Contains("retraso"));
        }

        // PRUEBAS ADICIONALES DE FILTRO ESTADISTICAS Y CLASES

        [Fact]
        public void FiltroEstadisticas_ObtieneTopVisitantesYTopAusentes()
        {
            UsuarioBasico u1 = new UsuarioBasico("Ana", "ana", "1234", 24, 60, 21);
            UsuarioBasico u2 = new UsuarioBasico("Luis", "luis", "1234", 27, 75, 24);

            u1.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Today.AddDays(-1) });
            u1.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Today });
            u2.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Today });

            List<UsuarioBasico> lista = new List<UsuarioBasico> { u2, u1 };

            List<ResumenVisitas> top = FiltroEstadisticas.ObtenerTopVisitantes(
                lista, DateTime.Today.AddDays(-7), DateTime.Today, 2);
            List<ResumenVisitas> ausentes = FiltroEstadisticas.ObtenerTopAusentes(
                lista, DateTime.Today.AddDays(-7), DateTime.Today, 2);

            Assert.Equal("ana", top[0].NombreUsuario);
            Assert.Equal(2, top[0].CantidadVisitas);
            Assert.Equal("luis", ausentes[0].NombreUsuario);
            Assert.Equal(1, ausentes[0].CantidadVisitas);
        }

        [Fact]
        public void FiltroEstadisticas_ObtenerResumenPersonalCalculaDatos()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.HistorialVisitas.Clear();
            usuario.HistorialMediciones.Clear();
            usuario.Insignias.Clear();

            usuario.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Today.AddDays(-2) });
            usuario.HistorialMediciones.Add(
                new Medicion(DateTime.Today.AddDays(-5), 76, 1.70, 26.3, 30, 90, 88, 95, 50));
            usuario.HistorialMediciones.Add(
                new Medicion(DateTime.Today.AddDays(-1), 74, 1.70, 25.6, 30, 90, 84, 95, 50));
            usuario.Insignias.Add(new Insignias("Logro 1", TipoInsignia.Logro));
            usuario.Insignias.Add(new Insignias("Verguenza 1", TipoInsignia.Verguenza));

            FiltroEstadisticas filtro = new FiltroEstadisticas();
            ResumenPersonal resumen = filtro.ObtenerResumenPersonal(
                usuario, DateTime.Today.AddDays(-7), DateTime.Today);

            Assert.Equal(1, resumen.VisitasEnRango);
            Assert.Equal(-2.0, resumen.CambioPeso);
            Assert.Equal(-4.0, resumen.CambioCintura);
            Assert.Equal(1, resumen.InsigniasLogro);
            Assert.Equal(1, resumen.InsigniasVerguenza);
        }

        [Fact]
        public void FiltroEstadisticas_ObtenerResumenPersonalSinMedicionesSuficientes()
        {
            UsuarioBasico usuario = CrearUsuario();
            usuario.HistorialVisitas = null;
            usuario.HistorialMediciones = new List<Medicion>
            {
                new Medicion(DateTime.Today.AddDays(-2), 70, 1.70, 24.2, 30, 90, 80, 95, 50)
            };
            usuario.Insignias = null;

            FiltroEstadisticas filtro = new FiltroEstadisticas();
            ResumenPersonal resumen = filtro.ObtenerResumenPersonal(
                usuario, DateTime.Today.AddDays(-7), DateTime.Today);

            Assert.Equal(0, resumen.VisitasEnRango);
            Assert.Null(resumen.CambioPeso);
            Assert.Null(resumen.CambioCintura);
            Assert.Equal(0, resumen.InsigniasLogro);
            Assert.Equal(0, resumen.InsigniasVerguenza);
        }

        [Fact]
        public void FiltroEstadisticas_ValidarRangoInvalidoLanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() =>
                FiltroEstadisticas.ValidarRango(DateTime.Today.AddDays(1), DateTime.Today));
        }

        [Fact]
        public void ClaseGimnasioFactory_CreaTodasLasClases()
        {
            List<ClaseGimnasio> clases = ClaseGimnasioFactory.CrearTodas();

            Assert.Equal(5, clases.Count);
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




        // PRUEBAS CON BASE DE DATOS EN MEMORIA (ADMINISTRACION, USUARIO Y GENERADATOS)

        [Fact]
        public void GeneraDatos_InicializarBaseDeDatos_CreaAdminEntrenadoresYUsuarios()
        {
            using GymPlanDbContext db = CrearDbContext();

            GeneraDatos.InicializarBaseDeDatos(db);

            Assert.NotEmpty(db.Administradores);
            Assert.Equal(10, db.Entrenadores.Count());
            Assert.Equal(40, db.UsuariosBasicos.Count());
        }

        [Fact]
        public void AdministracionController_GestionUsuariosYContrasenas_FuncionaCorrectamente()
        {
            using GymPlanDbContext db = CrearDbContext();
            Administrador admin = new Administrador("Admin", "admin", "1234", 30);
            UsuarioBasico cliente = CrearUsuario();
            db.Administradores.Add(admin);
            db.UsuariosBasicos.Add(cliente);
            db.SaveChanges();

            AdministracionController controller = new AdministracionController(db);

            Assert.Equal(2, controller.ObtenerTodosLosUsuarios().Count);

            // Bloquea desactivar administrador
            bool desactivoAdmin = controller.CambiarEstadoUsuario(admin.Id, false, out string msgAdmin);
            Assert.False(desactivoAdmin);
            Assert.Contains("administrador", msgAdmin, StringComparison.OrdinalIgnoreCase);

            // Desactiva y activa usuario básico
            Assert.True(controller.CambiarEstadoUsuario(cliente.Id, false, out _));
            Assert.False(db.Usuarios.First(u => u.Id == cliente.Id).Activo);

            Assert.True(controller.CambiarEstadoUsuario(cliente.Id, true, out _));
            Assert.True(db.Usuarios.First(u => u.Id == cliente.Id).Activo);

            // Valida contraseña corta y resetea contraseña válida
            Assert.False(controller.ResetearContrasena(cliente.Id, "12", out _));
            Assert.True(controller.ResetearContrasena(cliente.Id, "nueva123", out _));
            Assert.Equal("nueva123", db.Usuarios.First(u => u.Id == cliente.Id).Contrasena);
        }

        [Fact]
        public void AdministracionController_CobrarMensualidadYConsultarFacturas_FuncionaCorrectamente()
        {
            using GymPlanDbContext db = CrearDbContext();
            UsuarioBasico cliente = CrearUsuario();
            cliente.FechaProximoPago = DateTime.Today.AddDays(5);
            db.UsuariosBasicos.Add(cliente);
            db.SaveChanges();

            AdministracionController controller = new AdministracionController(db);

            Assert.Null(controller.CobrarMensualidad(cliente.Id, 0m, "Efectivo", out _));
            Assert.Null(controller.CobrarMensualidad(9999, 25000m, "Efectivo", out _));

            DateTime esperadoHasta = cliente.FechaProximoPago.AddMonths(1);
            PagoMensualidad? factura = controller.CobrarMensualidad(
                cliente.Id, 25000m, "SINPE Móvil", out string mensaje);

            Assert.NotNull(factura);
            Assert.Equal(3250m, factura!.ImpuestoIva);
            Assert.Equal(28250m, factura.MontoTotal);
            Assert.Equal(esperadoHasta, cliente.FechaProximoPago);
            Assert.Single(controller.ObtenerFacturas());
            Assert.Single(controller.ObtenerFacturasPorUsuario(cliente.Id));
            Assert.NotEmpty(controller.ObtenerUsuariosParaCobro());
            Assert.Contains("Factura", mensaje);
        }

        [Fact]
        public void UsuarioController_RegistrarAutenticarYRegistrarVisita_FuncionaCorrectamente()
        {
            using GymPlanDbContext db = CrearDbContext();
            UsuarioController controller = new UsuarioController(db);

            Assert.False(controller.RegistrarUsuario("", "user1", "1234", 20, 70, 170, out _));
            Assert.False(controller.RegistrarUsuario("Ana", "user1", "12", 20, 70, 170, out _));
            Assert.False(controller.RegistrarUsuario("Ana", "user1", "1234", 10, 70, 170, out _));
            Assert.False(controller.RegistrarUsuario("Ana", "user1", "1234", 20, 20, 170, out _));
            Assert.False(controller.RegistrarUsuario("Ana", "user1", "1234", 20, 70, 80, out _));

            Assert.True(controller.RegistrarUsuario(
                "Ana Perez", "anaperez", "clave123", 25, 65, 165, out _));
            Assert.False(controller.RegistrarUsuario(
                "Ana Perez", "anaperez", "clave123", 25, 65, 165, out _));

            Assert.Null(controller.Autenticar("", "", out _));
            Assert.Null(controller.Autenticar("anaperez", "malaclave", out _));

            Usuario? usuario = controller.Autenticar("anaperez", "clave123", out _);
            Assert.NotNull(usuario);
            Assert.IsType<UsuarioBasico>(usuario);
            Assert.Single(controller.ObtenerUsuarios());

            Assert.True(controller.RegistrarVisita(usuario!.Id));
            UsuarioBasico? completo = controller.ObtenerUsuarioCompleto(usuario.Id);
            Assert.NotNull(completo);
            Assert.Single(completo!.HistorialVisitas);
            Assert.Contains(completo.Insignias, i => i.Nombre == "Primera visita");

            completo.Activo = false;
            db.SaveChanges();
            Assert.Null(controller.Autenticar("anaperez", "clave123", out string msgInactivo));
            Assert.Contains("desactivada", msgInactivo, StringComparison.OrdinalIgnoreCase);
        }

        private GymPlanDbContext CrearDbContext()
        {
            DbContextOptions<GymPlanDbContext> options = new DbContextOptionsBuilder<GymPlanDbContext>()
                .UseInMemoryDatabase(databaseName: $"GymPlanTest_{Guid.NewGuid()}")
                .Options;

            return new GymPlanDbContext(options);
        }
    }
}