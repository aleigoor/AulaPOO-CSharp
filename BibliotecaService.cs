using System;
using System.Collections.Generic;
using System.Linq;
using AulaPOO.Models;

namespace AulaPOO.Services
{
    public class BibliotecaService
    {
        private List<Livro> _livros;
        private List<Usuario> _usuarios;
        private List<Emprestimo> _emprestimos; // Exercício 2 e 4

        public BibliotecaService()
        {
            _livros = new List<Livro>();
            _usuarios = new List<Usuario>();
            _emprestimos = new List<Emprestimo>();
        }

        public void AdicionarLivro(Livro livro)
        {
            _livros.Add(livro);
            Console.WriteLine($"Livro '{livro.Titulo}' adicionado à biblioteca");
        }

        public void AdicionarUsuario(Usuario usuario)
        {
            _usuarios.Add(usuario);
            Console.WriteLine($"Usuário '{usuario.Nome}' registrado na biblioteca");
        }

        public void RealizarEmprestimo(string isbn, string usuarioNome, int diasEmprestimo = 14)
        {
            var livro = _livros.Find(l => l.ISBN == isbn);
            var usuario = _usuarios.Find(u => u.Nome == usuarioNome);

            if (livro == null)
            {
                Console.WriteLine("Livro não encontrado!");
                return;
            }

            if (usuario == null)
            {
                Console.WriteLine("Usuário não encontrado!");
                return;
            }

            livro.Emprestar();

            if (!livro.Disponivel)
            {
                usuario.AdicionarLivro(livro);

                // Exercício 2: registra o empréstimo com data de devolução
                var emprestimo = new Emprestimo(livro, usuario, diasEmprestimo);
                _emprestimos.Add(emprestimo);
                Console.WriteLine($"Prazo de devolução: {emprestimo.DataDevolucaoPrevista:dd/MM/yyyy}");
            }
        }

        public void RealizarDevolucao(string isbn, string usuarioNome)
        {
            var livro = _livros.Find(l => l.ISBN == isbn);
            var usuario = _usuarios.Find(u => u.Nome == usuarioNome);

            if (livro == null || usuario == null)
            {
                Console.WriteLine("Livro ou usuário não encontrado!");
                return;
            }

            
            var emprestimo = _emprestimos.Find(e =>
                e.Livro == livro && e.Usuario == usuario && !e.Devolvido);

            if (emprestimo == null)
            {
                Console.WriteLine("Empréstimo não encontrado!");
                return;
            }

            emprestimo.RegistrarDevolucao(); // Exercício 4: calcula multa
            livro.Devolver();
            usuario.RemoverLivro(livro);
        }

        // EXERCÍCIO 3:
        public void BuscarLivrosPorAutor(string autor)
        {
            Console.WriteLine($"\n=== BUSCA POR AUTOR: {autor} ===");

            var livrosEncontrados = _livros
                .Where(l => l.Autor.Contains(autor, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (livrosEncontrados.Count == 0)
            {
                Console.WriteLine($"Nenhum livro encontrado do autor '{autor}'.");
                return;
            }

            Console.WriteLine($"Encontrado(s) {livrosEncontrados.Count} livro(s):");
            foreach (var livro in livrosEncontrados)
            {
                Console.WriteLine($"  - {livro.Titulo} ({livro.AnoPublicacao}) | Status: {(livro.Disponivel ? "Disponível" : "Emprestado")}");
            }
        }

        public void ListarTodosLivros()
        {
            Console.WriteLine("\n=== ACERVO DA BIBLIOTECA ===");
            foreach (var livro in _livros)
            {
                livro.ExibirInformacoes();
            }
        }

        public void ListarUsuarios()
        {
            Console.WriteLine("\n=== USUÁRIOS CADASTRADOS ===");
            foreach (var usuario in _usuarios)
            {
                Console.WriteLine($"- {usuario.Nome} ({usuario.Email})");
                if (usuario is UsuarioPremium premium)
                {
                    Console.WriteLine($"  [Premium] Desconto: {premium.Desconto:P}");
                }
            }
        }

        // Exercício 4:
        public void ListarEmprestimosEmAtraso()
        {
            Console.WriteLine("\n=== EMPRÉSTIMOS EM ATRASO ===");
            var emAtraso = _emprestimos
                .Where(e => !e.Devolvido && e.CalcularMulta() > 0)
                .ToList();

            if (emAtraso.Count == 0)
            {
                Console.WriteLine("Nenhum empréstimo em atraso.");
                return;
            }

            foreach (var emp in emAtraso)
            {
                emp.ExibirStatus();
            }
        }
    }
}
