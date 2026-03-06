using System;

namespace sistemaBancario.Models
{
    public class ContaPoupanca : ContaBancaria
    {
        public decimal TaxaRendimentoMensal { get; private set; } // ex: 0.005 = 0,5%

        public ContaPoupanca(int numeroConta, string titular, decimal saldoInicial, decimal taxaRendimentoMensal)
            : base(numeroConta, titular, saldoInicial)
        {
            if (taxaRendimentoMensal < 0) throw new ArgumentException("Rendimento não pode ser negativo.");
            TaxaRendimentoMensal = taxaRendimentoMensal;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor de saque deve ser maior que zero.");
            if (Saldo < valor) throw new InvalidOperationException("Saldo insuficiente.");

            Saldo -= valor;
        }

        public void AplicarRendimento()
        {
            Saldo += (Saldo * TaxaRendimentoMensal);
        }

        public override void ExibirDados()
        {
            Console.WriteLine("[Conta Poupança]");
            base.ExibirDados();
            Console.WriteLine($"Rendimento mensal: {TaxaRendimentoMensal * 100:F2}%");
        }
    }
}
