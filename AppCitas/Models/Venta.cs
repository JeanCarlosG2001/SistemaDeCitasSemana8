using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace AppCitas.Models
{
    public class Venta
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ClienteId { get; set; } // Para saber quién compró
        public int MeretrizId { get; set; } // Para saber quién vendió
        public double Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}