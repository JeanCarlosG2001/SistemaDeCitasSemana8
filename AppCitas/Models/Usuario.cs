using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite; // Importamos SQLite

namespace AppCitas.Models
{
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique] //asi usamos para que nadie puede tener el mismo nombre de usuario, evitar repeticiones
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
    }
}
