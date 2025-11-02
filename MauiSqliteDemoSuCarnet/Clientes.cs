using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiSqliteDemoSuCarnet
{
    [Table("Clientes")]
    public class Clientes
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("Id")]

        public int Id { get; set; }
        [Column("nombrecliente")]
        public string ?NombreCliente { get; set; }
        [Column("movil")]
        public string? Movil { get; set; }
        [Column("email")]
        public string? Email { get; set; }
    }
}
