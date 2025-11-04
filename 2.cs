using System;
using System.Collections.Generic;
using System.Linq;

public struct Livro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Ano { get; set; }
    public string Prateleira { get; set; }
}

public class Biblioteca
{
    private List<Livro> livros;

    public Biblioteca()
    {
        livros = new List<Livro>();
    }

    public void CadastrarLivro()
    {
        Livro novoLivro = new Livro();
        
        Console.Write("Digite o título do livro: ");
        novoLivro.Titulo = Console.ReadLine();
        
        Console.Write("Digite o nome do autor: ");
        novoLivro.Autor = Console.ReadLine();
        
        Console.Write("Digite o ano de publicação: ");
        novoLivro.Ano = int.Parse(Console.ReadLine());
        
        Console.Write("Digite a prateleira onde está guardado: ");
        novoLivro.Prateleira = Console.ReadLine();

        livros.Add(novoLivro);
        Console.WriteLine("Livro cadastrado com sucesso!");
    }

    public void ProcurarPorTitulo()
    {
        Console.Write("Digite o título do livro que deseja procurar: ");
        string titulo = Console.ReadLine();

        var livro = livros.FirstOrDefault(l => l.Titulo.ToLower() == titulo.ToLower());
        
        if (livro.Titulo != null)
        {
            Console.WriteLine($"\nLivro encontrado na prateleira: {livro.Prateleira}");
            ExibirDadosLivro(livro);
        }
        else
        {
            Console.WriteLine("Livro não encontrado.");
        }
    }

    public void ListarTodosLivros()
    {
        if (livros.Count == 0)
        {
            Console.WriteLine("Não há livros cadastrados.");
            return;
        }

        Console.WriteLine("\nLista de todos os livros:");
        foreach (var livro in livros)
        {
            ExibirDadosLivro(livro);
        }
    }

    public void BuscarLivrosPorAno()
    {
        Console.Write("Digite o ano de referência: ");
        int anoReferencia = int.Parse(Console.ReadLine());

        var livrosNovos = livros.Where(l => l.Ano > anoReferencia).ToList();
        
        if (livrosNovos.Any())
        {
            Console.WriteLine($"\nLivros publicados depois de {anoReferencia}:");
            foreach (var livro in livrosNovos)
            {
                ExibirDadosLivro(livro);
            }
        }
        else
        {
            Console.WriteLine($"Nenhum livro encontrado após {anoReferencia}.");
        }
    }

    private void ExibirDadosLivro(Livro livro)
    {
        Console.WriteLine("\n-------------------------");
        Console.WriteLine($"Título: {livro.Titulo}");
        Console.WriteLine($"Autor: {livro.Autor}");
        Console.WriteLine($"Ano: {livro.Ano}");
        Console.WriteLine($"Prateleira: {livro.Prateleira}");
        Console.WriteLine("-------------------------");
    }

    public void ExibirMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== SISTEMA DE BIBLIOTECA ===");
            Console.WriteLine("1. Cadastrar novo livro");
            Console.WriteLine("2. Procurar livro por título");
            Console.WriteLine("3. Mostrar todos os livros");
            Console.WriteLine("4. Buscar livros mais novos que um ano");
            Console.WriteLine("0. Sair");
            
            Console.Write("\nEscolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarLivro(); break;
                case "2": ProcurarPorTitulo(); break;
                case "3": ListarTodosLivros(); break;
                case "4": BuscarLivrosPorAno(); break;
                case "0": return;
                default: Console.WriteLine("Opção inválida!"); break;
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();
        biblioteca.ExibirMenu();
    }
}