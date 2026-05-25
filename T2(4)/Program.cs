using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Clases;

namespace T2_4_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol a = new Arbol();
            int op;

            do
            {
                Console.Clear();

                Console.WriteLine("---------- MENU ----------");
                Console.WriteLine("1. Registrar Paciente");
                Console.WriteLine("2. Mostrar Pacientes");
                Console.WriteLine("3. Buscar");
                Console.WriteLine("0. Salir");
                Console.WriteLine("--------------------------");

                Console.Write("Ingrese opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Paciente p = new Paciente();
                        Console.Write("Ingrese codigo: ");
                        p.cod = int.Parse(Console.ReadLine());

                        Console.Write("Ingrese nombre: ");
                        p.nomb = Console.ReadLine();

                        a.Insertar(ref a.raiz_principal, p);

                        Console.WriteLine("Paciente registrado");

                        Console.ReadKey();
                        break;

                    case 2:
                        Console.WriteLine("----- PACIENTES -----");
                        a.InOrden(a.raiz_principal);

                        Console.ReadKey();
                        break;
                    case 3:
                        int codBuscar;

                        Console.Write("Ingrese codigo a buscar: ");
                        codBuscar = int.Parse(Console.ReadLine());

                        a.Buscar(a.raiz_principal, codBuscar);

                        Console.ReadKey();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");

                        Console.ReadKey();
                        break;
                }

            } while (op != 0);
        }
    }
}
