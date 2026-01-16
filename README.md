# 🚗 Sistema de Veículos

Sistema de cadastro e controle de veículos desenvolvido em C# com interfaces e herança de classes.

## ✨ Funcionalidades

- ✅ Adicionar carros, motos e caminhões
- ✅ Listar todos os veículos cadastrados
- ✅ Ligar e desligar todos os veículos
- ✅ Exibir informações de cada veículo
- ✅ Comparar velocidades entre veículos
- ✅ Filtrar veículos por tipo

## 🛠️ Tecnologias

- C# 11
- .NET 6+
- Programação Orientada a Objetos
- Interfaces e Herança

## 🚀 Como Usar

### Pré-requisitos
- .NET 6 ou superior
- Visual Studio 2022 ou VS Code

### Instalação

```bash
git clone https://github.com/Denner-Dev/sistema-de-veiculos.git
cd Sistema-de-Veiculos
```

### Executar

```bash
dotnet run
```

## 📁 Estrutura

```
Sistema-de-Veiculos/
├── Program.cs         # Programa principal
├── IVeiculo.cs        # Interface de Veículo
├── Veiculo.cs         # Classe base
├── Carro.cs           # Classe Carro
├── Moto.cs            # Classe Moto
├── Caminhao.cs        # Classe Caminhão
└── README.md          # Este arquivo
```

## 🏗️ Arquitetura

O projeto utiliza padrões POO:
- **Interface IVeiculo** - Define contrato para todos os veículos
- **Classe Base Veiculo** - Propriedades comuns (Marca, Modelo, Ano)
- **Classes Derivadas** - Carro, Moto, Caminhão com características específicas

## 🔍 Classes Principais

### Veiculo (Base)
- Marca
- Modelo
- Ano
- Ligar()
- Desligar()
- ObterVelocidadeMaxima()

### Carro, Moto, Caminhao
Herdam de Veiculo com velocidades máximas específicas

##  Licença

MIT
