using System;
using System.Collections.Generic;

namespace SistemaVeiculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            List<Veiculo> veiculos = new List<Veiculo>();
            Veiculo veiculoSelecionado;

            while (continuar)
            {
                Console.WriteLine("\n=== MENU DE OPERAÇÕES ===");
                Console.WriteLine("1 - Adicionar novo veículo");
                Console.WriteLine("2 - Listar todos os veículos");
                Console.WriteLine("3 - Ligar todos os veículos");
                Console.WriteLine("4 - Desligar todos os veículos");
                Console.WriteLine("5 - Exibir informações de um veículo");
                Console.WriteLine("6 - Comparar velocidades entre dois veículos");
                Console.WriteLine("7 - Filtrar veículos por tipo (Carro, Moto ou Caminhão)");
                Console.WriteLine("0 - Sair do programa\n");

                Console.Write("Selecione o indice desejado: ");
                string resposta = Console.ReadLine();

                switch (resposta)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 1 - Adicionar novo veículo\n");
                        Console.WriteLine("1 - Adicionar carro");
                        Console.WriteLine("2 - Adicionar moto");
                        Console.WriteLine("3 - Adicionar caminhao\n");
                        Console.Write("Opção: ");
                        int opcao = Convert.ToInt32(Console.ReadLine());

                        if (opcao == 1)
                        {
                            veiculoSelecionado = new Carro();

                            Console.Write("Informe a marca do carro: ");
                            veiculoSelecionado.Marca = Console.ReadLine().Trim();

                            Console.Write("Informe o modelo do carro: ");
                            veiculoSelecionado.Modelo = Console.ReadLine().Trim();

                            Console.Write("Informe o ano do carro: ");
                            veiculoSelecionado.Ano = Convert.ToInt32(Console.ReadLine().Trim());

                            veiculos.Add(veiculoSelecionado);
                            Console.WriteLine("Carro adicionado com sucesso!");
                        }
                        else if (opcao == 2)
                        {
                            veiculoSelecionado = new Moto();

                            Console.Write("Informe a marca da moto: ");
                            veiculoSelecionado.Marca = Console.ReadLine().Trim();

                            Console.Write("Informe o modelo da moto: ");
                            veiculoSelecionado.Modelo = Console.ReadLine().Trim();

                            Console.Write("Informe o ano da moto: ");
                            veiculoSelecionado.Ano = Convert.ToInt32(Console.ReadLine().Trim());

                            veiculos.Add(veiculoSelecionado);
                            Console.WriteLine("Moto adicionada com sucesso!");
                        }
                        else if (opcao == 3)
                        {
                            veiculoSelecionado = new Caminhao();

                            Console.Write("Informe a marca do caminhão: ");
                            veiculoSelecionado.Marca = Console.ReadLine().Trim();

                            Console.Write("Informe o modelo do caminhão: ");
                            veiculoSelecionado.Modelo = Console.ReadLine().Trim();

                            Console.Write("Informe o ano do caminhão: ");
                            veiculoSelecionado.Ano = Convert.ToInt32(Console.ReadLine().Trim());

                            veiculos.Add(veiculoSelecionado);
                            Console.WriteLine("Caminhão adicionado com sucesso!");
                        }
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 2 - Listar todos os veículos\n");
                        foreach (Veiculo veiculo in veiculos)
                        {
                            veiculo.ExibirInfo();
                        }
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 3 - Ligar todos os veículos\n");

                        foreach (IVeiculo veiculo in veiculos)
                        {
                            veiculo.Ligar();
                        }
                        Console.WriteLine("Todos os veículos foram ligados");
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 4 - Desligar todos os veículos\n");

                        foreach (IVeiculo veiculo in veiculos)
                        {

                            veiculo.Desligar();
                        }
                        Console.WriteLine("Todos os veículos foram desligados");
                        break;
                    case "5":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 5 - Exibir informações de um veículo\n");
                        for (int i = 0; i < veiculos.Count; i++)
                        {
                            Console.Write($"{i + 1}. ");
                            veiculos[i].ExibirInfo();
                        }
                        Console.Write("\nSelecione o veiculo: ");
                        int veiculoDesejado = int.Parse(Console.ReadLine()) - 1;

                        if (veiculoDesejado >= 0 && veiculoDesejado < veiculos.Count)
                        {
                            Console.Write("Veiculo selecionado: ");
                            veiculos[veiculoDesejado].ExibirInfo();
                            Console.WriteLine($"Velocidade máxima: {veiculos[veiculoDesejado].VelocidadeMaxima()} km/h");
                        }
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 6 - Comparar velocidades entre dois veículos\n");

                        for (int i = 0; i < veiculos.Count; i++)
                        {
                            Console.Write($"{i + 1}. ");
                            veiculos[i].ExibirInfo();
                        }

                        Console.Write("\nEscolha o primeiro veículo: ");
                        int v1 = int.Parse(Console.ReadLine()) - 1;

                        Console.Write("Escolha o segundo veículo: ");
                        int v2 = int.Parse(Console.ReadLine()) - 1;

                        if (v1 >= 0 && v1 < veiculos.Count &&
                            v2 >= 0 && v2 < veiculos.Count)
                        {
                            int vel1 = veiculos[v1].VelocidadeMaxima();
                            int vel2 = veiculos[v2].VelocidadeMaxima();

                            Console.WriteLine("\n--- Comparação ---");
                            Console.WriteLine($"{veiculos[v1].Modelo}: {vel1} km/h");
                            Console.WriteLine($"{veiculos[v2].Modelo}: {vel2} km/h");

                            if (vel1 > vel2)
                                Console.WriteLine($"{veiculos[v1].Modelo} é mais rápido.");
                            else if (vel2 > vel1)
                                Console.WriteLine($"{veiculos[v2].Modelo} é mais rápido.");
                            else
                                Console.WriteLine("Ambos possuem a mesma velocidade máxima.");
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;

                    case "7":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 7 - Filtrar veículos por tipo (Carro, Moto ou Caminhão)\n");

                        Console.WriteLine("\nDigite 'CARRO' para listar carros / Digite 'MOTO' para listar motos / Digite 'CAMINHAO' para listar caminhões");
                        Console.Write("Escolha um filtro acima: ");
                        string filtro = Console.ReadLine().Trim().ToUpper();

                        Console.WriteLine();

                        if (filtro == "CARRO")
                        {
                            Console.WriteLine("--- Somente Carros ---");
                            foreach (Veiculo v in veiculos)
                                if (v is Carro)
                                    v.ExibirInfo();
                        }
                        else if (filtro == "MOTO")
                        {
                            Console.WriteLine("--- Somente Motos ---");
                            foreach (Veiculo v in veiculos)
                                if (v is Moto)
                                    v.ExibirInfo();
                        }
                        else if (filtro == "CAMINHAO")
                        {
                            Console.WriteLine("--- Somente Caminhões ---");
                            foreach (Veiculo v in veiculos)
                                if (v is Caminhao)
                                    v.ExibirInfo();
                        }
                        else
                        {
                            Console.WriteLine("Filtro inválido!");
                        }
                        break;

                    case "0":
                        Console.Clear();
                        Console.WriteLine("Indice escolhido: 0 - Sair do programa\n");
                        continuar = false;
                        Console.WriteLine("Encerrando o programa... Até logo!");
                        break;
                    default:
                        Console.WriteLine("Indice inexistente!");
                        break;
                }
            }
        }
    }
}
