using System;
using System.Collections.Generic;

class Program
{
    static List<Ingresso> ingressos = new List<Ingresso>();
    static void Main(string[] args)
    {
        int opcao = 0;

        while (opcao != 3)
        {
            Console.WriteLine("\n=== CONTROLE DE INGRESSOS ===");
            Console.WriteLine("1 - Cadastrar ingresso");
            Console.WriteLine("2 - Listar ingressos vendidos");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    CadastrarIngresso();
                    break;

                case 2:
                    ListarIngressos();
                    break;

                case 3:
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    static void CadastrarIngresso()
    {
        Ingresso novo = new Ingresso();

        Console.Write("Nome do cliente: ");
        novo.NomeCliente = Console.ReadLine();

        Console.Write("Nome do filme: ");
        novo.Filme = Console.ReadLine();

        Console.Write("Número da poltrona: ");
        novo.NumeroPoltrona = int.Parse(Console.ReadLine());

        foreach (Ingresso i in ingressos)
        {
            if (i.Filme.ToLower() == novo.Filme.ToLower() &&
                i.NumeroPoltrona == novo.NumeroPoltrona)
            {
                Console.WriteLine("Essa poltrona já foi vendida para esse filme!");
                return;
            }
        }

        Console.Write("Valor do ingresso: ");
        novo.Valor = double.Parse(Console.ReadLine());

        Console.Write("É meia entrada? (s/n): ");
        string resposta = Console.ReadLine().ToLower();

        novo.MeiaEntrada = (resposta == "s");

        ingressos.Add(novo);

        Console.WriteLine("Ingresso cadastrado com sucesso!");
    }

    static void ListarIngressos()
    {
        if (ingressos.Count == 0)
        {
            Console.WriteLine("Nenhum ingresso vendido.");
            return;
        }

        Console.WriteLine("\n=== INGRESSOS VENDIDOS ===");

        foreach (Ingresso i in ingressos)
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Cliente: " + i.NomeCliente);
            Console.WriteLine("Filme: " + i.Filme);
            Console.WriteLine("Poltrona: " + i.NumeroPoltrona);
            Console.WriteLine("Valor: R$ " + i.Valor.ToString("F2"));

            if (i.MeiaEntrada)
            {
                Console.WriteLine("Tipo: Meia Entrada");
            }
            else
            {
                Console.WriteLine("Tipo: Inteira");
            }
        }
    }
}