using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Perro
{
    internal class Acciones
    {
        Perro b = new Perro();
        Perro[] ArreglosPerro;
        private Perro[] nuevoArreglo;

        public void AgregarPerro()
        {
            Console.WriteLine("¿Cuantos perros deseas ingresar?");
            int n = Convert.ToInt32(Console.ReadLine());
            ArreglosPerro = new Perro[n];

            for (int i = 0; i < ArreglosPerro.Length; i++)
            {
                b = new Perro();
                Console.WriteLine("Ingresa el nombre del perro");
                b.Nombre = Console.ReadLine();
                Console.WriteLine("Ingresa la raza del perro");
                b.Raza = Console.ReadLine();
                Console.WriteLine("Ingresa la edad del perro");
                b.Edad = Convert.ToInt32(Console.ReadLine());
                ArreglosPerro[i] = new Perro(b.Nombre, b.Raza, b.Edad);
            }
        }

        public void Mostrar()
        {
            int index = 0;
            foreach (var i in ArreglosPerro)
            {
                Console.WriteLine("------------------------");
                Console.WriteLine($"Nombre:{i.Nombre}");
                Console.WriteLine($"Raza:{i.Raza}");
                Console.WriteLine($"Edad:{i.Edad}");
                Console.WriteLine("------------------------");
            }
        }
        public void Modificar()
        {
            Console.WriteLine("Ingresa el ID del perro que deseas modificar");
            int id = Convert.ToInt32(Console.ReadLine());

            if (id >= 0 && id < ArreglosPerro.Length)
            {

                Console.WriteLine("Ingresa el nombre del perro");
                b.Nombre = Console.ReadLine();
                Console.WriteLine("Ingresa la raza del perro");
                b.Raza = Console.ReadLine();
                Console.WriteLine("Ingresa la edad del perro");
                b.Edad = Convert.ToInt32(Console.ReadLine());
                ArreglosPerro[id] = new Perro(b.Nombre, b.Raza, b.Edad);

                Console.WriteLine("Perro modificado");
            }
            else
            {
                Console.WriteLine("ID no valido");
            }
        }
        public void Eliminar()
        {
            Console.WriteLine("Ingresa el ID del perro que deseas eliminar");
            int id = Convert.ToInt32(Console.ReadLine());
            if (id >= 0 && id < ArreglosPerro.Length)
            {
                Perro[] nuevoArreglo = new Perro[ArreglosPerro.Length - 1];
                int k = 0;

                for (int i = 0; i < ArreglosPerro.Length; i++)
                {
                    if (i != id)
                    {
                        nuevoArreglo[k] = ArreglosPerro[i];
                        k++;
                    }
                }
                ArreglosPerro = nuevoArreglo;
                Console.WriteLine("Perro eliminado");
            }
            else
            {
                Console.WriteLine("ID no valido");
            }
        }
        public void Exportar()
        {
            if (ArreglosPerro == null || ArreglosPerro.Length == 0)
            {
                Console.WriteLine("No hay perros para exportar");
                return;
            }
            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\Perros.xlsx";

            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Perros");

                ws.Cell(1, 1).Value = "Nombre";
                ws.Cell(1, 2).Value = "Raza";
                ws.Cell(1, 3).Value = "Edad";

                for (int i = 0; i < ArreglosPerro.Length; i++)
                {
                    ws.Cell(i + 2, 1).Value = ArreglosPerro[i].Nombre;
                    ws.Cell(i + 2, 2).Value = ArreglosPerro[i].Raza;
                    ws.Cell(i + 2, 3).Value = ArreglosPerro[i].Edad;
                }
                wb.SaveAs(ruta);
            }
            Console.WriteLine($"Archivo exportado correctamente en:{ruta}");
        }
    }
}
