using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadesaleatorias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("adicione suas informações bancárias abaixo:");
            Console.WriteLine("Número da conta:");
            string numeroConta = Console.ReadLine();
            Console.WriteLine("Nome do titular:");
            string nomeTitular = Console.ReadLine();

            ContaBancaria conta = new ContaBancaria(0, numeroConta, nomeTitular);
            int opcao;
            do 
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3 - Consultar Saldo");
                Console.WriteLine("4 - Exibir Extrato");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao) 
                {
                    case 1:
                        Console.Write("Digite o valor a depositar: ");
                        decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());
                        conta.Depositar(valorDeposito);
                        break;
                    case 2:
                        Console.Write("Digite o valor a sacar: ");
                        decimal valorSaque = Convert.ToDecimal(Console.ReadLine());
                        conta.Sacar(valorSaque);
                        break;
                    case 3:
                        Console.WriteLine($"Saldo atual: {conta.ObterSaldo():C}");
                        break;
                    case 4:
                        conta.ExibirDetalhesConta();
                        break;
                    case 0:
                        Console.WriteLine("Saindo do sistema. Obrigado por usar nosso serviço!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }

            }while(opcao !=0);




        }
    }
}
