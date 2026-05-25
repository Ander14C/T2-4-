using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        Nodo raiz = null;

        //INSERTAR
        public Nodo raiz_principal = null;

        //INSERTAR
        public void Insertar(ref Nodo raiz, Paciente p)
        {
            if (raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = p;

                raiz = nuevo;
            }
            else
            {
                if (p.cod < raiz.dato.cod)
                {
                    Insertar(ref raiz.izq, p);
                }
                else if (p.cod > raiz.dato.cod)
                {
                    Insertar(ref raiz.der, p);
                }
                else
                {
                    Console.WriteLine("Codigo duplicado");
                }
            }
        }

        //INORDEN
        public void InOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                InOrden(raiz.izq);

                Console.WriteLine(raiz.dato);

                InOrden(raiz.der);
            }
        }
        public void Buscar(Nodo raiz, int cod)
        {
            if (raiz == null)
            {
                Console.WriteLine("Paciente no encontrado");
            }
            else
            {
                if (cod < raiz.dato.cod)
                {
                    Buscar(raiz.izq, cod);
                }
                else if (cod > raiz.dato.cod)
                {
                    Buscar(raiz.der, cod);
                }
                else
                {
                    Console.WriteLine("Paciente encontrado");
                    Console.WriteLine(raiz.dato);
                }
            }
        }
        //MOSTRAR
        public void Mostrar()
        {
            //Llama al metodo InOrden para mostrar el arbol
            InOrden(raiz);
        }
    }
}
