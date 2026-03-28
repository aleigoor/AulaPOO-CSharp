using System;
using AulaPOO.Models;

namespace AulaPOO.Models
{
    // EXERCÍCIO 2:
    // EXERCÍCIO 4:
    public class Emprestimo
    {
        public Livro Livro { get; private set; }
        public Usuario Usuario { get; private set; }
        public DateTime DataEmprestimo { get; private set; }
        public DateTime DataDevolucaoPrevista { get; private set; }
        public DateTime? DataDevolucaoReal { get; private set; }

        
        private const decimal MULTA_POR_DIA = 2.50m;

        public bool Devolvido => DataDevolucaoReal.HasValue;

        public Emprestimo(Livro livro, Usuario usuario, int diasEmprestimo = 14)
        {
            // Exercício 2:
            if (diasEmprestimo <= 0)
                throw new ArgumentException("A quantidade de dias de empréstimo deve ser positiva!");

            Livro = livro;
            Usuario = usuario;
            DataEmprestimo = DateTime.Now;
            DataDevolucaoPrevista = DataEmprestimo.AddDays(diasEmprestimo);
            DataDevolucaoReal = null;
        }

        public void RegistrarDevolucao()
        {
            if (Devolvido)
            {
                Console.WriteLine("Este empréstimo já foi devolvido.");
                return;
            }

            DataDevolucaoReal = DateTime.Now;

            // Exercício 4:
            decimal multa = CalcularMulta();

            Console.WriteLine($"\n--- Devolução Registrada ---");
            Console.WriteLine($"Livro: {Livro.Titulo}");
            Console.WriteLine($"Usuário: {Usuario.Nome}");
            Console.WriteLine($"Data prevista: {DataDevolucaoPrevista:dd/MM/yyyy}");
            Console.WriteLine($"Data de devolução: {DataDevolucaoReal:dd/MM/yyyy}");

            if (multa > 0)
            {
                int diasAtraso = (DataDevolucaoReal.Value - DataDevolucaoPrevista).Days;
                Console.WriteLine($"⚠️  Atraso de {diasAtraso} dia(s). Multa: R$ {multa:F2}");
            }
            else
            {
                Console.WriteLine("✅ Devolvido no prazo. Sem multa!");
            }
        }

        // Exercício 4:
        public decimal CalcularMulta()
        {
            DateTime dataReferencia = DataDevolucaoReal ?? DateTime.Now;
            int diasAtraso = (dataReferencia - DataDevolucaoPrevista).Days;

            if (diasAtraso <= 0)
                return 0;

            return diasAtraso * MULTA_POR_DIA;
        }

        public void ExibirStatus()
        {
            Console.WriteLine($"\n--- Status do Empréstimo ---");
            Console.WriteLine($"Livro: {Livro.Titulo}");
            Console.WriteLine($"Usuário: {Usuario.Nome}");
            Console.WriteLine($"Emprestado em: {DataEmprestimo:dd/MM/yyyy}");
            Console.WriteLine($"Devolução prevista: {DataDevolucaoPrevista:dd/MM/yyyy}");

            if (Devolvido)
            {
                Console.WriteLine($"Devolvido em: {DataDevolucaoReal:dd/MM/yyyy}");
            }
            else
            {
                decimal multaAtual = CalcularMulta();
                if (multaAtual > 0)
                    Console.WriteLine($"⚠️  Em atraso! Multa acumulada: R$ {multaAtual:F2}");
                else
                    Console.WriteLine("✅ Dentro do prazo.");
            }
        }
    }
}
