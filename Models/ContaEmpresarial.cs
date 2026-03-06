using System;

namespace sistemaBancario.Models
{
    public class ContaEmpresarial : ContaBancaria
    {
        public decimal LimiteEmprestimo { get; private set; }

        public ContaEmpresarial(int numeroConta, string titular, decimal saldoInicial, decimal limiteEmprestimo)
            : base(numeroConta, titular, saldoInicial)
        {
            if (limiteEmprestimo < 0) throw new ArgumentException("Limite não pode ser negativo.");
            LimiteEmprestimo = limiteEmprestimo;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor de saque deve ser maior que zero.");

            if (valor > Saldo + LimiteEmprestimo)
                throw new InvalidOperationException("Limite excedido (saldo + limite).");

            Saldo -= valor; // pode ficar negativo
        }

        public void SolicitarEmprestimo(decimal valor)
        {
            if (valor <= 0) throw new ArgumentException("Valor deve ser maior que zero.");
            if (valor > LimiteEmprestimo) throw new InvalidOperationException("Valor excede o limite.");

            Saldo += valor;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("[Conta Empresarial]");
            base.ExibirDados();
            Console.WriteLine($"Limite de empréstimo: R$ {LimiteEmprestimo:F2}");
        }
    }
}
