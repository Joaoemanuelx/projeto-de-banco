using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadesaleatorias
{
    internal class ContaBancaria
    {
        private decimal saldo { get; set; }
        public string numeroconta { get; set; }
        public string nometitular { get; set; }

        public ContaBancaria(decimal saldo, string numeroConta, string nomeTitular)
        {
            this.numeroconta = numeroConta;
            this.nometitular = nomeTitular;
            this.saldo = 0;
        }

        public void Depositar(decimal valor) 
        {
            if (valor > 0) 
            {
                saldo += valor;
                Console.WriteLine($"Depósito de {valor:C} realizado com sucesso. Saldo atual: {saldo:C}");
            }
            else 
            {
                Console.WriteLine("Valor de depósito inválido.");
            }
        }

        public void Sacar(decimal valor) 
        {
            if (valor > 0 && valor <= saldo) 
            {
                saldo -= valor;
                Console.WriteLine($"Saque de {valor:C} realizado com sucesso. Saldo atual: {saldo:C}");
            }
            else 
            {
                Console.WriteLine("Valor de saque inválido ou saldo insuficiente.");
            }
        }

        public decimal ObterSaldo() 
        {
            return saldo;
        }

        public void ExibirDetalhesConta() 
        {
            Console.WriteLine($"Número da Conta: {numeroconta}");
            Console.WriteLine($"Nome do Titular: {nometitular}");
            Console.WriteLine($"Saldo Atual: {saldo:C}");
        }


    }
}
