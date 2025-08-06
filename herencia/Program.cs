using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using herencia.NewFolder1;

namespace herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "0952414340", "Juan Fernando ", "Cruz Garcia", 19, "Amarillo", "generente", 150m);
            Console.WriteLine("ID :" + empleado.Id);
            Console.WriteLine("Cédula :" + empleado.Cedula);
            Console.WriteLine("Nombres :" + empleado.Nombres);
            Console.WriteLine("Apellidos :" + empleado.Apellidos);
            Console.WriteLine("Edad :" + empleado.Edad);
            Console.WriteLine("Color :" + empleado.Color);
            Console.WriteLine("Cargo :" + empleado.Cargo);
            Console.WriteLine("Salario :" + empleado.Salario);
            Console.WriteLine();
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(2, "0952414340", "Juan Fernando", "Cruz Garcia", 19, "negro", "Desarrollo de Software", 4.2m);
            Console.WriteLine("ID :" + estudiante.Id);
            Console.WriteLine("Cédula :" + estudiante.Cedula);
            Console.WriteLine("Nombres :" + estudiante.Nombres);
            Console.WriteLine("Apellidos :" + estudiante.Apellidos);
            Console.WriteLine("Edad :" + estudiante.Edad);
            Console.WriteLine("Color :" + estudiante.Color);
            Console.WriteLine("Carrera :" + estudiante.Carrera);
        }
    }
}
