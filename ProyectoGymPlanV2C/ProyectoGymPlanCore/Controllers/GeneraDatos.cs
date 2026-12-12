///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 1 Tecnicas de programacion
///Universidad Politecnica Internacional

using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoGymPlan.Data;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Controllers
{
    public static class GeneraDatos
    {
        public static void InicializarBaseDeDatos(GymPlanDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.Administradores.Any())
            {
                db.Administradores.Add(new Administrador("Administrador GymPlan", "admin", "admin123", 30));
            }

            if (!db.Entrenadores.Any())
            {
                db.Entrenadores.AddRange(GenerarEntrenadoresBase());
            }

            if (!db.UsuariosBasicos.Any())
            {
                db.UsuariosBasicos.AddRange(GenerarUsuariosBase());
            }

            db.SaveChanges();
        }

        private static List<Entrenador> GenerarEntrenadoresBase()
        {
            var lista = new List<Entrenador>();
            for (int i = 1; i <= 10; i++)
            {
                TipoEntrenador tipo = (i % 2 == 0) ? TipoEntrenador.Personal : TipoEntrenador.DeGimnasio;
                lista.Add(new Entrenador($"Entrenador {i}", $"coach{i}", "1234", 25 + (i % 15), 70.0 + (i * 1.5), 22.5, tipo)
                {
                    Altura = 172
                });
            }
            return lista;
        }

        private static List<UsuarioBasico> GenerarUsuariosBase()
        {
            var lista = new List<UsuarioBasico>();
            var rnd = new Random(42);

            for (int i = 1; i <= 40; i++)
            {
                double altura = 155 + (i % 30);
                double peso = 65.0 + (i * 1.2);
                double imc = Math.Round(peso / Math.Pow(altura / 100.0, 2), 2);

                var usuario = new UsuarioBasico($"Usuario {i}", $"user{i}", "1234", 18 + (i % 25), peso, imc)
                {
                    Altura = altura,
                    FechaProximoPago = (i <= 8) ? DateTime.Today.AddDays(3) : DateTime.Today.AddDays(20),
                    MontoMensualidad = 25000m
                };

                int visitas = rnd.Next(1, 12);
                for (int v = 0; v < visitas; v++)
                {
                    usuario.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Now.AddDays(-v * 2) });
                }

                for (int r = 1; r <= 5; r++)
                {
                    var rutina = new Rutina(
                        $"Rutina {r} - Nivel {r}",
                        $"Descripción de rutina {r} para acondicionamiento",
                        DateTime.Now.AddDays(-10 * r),
                        DateTime.Now.AddDays(15 * r));

                    rutina.Ejercicios.Add(new Ejercicio("Press Banca", 4, 10, 40.0 + (r * 5)));
                    rutina.Ejercicios.Add(new Ejercicio("Sentadilla", 4, 12, 50.0 + (r * 5)));
                    rutina.Ejercicios.Add(new Ejercicio("Remo con Barra", 3, 10, 35.0 + (r * 2.5)));
                    usuario.Rutinas.Add(rutina);
                }

                usuario.HistorialMediciones.Add(
                    new Medicion(DateTime.Now.AddDays(-30), peso + 2.0, altura, imc + 0.8, 32, 95, 82, 96, 54));

                lista.Add(usuario);
            }
            return lista;
        }
    }
}
