using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Paciente
    {
        public int cod;
        public string nomb;

        public override string ToString()
        {
            return $"------------------\n" +
                   $"Codigo: {cod}\n" +
                   $"Nombre: {nomb}\n" +
                   $"------------------";
        }
    }
}
