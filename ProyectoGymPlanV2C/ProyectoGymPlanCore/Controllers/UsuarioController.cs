using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProyectoGymPlan.Data;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Controllers
{
    public class UsuarioController
    {
        private readonly GymPlanDbContext db;

        public UsuarioController(GymPlanDbContext db)
        {
            this.db = db;
        }

        public Usuario? Autenticar(string nombreUsuario, string contrasena, out string mensajeError)
        {
            mensajeError = string.Empty;
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                mensajeError = "Complete todos los campos.";
                return null;
            }

            string userNorm = nombreUsuario.Trim().ToLower();
            Usuario? encontrado = db.Usuarios.FirstOrDefault(u => u.NombreUsuario.ToLower() == userNorm);

            if (encontrado == null || encontrado.Contrasena != contrasena)
            {
                mensajeError = "Usuario o contraseña incorrectos.";
                return null;
            }

            if (!encontrado.Activo)
            {
                mensajeError = "Su cuenta está desactivada. Contacte al administrador.";
                return null;
            }

            if (encontrado is UsuarioBasico)
            {
                return ObtenerUsuarioCompleto(encontrado.Id);
            }

            return encontrado;
        }

        public List<UsuarioBasico> ObtenerUsuarios()
        {
            return db.UsuariosBasicos
                .Include(u => u.Rutinas).ThenInclude(r => r.Ejercicios)
                .Include(u => u.Insignias)
                .Include(u => u.HistorialVisitas)
                .Include(u => u.HistorialMediciones)
                .Include(u => u.Pagos)
                .Where(u => u.Activo)
                .ToList();
        }

        public UsuarioBasico? ObtenerUsuarioCompleto(int id)
        {
            return db.UsuariosBasicos
                .Include(u => u.Rutinas).ThenInclude(r => r.Ejercicios)
                .Include(u => u.Insignias)
                .Include(u => u.HistorialVisitas)
                .Include(u => u.HistorialMediciones)
                .Include(u => u.Pagos)
                .FirstOrDefault(u => u.Id == id);
        }

        public bool RegistrarUsuario(
            string nombre, string nombreUsuario, string contrasena,
            int edad, double peso, double altura, out string mensaje)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                mensaje = "Complete el nombre, el usuario y la contraseña.";
                return false;
            }
            if (contrasena.Length < 4) { mensaje = "La contraseña debe tener al menos 4 caracteres."; return false; }
            if (edad < 12 || edad > 100) { mensaje = "La edad debe estar entre 12 y 100 años."; return false; }
            if (peso < 30 || peso > 300) { mensaje = "El peso debe estar entre 30 y 300 kg."; return false; }
            if (altura < 100 || altura > 250) { mensaje = "La altura debe estar entre 100 y 250 cm."; return false; }

            string userNorm = nombreUsuario.Trim().ToLower();
            if (db.Usuarios.Any(u => u.NombreUsuario.ToLower() == userNorm))
            {
                mensaje = "Ese nombre de usuario ya está en uso.";
                return false;
            }

            double imc = Math.Round(peso / Math.Pow(altura / 100.0, 2), 2);
            var nuevo = new UsuarioBasico(nombre.Trim(), nombreUsuario.Trim(), contrasena, edad, peso, imc)
            {
                Altura = altura
            };
            nuevo.HistorialMediciones[0].Altura = altura;

            db.UsuariosBasicos.Add(nuevo);
            db.SaveChanges();

            mensaje = "Usuario registrado correctamente. Ya puede iniciar sesión.";
            return true;
        }

        public bool RegistrarVisita(int usuarioBasicoId)
        {
            var usuarioGuardado = ObtenerUsuarioCompleto(usuarioBasicoId);
            if (usuarioGuardado == null) return false;

            DateTime? ultimaVisita = usuarioGuardado.HistorialVisitas
                .OrderByDescending(v => v.Fecha)
                .Select(v => (DateTime?)v.Fecha)
                .FirstOrDefault();

            if (ultimaVisita.HasValue && (DateTime.Now.Date - ultimaVisita.Value.Date).Days >= 7)
            {
                if (!usuarioGuardado.Insignias.Any(i => i.Nombre == "Ausencia de 7 días"))
                {
                    usuarioGuardado.Insignias.Add(new Insignias("Ausencia de 7 días", TipoInsignia.Verguenza));
                }
            }

            usuarioGuardado.HistorialVisitas.Add(new ClaseVisitaGimnasio { Fecha = DateTime.Now });

            if (!usuarioGuardado.Insignias.Any(i => i.Nombre == "Primera visita"))
            {
                usuarioGuardado.Insignias.Add(new Insignias("Primera visita", TipoInsignia.Logro));
            }

            db.SaveChanges();
            return true;
        }
    }
}