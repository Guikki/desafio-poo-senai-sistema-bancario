using System;
using sistemaBancario.Models;

namespace sistemaBancario
{
    class Program
    {
        static void Main(string[] args)
        {
            var banco = new Banco();
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n=== SISTEMA BANCÁRIO (POO) ===");
                Console.WriteLine("1 - Criar Conta Corrente (taxa por saque)");
                Console.WriteLine("2 - Criar Conta Poupança (rendimento)");
                Console.WriteLine("3 - Criar Conta Empresarial (limite empréstimo)");
                Console.WriteLine("4 - Listar Contas");
                Console.WriteLine("5 - Depositar");
                Console.WriteLine("6 - Sacar");
                Console.WriteLine("7 - Aplicar Rendimento (Poupança)");
                Console.WriteLine("8 - Solicitar Empréstimo (Empresarial)");
                Console.WriteLine("0 - Sair");

                Console.Write("Escolha: ");
                opcao = LerInt();

                try
                {
                    switch (opcao)
                    {
                        case 1: CriarContaCorrente(banco); break;
                        case 2: CriarContaPoupanca(banco); break;
                        case 3: CriarContaEmpresarial(banco); break;
                        case 4: banco.ListarContas(); break;
                        case 5: Depositar(banco); break;
                        case 6: Sacar(banco); break;
                        case 7: AplicarRendimento(banco); break;
                        case 8: SolicitarEmprestimo(banco); break;
                        case 0: Console.WriteLine("Encerrando..."); break;
                        default: Console.WriteLine("Opção inválida."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }

        // ================== MELHORIA: LER NÚMERO DE CONTA ÚNICO ==================
        static int LerNumeroContaUnico(Banco banco)
        {
            while (true)
            {
                Console.Write("Número da conta: ");
                int numero = LerInt();

                // Se já existe qualquer conta com esse número, bloqueia na hora
                if (banco.BuscarConta(numero) != null)
                {
                    Console.WriteLine("Já existe uma conta com esse número. Digite outro.\n");
                    continue;
                }

                return numero;
            }
        }

        // ================== FUNÇÕES DO MENU ==================

        static void CriarContaCorrente(Banco banco)
        {
            int numero = LerNumeroContaUnico(banco);

            Console.Write("Titular: ");
            string titular = Console.ReadLine();

            Console.Write("Saldo inicial: ");
            decimal saldo = LerDecimal();

            Console.Write("Taxa por saque (ex: 2,50): ");
            decimal taxa = LerDecimal();

            banco.AdicionarConta(new ContaCorrente(numero, titular, saldo, taxa));
            Console.WriteLine("Conta Corrente criada!");
        }

        static void CriarContaPoupanca(Banco banco)
        {
            int numero = LerNumeroContaUnico(banco);

            Console.Write("Titular: ");
            string titular = Console.ReadLine();

            Console.Write("Saldo inicial: ");
            decimal saldo = LerDecimal();

            Console.Write("Rendimento mensal (% - ex: 0,5 para 0,5%): ");
            decimal perc = LerDecimal();
            decimal taxa = perc / 100m;

            banco.AdicionarConta(new ContaPoupanca(numero, titular, saldo, taxa));
            Console.WriteLine("Conta Poupança criada!");
        }

        static void CriarContaEmpresarial(Banco banco)
        {
            int numero = LerNumeroContaUnico(banco);

            Console.Write("Titular: ");
            string titular = Console.ReadLine();

            Console.Write("Saldo inicial: ");
            decimal saldo = LerDecimal();

            Console.Write("Limite de empréstimo: ");
            decimal limite = LerDecimal();

            banco.AdicionarConta(new ContaEmpresarial(numero, titular, saldo, limite));
            Console.WriteLine("Conta Empresarial criada!");
        }

        static void Depositar(Banco banco)
        {
            var conta = PedirConta(banco);
            if (conta == null) return;

            Console.Write("Valor do depósito: ");
            decimal valor = LerDecimal();

            conta.Depositar(valor);
            Console.WriteLine("Depósito realizado!");
            conta.ExibirDados();
        }

        static void Sacar(Banco banco)
        {
            var conta = PedirConta(banco);
            if (conta == null) return;

            Console.Write("Valor do saque: ");
            decimal valor = LerDecimal();

            conta.Sacar(valor);
            Console.WriteLine("Saque realizado!");
            conta.ExibirDados();
        }

        static void AplicarRendimento(Banco banco)
        {
            var conta = PedirConta(banco);
            if (conta == null) return;

            if (conta is ContaPoupanca poupanca)
            {
                poupanca.AplicarRendimento();
                Console.WriteLine("Rendimento aplicado!");
                poupanca.ExibirDados();
            }
            else
            {
                Console.WriteLine("Operação apenas para Conta Poupança.");
            }
        }

        static void SolicitarEmprestimo(Banco banco)
        {
            var conta = PedirConta(banco);
            if (conta == null) return;

            if (conta is ContaEmpresarial empresarial)
            {
                Console.Write("Valor do empréstimo: ");
                decimal valor = LerDecimal();

                empresarial.SolicitarEmprestimo(valor);
                Console.WriteLine("Empréstimo creditado no saldo!");
                empresarial.ExibirDados();
            }
            else
            {
                Console.WriteLine("Operação apenas para Conta Empresarial.");
            }
        }

        static ContaBancaria PedirConta(Banco banco)
        {
            Console.Write("Número da conta: ");
            int numero = LerInt();

            var conta = banco.BuscarConta(numero);
            if (conta == null)
            {
                Console.WriteLine("Conta não encontrada.");
                return null;
            }
            return conta;
        }

        // ================== LEITURAS SEGURAS ==================

        static int LerInt()
        {
            while (true)
            {
                string entrada = Console.ReadLine();
                if (int.TryParse(entrada, out int valor))
                    return valor;

                Console.Write("Inválido. Digite um número inteiro: ");
            }
        }

        static decimal LerDecimal()
        {
            while (true)
            {
                string entrada = Console.ReadLine();
                entrada = entrada.Replace('.', ',');

                if (decimal.TryParse(entrada, out decimal valor))
                    return valor;

                Console.Write("Inválido. Digite um decimal (ex: 10,50): ");
            }
        }
    }
}