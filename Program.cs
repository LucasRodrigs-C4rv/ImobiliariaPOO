﻿using System;
using System.Collections.Generic;

namespace Imobiliaria
{
    class Program
    {
        static void Main()
        {
            List<Imovel> imoveis = new List<Imovel>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== SISTEMA DE ALUGUEL - CORRETORA IMOBILIÁRIA =====");
                Console.WriteLine("1. Cadastrar Casa");
                Console.WriteLine("2. Cadastrar Apartamento");
                Console.WriteLine("3. Listar Imóveis");
                Console.WriteLine("4. Alugar Imóvel");
                Console.WriteLine("5. Disponibilizar Imóvel");
                Console.WriteLine("6. Calcular Aluguel");
                Console.WriteLine("7. Deletar Imóvel");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                string opcao = Console.ReadLine()!;
                Console.Clear();

                if (opcao == "0")
                    break;

                switch (opcao)
                {
                    case "1":
                        CadastrarImovel(imoveis, tipo: "casa");
                        break;

                    case "2":
                        CadastrarImovel(imoveis, tipo: "apartamento");
                        break;

                    case "3":
                        ListarImoveis(imoveis);
                        break;

                    case "4":
                        AlterarStatus(imoveis, true);
                        break;

                    case "5":
                        AlterarStatus(imoveis, false);
                        break;

                    case "6":
                        CalcularAluguel(imoveis);
                        break;

                    case "7":
                        DeletarImovel(imoveis);
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }

        static void CadastrarImovel(List<Imovel> imoveis, string tipo)
        {
            Console.Write("Endereço: ");
            string endereco = Console.ReadLine()!;

            Console.Write("Número: ");
            int numero = int.Parse(Console.ReadLine()!);

            Console.Write("Nome do proprietário: ");
            string nome = Console.ReadLine()!;

            Console.Write("Telefone do proprietário: ");
            string telefone = Console.ReadLine()!;

            Console.Write("CPF do proprietário (somente números): ");
            string cpf = Console.ReadLine()!;

            var proprietario = new Proprietario(nome, telefone, cpf);
            Imovel novoImovel;

            if (tipo == "casa")
                novoImovel = new Casa(endereco, numero, proprietario);
            else
                novoImovel = new Apartamento(endereco, numero, proprietario);

            imoveis.Add(novoImovel);

            Console.WriteLine($"\n{tipo.ToUpper()} cadastrada com sucesso!");
        }

        static void ListarImoveis(List<Imovel> imoveis)
        {
            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            Console.WriteLine("===== LISTA DE IMÓVEIS =====");
            for (int i = 0; i < imoveis.Count; i++)
            {
                var imovel = imoveis[i];
                Console.WriteLine($"{i + 1}. {imovel.GetEndereco()}, nº {imovel.GetNumero()} - {imovel.EstaAlugadoMensagem()}");
            }
        }

        static void AlterarStatus(List<Imovel> imoveis, bool alugar)
        {
            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            ListarImoveis(imoveis);
            Console.Write("\nInforme o número do imóvel: ");
            int indice = int.Parse(Console.ReadLine()!) - 1;

            if (indice < 0 || indice >= imoveis.Count)
            {
                Console.WriteLine("Imóvel inválido!");
                return;
            }

            if (alugar)
            {
                imoveis[indice].Alugar();
                Console.WriteLine("Imóvel alugado com sucesso!");
            }
            else
            {
                imoveis[indice].Disponibilizar();
                Console.WriteLine("Imóvel disponibilizado!");
            }
        }

        static void CalcularAluguel(List<Imovel> imoveis)
        {
            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            ListarImoveis(imoveis);
            Console.Write("\nInforme o número do imóvel: ");
            int indice = int.Parse(Console.ReadLine()!) - 1;

            if (indice < 0 || indice >= imoveis.Count)
            {
                Console.WriteLine("Imóvel inválido!");
                return;
            }

            Console.Write("Informe o número de dias: ");
            int dias = int.Parse(Console.ReadLine()!);

            int valor = imoveis[indice].CalcularAluguel(dias);
            Console.WriteLine($"\nValor total do aluguel: R$ {valor}");
        }

        static void DeletarImovel(List<Imovel> imoveis)
        {
            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            ListarImoveis(imoveis);
            Console.Write("\nInforme o número do imóvel que deseja deletar: ");
            int indice = int.Parse(Console.ReadLine()!) - 1;

            if (indice < 0 || indice >= imoveis.Count)
            {
                Console.WriteLine("Imóvel inválido!");
                return;
            }

            imoveis.RemoveAt(indice);
            Console.WriteLine("Imóvel removido com sucesso!");
        }
    }
}
