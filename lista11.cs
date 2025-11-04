using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public struct Banda
{
    public string Nome { get; set; }
    public string GeneroMusical { get; set; }
    public int NumeroIntegrantes { get; set; }
    public int PosicaoRanking { get; set; }
}

public class GerenciadorBandas
{
    private List<Banda> bandas;
    private const string ARQUIVO_DADOS = "bandas.json";

    public GerenciadorBandas()
    {
        bandas = new List<Banda>();
    }

    public void CadastrarBanda()
    {
        Banda novaBanda = new Banda();
        
        Console.Write("Nome da banda: ");
        novaBanda.Nome = Console.ReadLine();
        
        Console.Write("Gênero musical: ");
        novaBanda.GeneroMusical = Console.ReadLine();
        
        Console.Write("Número de integrantes: ");
        novaBanda.NumeroIntegrantes = int.Parse(Console.ReadLine());
        
        Console.Write("Posição no ranking: ");
        novaBanda.PosicaoRanking = int.Parse(Console.ReadLine());

        bandas.Add(novaBanda);
    }

    public void ListarBandas()
    {
        if (bandas.Count == 0)
        {
            Console.WriteLine("Nenhuma banda cadastrada.");
            return;
        }

        foreach (var banda in bandas)
        {
            ExibirDadosBanda(banda);
        }
    }

    public void SalvarDados()
    {
        string jsonString = JsonSerializer.Serialize(bandas);
        File.WriteAllText(ARQUIVO_DADOS, jsonString);
        Console.WriteLine("Dados salvos com sucesso!");
    }

    public void CarregarDados()
    {
        if (File.Exists(ARQUIVO_DADOS))
        {
            string jsonString = File.ReadAllText(ARQUIVO_DADOS);
            bandas = JsonSerializer.Deserialize<List<Banda>>(jsonString);
            Console.WriteLine("Dados carregados com sucesso!");
        }
    }

    public void BuscarPorRanking()
    {
        Console.Write("Digite a posição no ranking: ");
        int posicao = int.Parse(Console.ReadLine());

        var bandasEncontradas = bandas.Where(b => b.PosicaoRanking == posicao).ToList();
        
        if (bandasEncontradas.Any())
        {
            foreach (var banda in bandasEncontradas)
            {
                ExibirDadosBanda(banda);
            }
        }
        else
        {
            Console.WriteLine("Nenhuma banda encontrada nesta posição.");
        }
    }

    public void BuscarPorGenero()
    {
        Console.Write("Digite o gênero musical: ");
        string genero = Console.ReadLine();

        var bandasEncontradas = bandas.Where(b => b.GeneroMusical.ToLower() == genero.ToLower()).ToList();
        
        if (bandasEncontradas.Any())
        {
            foreach (var banda in bandasEncontradas)
            {
                ExibirDadosBanda(banda);
            }
        }
        else
        {
            Console.WriteLine("Nenhuma banda encontrada deste gênero.");
        }
    }

    public void BuscarPorNome()
    {
        Console.Write("Digite o nome da banda: ");
        string nome = Console.ReadLine();

        var banda = bandas.FirstOrDefault(b => b.Nome.ToLower() == nome.ToLower());
        
        if (banda.Nome != null)
        {
            ExibirDadosBanda(banda);
        }
        else
        {
            Console.WriteLine("Banda não encontrada.");
        }
    }

    public void ExcluirBanda()
    {
        Console.Write("Digite o nome da banda a ser excluída: ");
        string nome = Console.ReadLine();

        var banda = bandas.FirstOrDefault(b => b.Nome.ToLower() == nome.ToLower());
        
        if (banda.Nome != null)
        {
            bandas.Remove(banda);
            Console.WriteLine("Banda excluída com sucesso!");
        }
        else
        {
            Console.WriteLine("Banda não encontrada.");
        }
    }

    public void AlterarBanda()
    {
        Console.Write("Digite o nome da banda a ser alterada: ");
        string nome = Console.ReadLine();

        int index = bandas.FindIndex(b => b.Nome.ToLower() == nome.ToLower());
        
        if (index >= 0)
        {
            Console.WriteLine("Digite os novos dados:");
            Banda bandaAtualizada = new Banda();
            
            Console.Write("Nome da banda: ");
            bandaAtualizada.Nome = Console.ReadLine();
            
            Console.Write("Gênero musical: ");
            bandaAtualizada.GeneroMusical = Console.ReadLine();
            
            Console.Write("Número de integrantes: ");
            bandaAtualizada.NumeroIntegrantes = int.Parse(Console.ReadLine());
            
            Console.Write("Posição no ranking: ");
            bandaAtualizada.PosicaoRanking = int.Parse(Console.ReadLine());

            bandas[index] = bandaAtualizada;
            Console.WriteLine("Banda atualizada com sucesso!");
        }
        else
        {
            Console.WriteLine("Banda não encontrada.");
        }
    }

    private void ExibirDadosBanda(Banda banda)
    {
        Console.WriteLine("\nDados da Banda:");
        Console.WriteLine($"Nome: {banda.Nome}");
        Console.WriteLine($"Gênero: {banda.GeneroMusical}");
        Console.WriteLine($"Integrantes: {banda.NumeroIntegrantes}");
        Console.WriteLine($"Posição no Ranking: {banda.PosicaoRanking}");
    }

    public void ExibirMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== MENU DE GERENCIAMENTO DE BANDAS ===");
            Console.WriteLine("1. Cadastrar banda");
            Console.WriteLine("2. Listar todas as bandas");
            Console.WriteLine("3. Buscar por ranking");
            Console.WriteLine("4. Buscar por gênero");
            Console.WriteLine("5. Buscar por nome");
            Console.WriteLine("6. Excluir banda");
            Console.WriteLine("7. Alterar dados de banda");
            Console.WriteLine("8. Salvar dados");
            Console.WriteLine("9. Carregar dados");
            Console.WriteLine("0. Sair");
            
            Console.Write("\nEscolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarBanda(); break;
                case "2": ListarBandas(); break;
                case "3": BuscarPorRanking(); break;
                case "4": BuscarPorGenero(); break;
                case "5": BuscarPorNome(); break;
                case "6": ExcluirBanda(); break;
                case "7": AlterarBanda(); break;
                case "8": SalvarDados(); break;
                case "9": CarregarDados(); break;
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
        GerenciadorBandas gerenciador = new GerenciadorBandas();
        gerenciador.ExibirMenu();
    }
}