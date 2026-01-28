using System;
using System.Collections.Generic;
using System.Text;

namespace Conexion_Externa.Models
{
    public class Empleados
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public double Salario { get; set; }

        public bool opcion { get; set; }
    }
}
