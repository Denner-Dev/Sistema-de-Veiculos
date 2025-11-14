using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    internal abstract class Veiculo
    {

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }

        public virtual void ExibirInfo()
        {
            Console.WriteLine($"Marca: {Marca} - Modelo: {Modelo} - Ano: {Ano}");
        }

        public abstract int VelocidadeMaxima();
    }
}
