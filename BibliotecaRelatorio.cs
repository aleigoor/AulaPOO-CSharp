using System;
using System.Collections.Generic;
using System.Linq;
using AulaPOO.Models;

namespace AulaPOO.Services
{
    // EXERCÍCIO 5: 
    public class BibliotecaRelatorio
    {
        private List<Livro> _livros;
        private List<Usuario> _usuarios;
        private List<Emprestimo> _emprestimos;

        public BibliotecaRelatorio(List<Livro> livros, List<Usuario> usuarios, List<Emprestimo> emprestimos)
        {
            _livros = livros;
            _usuarios = usuarios;
            _emprestimos = emprestimos;
        }

        public void GerarRelatorioCompleto()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       RELATÓRIO DA BIBLIOTECA          ");
            Console.WriteLine("========================================");

            RelatorioAcervo();
            RelatorioUsuarios();
            RelatorioEmprestimos();
            RelatorioMultas();
        }

        public void RelatorioAcervo()
        {
            Console.WriteLine("\n📚 RELATÓRIO DO ACERVO");
            Console.WriteLine("------------------------");
            Console.WriteLine($"Total de livros: {_livros.Count}");
            Console.WriteLine($"Livros disponíveis: {_livros.Count(l => l.Disponivel)}");
            Console.WriteLine($"Livros emprestados: {_livros.Count(l => !l.Disponivel)}");

            if (_livros.Count > 0)
            {
                double percDisponivel = (double)_livros.Count(l => l.Disponivel) / _livros.Count * 100;
                Console.WriteLine($"Taxa de disponibilidade: {percDisponivel:F1}%");

                // Autor com mais livros
                var autorMaisLivros = _livros
                    .GroupBy(l => l.Autor)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();

                if (autorMaisLivros != null)
                    Console.WriteLine($"Autor com mais livros: {autorMaisLivros.Key} ({autorMaisLivros.Count()} livros)");

                // Média de páginas
                double mediaPaginas = _livros.Average(l => l.Paginas);
                Console.WriteLine($"Média de páginas por livro: {mediaPaginas:F0}");
            }
        }

        public void RelatorioUsuarios()
        {
            Console.WriteLine("\n👥 RELATÓRIO DE USUÁRIOS");
            Console.WriteLine("------------------------");
            Console.WriteLine($"Total de usuários: {_usuarios.Count}");

            int premium = _usuarios.Count(u => u is UsuarioPremium);
            int comum = _usuarios.Count - premium;
            Console.WriteLine($"Usuários comuns: {comum}");
            Console.WriteLine($"Usuários premium: {premium}");

            if (_usuarios.Count > 0)
            {
                var usuarioMaisAtivo = _usuarios
                    .OrderByDescending(u => u.QuantidadeLivrosEmprestados)
                    .FirstOrDefault();

                if (usuarioMaisAtivo != null && usuarioMaisAtivo.QuantidadeLivrosEmprestados > 0)
                    Console.WriteLine($"Usuário com mais empréstimos ativos: {usuarioMaisAtivo.Nome} ({usuarioMaisAtivo.QuantidadeLivrosEmprestados} livros)");
            }
        }

        public void RelatorioEmprestimos()
        {
            Console.WriteLine("\n📋 RELATÓRIO DE EMPRÉSTIMOS");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Total de empréstimos: {_emprestimos.Count}");
            Console.WriteLine($"Em aberto: {_emprestimos.Count(e => !e.Devolvido)}");
            Console.WriteLine($"Concluídos: {_emprestimos.Count(e => e.Devolvido)}");
            Console.WriteLine($"Em atraso: {_emprestimos.Count(e => !e.Devolvido && e.CalcularMulta() > 0)}");
        }

        public void RelatorioMultas()
        {
            Console.WriteLine("\n💰 RELATÓRIO DE MULTAS");
            Console.WriteLine("------------------------");
            decimal totalMultas = _emprestimos.Sum(e => e.CalcularMulta());
            Console.WriteLine($"Total em multas: R$ {totalMultas:F2}");

            var emprestimosComMulta = _emprestimos.Where(e => e.CalcularMulta() > 0).ToList();
            Console.WriteLine($"Empréstimos com multa: {emprestimosComMulta.Count}");

            if (emprestimosComMulta.Count > 0)
            {
                var maiorMulta = emprestimosComMulta.OrderByDescending(e => e.CalcularMulta()).First();
                Console.WriteLine($"Maior multa: R$ {maiorMulta.CalcularMulta():F2} ({maiorMulta.Usuario.Nome} - {maiorMulta.Livro.Titulo})");
            }
        }
    }
}
