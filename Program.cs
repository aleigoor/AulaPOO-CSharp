using System;
using AulaPOO.Models;
using AulaPOO.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE BIBLIOTECA - POO em C# ===\n");

        var biblioteca = new BibliotecaService();

        // ── Criando livros ──
        var livro1 = new Livro("Clean Code", "Robert C. Martin", "978-0132350884", 2008, 431);
        var livro2 = new Livro("Design Patterns", "Gang of Four", "978-0201633610", 1994, 395);
        var livro3 = new Livro("The Pragmatic Programmer", "Robert C. Martin", "978-0135957059", 2019, 352);
        var livro4 = new Livro("C# in Depth", "Jon Skeet", "978-1617294532", 2019, 528);

        biblioteca.AdicionarLivro(livro1);
        biblioteca.AdicionarLivro(livro2);
        biblioteca.AdicionarLivro(livro3);
        biblioteca.AdicionarLivro(livro4);

        // ── Criando usuários ──
        var usuario1 = new Usuario("Ana Silva", 25, "ana@email.com");
        var usuario2 = new UsuarioPremium("Carlos Souza", 30, "carlos@email.com", 0.15m);

        biblioteca.AdicionarUsuario(usuario1);
        biblioteca.AdicionarUsuario(usuario2);

        Console.WriteLine("\n--- Listando todos os livros ---");
        biblioteca.ListarTodosLivros();

        Console.WriteLine("\n--- Listando usuários ---");
        biblioteca.ListarUsuarios();

        // ── Realizando empréstimos ──
        Console.WriteLine("\n--- Realizando empréstimos ---");
        biblioteca.RealizarEmprestimo("978-0132350884", "Ana Silva", 14);
        biblioteca.RealizarEmprestimo("978-0201633610", "Carlos Souza", 14);

        // ── Exercício 1: Testando DVD ──
        Console.WriteLine("\n--- Exercício 1: Testando DVD ---");
        var dvd1 = new DVD("Matrix", "Wachowski", 1999, 136);
        dvd1.ExibirInformacoes();
        dvd1.Emprestar(usuario1);
        dvd1.ExibirInformacoes();
        dvd1.Devolver(usuario1);
        dvd1.ExibirInformacoes();

        // ── Exercício 3: Busca por autor ──
        Console.WriteLine("\n--- Exercício 3: Busca por autor ---");
        biblioteca.BuscarLivrosPorAutor("Robert C. Martin");
        biblioteca.BuscarLivrosPorAutor("Jon Skeet");

        // ── Exercício 4: Devolução com multa ──
        Console.WriteLine("\n--- Exercício 4: Devolução com cálculo de multa ---");
        biblioteca.RealizarDevolucao("978-0132350884", "Ana Silva");

        // ── Verificando empréstimos em atraso ──
        biblioteca.ListarEmprestimosEmAtraso();

        // ── Exercício 5: Relatório estatístico ──
        Console.WriteLine("\n--- Exercício 5: Relatório Estatístico ---");

        // Acesso direto às listas para o relatório (simplificado para demo)
        var livros = new System.Collections.Generic.List<Livro> { livro1, livro2, livro3, livro4 };
        var usuarios = new System.Collections.Generic.List<Usuario> { usuario1, usuario2 };
        var emprestimos = new System.Collections.Generic.List<Emprestimo>();

        var relatorio = new BibliotecaRelatorio(livros, usuarios, emprestimos);
        relatorio.GerarRelatorioCompleto();

        Console.WriteLine("\n=== FIM DA DEMONSTRAÇÃO ===");
    }
}
