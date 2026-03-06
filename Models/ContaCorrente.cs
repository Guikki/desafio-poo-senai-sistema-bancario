using System;

namespace sistemaBancario.Models
{
    public class ContaCorrente : ContaBancaria
    {
        public decimal TaxaSaque { get; private set; }

        public ContaCorrente(int numeroConta, string titular, decimal saldoInicial, decimal taxaSaque)
            : base(numeroConta, titular, saldoInicial)
        {
            if (taxaSaque < 0) throw new ArgumentException("Taxa não pode ser negativa.");
            TaxaSaque = taxaSaque;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor de saque deve ser maior que zero.");

            decimal total = valor + TaxaSaque;

            if (Saldo < total)
                throw new InvalidOperationException("Saldo insuficiente para saque + taxa.");

            Saldo -= total;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("[Conta Corrente]");
            base.ExibirDados();
            Console.WriteLine($"Taxa por saque: R$ {TaxaSaque:F2}");
        }
    }
}
