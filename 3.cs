using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public struct Eletrodomestico
{
    public string Nome { get; set; }
    public double Potencia { get; set; }  // em kW
    public double TempoAtivo { get; set; } // em horas por dia
}

public class ControladorEnergia
{
    private List<Eletrodomestico> eletrodomesticos;
    private const string ARQUIVO_DADOS = "eletrodomesticos.json";

    public ControladorEnergia()
    {
        eletrodomesticos = new List<Eletrodomestico>();
    }

    public void CadastrarEletrodomestico()
    {
        Eletrodomestico novo = new Eletrodomestico();
        
        Console.Write("Nome do eletrodoméstico: ");
        novo.Nome = Console.ReadLine();
        
        Console.Write("Potência (kW): ");
        novo.Potencia = double.Parse(Console.ReadLine());
        
        Console.Write("Tempo médio ativo por dia (horas): ");
        novo.TempoAtivo = double.Parse(Console.ReadLine());

        eletrodomesticos.Add(novo);
        Console.WriteLine("Eletrodoméstico cadastrado com sucesso!");
    }

    public void ListarEletrodomesticos()
    {
        if (eletrodomesticos.Count == 0)
        {
            Console.WriteLine("Nenhum eletrodoméstico cadastrado.");
            return;
        }

        foreach (var item in eletrodomesticos)
        {
            ExibirDadosEletrodomestico(item);
        }
    }

    public void SalvarDados()
    {
        string jsonString = JsonSerializer.Serialize(eletrodomesticos);
        File.WriteAllText(ARQUIVO_DADOS, jsonString);
        Console.WriteLine("Dados salvos com sucesso!");
    }

    public void CarregarDados()
    {
        if (File.Exists(ARQUIVO_DADOS))
        {
            string jsonString = File.ReadAllText(ARQUIVO_DADOS);
            eletrodomesticos = JsonSerializer.Deserialize<List<Eletrodomestico>>(jsonString);
            Console.WriteLine("Dados carregados com sucesso!");
        }
    }

    public void BuscarPorNome()
    {
        Console.Write("Digite o nome do eletrodoméstico: ");
        string nome = Console.ReadLine();

        var item = eletrodomesticos.FirstOrDefault(e => e.Nome.ToLower() == nome.ToLower());
        
        if (item.Nome != null)
        {
            ExibirDadosEletrodomestico(item);
        }
        else
        {
            Console.WriteLine("Eletrodoméstico não encontrado.");
        }
    }

    public void BuscarPorConsumo()
    {
        Console.Write("Digite o consumo diário em kW para pesquisa: ");
        double consumoLimite = double.Parse(Console.ReadLine());

        var itens = eletrodomesticos.Where(e => e.Potencia * e.TempoAtivo > consumoLimite).ToList();
        
        if (itens.Any())
        {
            Console.WriteLine($"\nEletrodomésticos que consomem mais que {consumoLimite} kW por dia:");
            foreach (var item in itens)
            {
                ExibirDadosEletrodomestico(item);
            }
        }
        else
        {
            Console.WriteLine("Nenhum eletrodoméstico encontrado com esse consumo.");
        }
    }

    public void CalcularConsumoTotal()
    {
        Console.Write("Digite o valor do kW/h em R$: ");
        double valorKwh = double.Parse(Console.ReadLine());

        double consumoDiario = eletrodomesticos.Sum(e => e.Potencia * e.TempoAtivo);
        double consumoMensal = consumoDiario * 30;
        double custoDiario = consumoDiario * valorKwh;
        double custoMensal = consumoMensal * valorKwh;

        Console.WriteLine("\nConsumo Total:");
        Console.WriteLine($"Diário: {consumoDiario:F2} kW (R$ {custoDiario:F2})");
        Console.WriteLine($"Mensal: {consumoMensal:F2} kW (R$ {custoMensal:F2})");
    }

    private void ExibirDadosEletrodomestico(Eletrodomestico item)
    {
        double consumoDiario = item.Potencia * item.TempoAtivo;
        Console.WriteLine("\n-------------------------");
        Console.WriteLine($"Nome: {item.Nome}");
        Console.WriteLine($"Potência: {item.Potencia} kW");
        Console.WriteLine($"Tempo ativo: {item.TempoAtivo} horas/dia");
        Console.WriteLine($"Consumo diário: {consumoDiario:F2} kW");
        Console.WriteLine("-------------------------");
    }

    public void ExibirMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== CONTROLE DE CONSUMO DE ENERGIA ===");
            Console.WriteLine("1. Cadastrar eletrodoméstico");
            Console.WriteLine("2. Listar eletrodomésticos");
            Console.WriteLine("3. Buscar por nome");
            Console.WriteLine("4. Buscar por consumo");
            Console.WriteLine("5. Calcular consumo total");
            Console.WriteLine("6. Salvar dados");
            Console.WriteLine("7. Carregar dados");
            Console.WriteLine("0. Sair");
            
            Console.Write("\nEscolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarEletrodomestico(); break;
                case "2": ListarEletrodomesticos(); break;
                case "3": BuscarPorNome(); break;
                case "4": BuscarPorConsumo(); break;
                case "5": CalcularConsumoTotal(); break;
                case "6": SalvarDados(); break;
                case "7": CarregarDados(); break;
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
        ControladorEnergia controlador = new ControladorEnergia();
        controlador.ExibirMenu();
    }
}