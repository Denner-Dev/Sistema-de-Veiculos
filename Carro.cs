using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    internal class Carro : Veiculo, IVeiculo
    {
        public void Ligar()
        {
            Console.WriteLine($"O {Marca} foi ligado.");
        }

        public void Desligar()
        {
            Console.WriteLine($"O {Marca} foi desligado.");
        }

        public override int VelocidadeMaxima() => 160;

        public override void ExibirInfo()
        {
            Console.Write("Carro - ");
            base.ExibirInfo();
        }
    }
}
