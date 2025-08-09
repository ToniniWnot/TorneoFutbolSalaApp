using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneoFutSalApp.Modelos
{
    public class Usuario
    {
        // Atributos de la clase Usuario
        private int usuarioId;
        private string nombreUsuario;
        private string contrasena;
        private string nombreCompleto;
        private string email;
        private RolUsuario rolUsuario;
        private DateTime fechaCreacion;
        private DateTime ultimoAcceso;
        private bool activo;

        // Constructor por defecto y constructor con parámetros
        public Usuario() { }

        public Usuario(int usuarioId, string nombreUsuario, string contrasena, string nombreCompleto, string email, RolUsuario rolUsuario, DateTime fechaCreacion, DateTime ultimoAcceso, bool activo)
        {
            this.usuarioId = usuarioId;
            this.nombreUsuario = nombreUsuario;
            this.contrasena = contrasena;
            this.nombreCompleto = nombreCompleto;
            this.email = email;
            this.rolUsuario = rolUsuario;
            this.fechaCreacion = fechaCreacion;
            this.ultimoAcceso = ultimoAcceso;
            this.activo = activo;
        }

        // Propiedades de la clase Usuario
        public int UsuarioId { get => usuarioId; set => usuarioId = value; }
        public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
        public string Contrasena { get => contrasena; set => contrasena = value; }
        public string NombreCompleto { get => nombreCompleto; set => nombreCompleto = value; }
        public string Email { get => email; set => email = value; }
        public RolUsuario RolUsuario { get => rolUsuario; set => rolUsuario = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
        public DateTime UltimoAcceso { get => ultimoAcceso; set => ultimoAcceso = value; }
        public bool Activo { get => activo; set => activo = value; }
    }
}
