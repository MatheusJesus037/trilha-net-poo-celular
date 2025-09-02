# 📱 Desafio POO - Celular
Este projeto foi desenvolvido como parte do **desafio da Trilha .NET POO da DIO**, com o objetivo de praticar conceitos de **Programação Orientada a Objetos (POO)** em C#.  
O desafio consiste em criar uma abstração de um **celular**, permitindo que diferentes marcas e modelos tenham seu próprio comportamento, garantindo maior reuso de código.

---

## 🚀 Funcionalidades
- Criar instâncias de celulares de diferentes marcas (Nokia e iPhone).
- Realizar ações comuns de um celular:
  - **Ligar**
  - **Receber ligação**
  - **Instalar aplicativo** (com comportamento específico para cada marca)

---

## 🛠️ Tecnologias Utilizadas
- .NET 6 (pode ser atualizado para .NET 7/8)
- C#
- POO (Abstração, Herança e Polimorfismo)

---

## 📂 Estrutura do Projeto
    📂 CelularPOO
     ┣ 📂 Models
     ┃ ┣ 📜 Smartphone.cs      # Classe abstrata base
     ┃ ┣ 📜 Nokia.cs           # Implementação para Nokia
     ┃ ┗ 📜 Iphone.cs          # Implementação para iPhone
     ┣ 📜 Program.cs           # Classe principal com exemplos de uso
     ┣ 📜 CelularPOO.csproj    # Configuração do projeto .NET

> Dica: crie a solução rapidamente com:
>
>     dotnet new console -n CelularPOO

---

## 🧩 Código do Projeto (copie e cole nos arquivos indicados)

### 1) CelularPOO/CelularPOO.csproj
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net6.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
      </PropertyGroup>
    </Project>

### 2) CelularPOO/Program.cs
    using CelularPOO.Models;

    // Exemplo de uso das classes
    Nokia nokia = new Nokia("123456", "Nokia 3310", "111111111111111", 64);
    nokia.Ligar();
    nokia.InstalarAplicativo("Snake");

    Console.WriteLine("--------------------");

    Iphone iphone = new Iphone("654321", "iPhone 14 Pro", "999999999999999", 256);
    iphone.ReceberLigacao();
    iphone.InstalarAplicativo("WhatsApp");

### 3) CelularPOO/Models/Smartphone.cs
    namespace CelularPOO.Models
    {
        public abstract class Smartphone
        {
            public string Numero { get; set; }
            protected string Modelo { get; set; }
            protected string IMEI { get; set; }
            protected int Memoria { get; set; }

            public Smartphone(string numero, string modelo, string imei, int memoria)
            {
                Numero = numero;
                Modelo = modelo;
                IMEI = imei;
                Memoria = memoria;
            }

            public void Ligar()
            {
                Console.WriteLine("Ligando...");
            }

            public void ReceberLigacao()
            {
                Console.WriteLine("Recebendo ligação...");
            }

            // Cada marca implementa sua própria forma de instalar apps
            public abstract void InstalarAplicativo(string nomeApp);
        }
    }

### 4) CelularPOO/Models/Nokia.cs
    namespace CelularPOO.Models
    {
        public class Nokia : Smartphone
        {
            public Nokia(string numero, string modelo, string imei, int memoria)
                : base(numero, modelo, imei, memoria)
            { }

            public override void InstalarAplicativo(string nomeApp)
            {
                Console.WriteLine($"Instalando {nomeApp} pela loja da Nokia...");
            }
        }
    }

### 5) CelularPOO/Models/Iphone.cs
    namespace CelularPOO.Models
    {
        public class Iphone : Smartphone
        {
            public Iphone(string numero, string modelo, string imei, int memoria)
                : base(numero, modelo, imei, memoria)
            { }

            public override void InstalarAplicativo(string nomeApp)
            {
                Console.WriteLine($"Instalando {nomeApp} pela App Store no iPhone...");
            }
        }
    }

---

## ▶️ Como Executar o Projeto
1. Clone o repositório:
   
       git clone https://github.com/MatheusJesus037/trilha-net-poo-celular.git

2. Acesse a pasta do projeto:

       cd trilha-net-poo-celular/CelularPOO

3. Restaure, compile e execute:

       dotnet restore
       dotnet build
       dotnet run

---

## 📖 Exemplo de Saída
    Ligando...
    Instalando Snake pela loja da Nokia...
    --------------------
    Recebendo ligação...
    Instalando WhatsApp pela App Store no iPhone...

---

## ✨ Autor
Feito com dedicação por **Matheus Costa de Jesus**  
GitHub: https://github.com/MatheusJesus037
