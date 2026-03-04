using System;
using System.Collections.Generic;

namespace CadastroCliente{
    class Program
    {
        static List<Cliente> listaClientes = new List<Cliente>();

        static void Main(String[] args)
        {
            string opcao = "";
            while (opcao != "0")
            {
                Console.WriteLine("---SISTEMA DE CADASTRO DE CLIENTES---");
                Console.WriteLine("1 - Cadastrar Cliente");
                Console.WriteLine("2 - Listar Clientes");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("Escolha uma opção");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":  Cadastrar();
                    break;
                    case "2": Listar();
                    break;
                }
            }
        }

        static void Cadastrar()
        {
            Console.Write("Digite o ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Digite o Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Digite o Email: ");
            string email = Console.ReadLine();

            listaClientes.Add(new Cliente{Id = id, Nome = nome, Email = email});
            Console.WriteLine("Cliente cadastrado com sucesso! Pressione para sair...");
        }

        static void Listar()
        {
            Console.WriteLine("\n--- Lista de Clientes ---");
            foreach (var c in listaClientes)
            {
                Console.WriteLine(c.ToString());
            }
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }
    }
}