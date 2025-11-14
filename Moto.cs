using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVeiculos
{
    internal class Moto : Veiculo, IVeiculo
    {
        public void Ligar()
        {
            Console.WriteLine($"A {Marca} está ligada.");
        }

        public void Desligar()
        {
            Console.WriteLine($"A {Marca} foi desligada.");
        }

        public override int VelocidadeMaxima() => 180;

        public override void ExibirInfo()
        {
            Console.Write("Moto - ");
            base.ExibirInfo();
        }
    }
}
