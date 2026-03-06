using System;

namespace sistemaBancario.Models
{
    public abstract class ContaBancaria
    {
        public int NumeroConta { get; private set; }
        public string Titular { get; private set; }
        public decimal Saldo { get; protected set; }

        protected ContaBancaria(int numeroConta, string titular, decimal saldoInicial)
        {
            if (numeroConta <= 0) throw new ArgumentException("Número da conta deve ser maior que zero.");
            if (string.IsNullOrWhiteSpace(titular)) throw new ArgumentException("Titular não pode ser vazio.");
            if (saldoInicial < 0) throw new ArgumentException("Saldo inicial não pode ser negativo.");

            NumeroConta = numeroConta;
            Titular = titular;
            Saldo = saldoInicial;
        }

        public virtual void Depositar(decimal valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor de depósito deve ser maior que zero.");
            Saldo += valor;
        }

        public abstract void Sacar(decimal valor); // polimorfismo

        public virtual void ExibirDados()
        {
            Console.WriteLine($"Conta: {NumeroConta} | Titular: {Titular} | Saldo: R$ {Saldo:F2}");
        }
    }
}
