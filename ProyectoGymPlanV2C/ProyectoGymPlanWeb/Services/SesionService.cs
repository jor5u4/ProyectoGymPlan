using System;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Web.Services
{
    public class SesionService
    {
        public Usuario? UsuarioActual { get; private set; }
        public event Action? OnCambio;

        public bool EstaLogueado => UsuarioActual != null;
        public bool EsBasico => UsuarioActual is UsuarioBasico;
        public bool EsEntrenador => UsuarioActual is Entrenador;
        public bool EsAdmin => UsuarioActual is Administrador;

        public UsuarioBasico? ComoBasico => UsuarioActual as UsuarioBasico;

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
            OnCambio?.Invoke();
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
            OnCambio?.Invoke();
        }
    }
}