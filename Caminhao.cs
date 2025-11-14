using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    internal class Caminhao : Veiculo, IVeiculo
    {

        public void Ligar()
        {
            Console.WriteLine($"O {Marca} ligou o motor.");
        }

        public void Desligar()
        {
            Console.WriteLine($"O {Marca} desligou o motor.");
        }

        public override int VelocidadeMaxima() => 120;

        public override void ExibirInfo()
        {
            Console.Write("Caminhão - ");
            base.ExibirInfo();
        }
    }
}
