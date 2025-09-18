using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perro
{
    internal class Perro
    {
        public Perro(string nombre, string raza, int edad)
        {
            Nombre = nombre;
            Raza = raza;
            Edad = edad;    
        }

        public Perro() { }
  
        public string Nombre { get; set; }
        public string Raza { get; set; }
        public int Edad { get; set; }
    }
}
