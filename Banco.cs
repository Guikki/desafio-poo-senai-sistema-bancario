using System;
using System.Collections.Generic;
using System.Linq;
using sistemaBancario.Models;

namespace sistemaBancario
{
    public class Banco
    {
        private readonly List<ContaBancaria> _contas = new();

        public void AdicionarConta(ContaBancaria conta)
        {
            if (_contas.Any(c => c.NumeroConta == conta.NumeroConta))
                throw new InvalidOperationException("Já existe uma conta com esse número.");

            _contas.Add(conta);
        }

        public ContaBancaria BuscarConta(int numeroConta)
        {
            return _contas.FirstOrDefault(c => c.NumeroConta == numeroConta);
        }

        public void ListarContas()
        {
            if (_contas.Count == 0)
            {
                Console.WriteLine("Nenhuma conta cadastrada.");
                return;
            }

            foreach (var conta in _contas)
            {
                Console.WriteLine("---------------------------------");
                conta.ExibirDados(); // polimorfismo
            }
            Console.WriteLine("---------------------------------");
        }
    }
}
