using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public struct DataNascimento
{
    public int Mes { get; set; }   // 1..12
    public int Ano { get; set; }
}

public struct Gado
{
    public string Codigo { get; set; }
    public double LeiteSemana { get; set; } // litros por semana
    public double AlimSemana { get; set; }  // quilos por semana
    public DataNascimento Nasc { get; set; }
    public char Abate { get; set; } // 'S' ou 'N'
}

public class Fazenda
{
    private List<Gado> animais = new List<Gado>();
    private const string ARQUIVO = "gado.json";

    public void LerBaseDados()
    {
        Console.Write("Quantos animais deseja cadastrar (N)? ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Valor inválido.");
            return;
        }

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\n--- Animal #{i+1} ---");
            Gado g = new Gado();

            Console.Write("Código: ");
            g.Codigo = Console.ReadLine().Trim();

            g.LeiteSemana = LerDouble("Litros de leite por semana: ");
            g.AlimSemana = LerDouble("Quilos de alimento por semana: ");

            g.Nasc = new DataNascimento();
            g.Nasc.Mes = LerIntEntre("Mês de nascimento (1-12): ", 1, 12);
            g.Nasc.Ano = LerInt("Ano de nascimento: ");

            g.Abate = 'N';
            animais.Add(g);
        }
    }

    private double LerDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double v)) return v;
            Console.WriteLine("Valor inválido. Digite novamente.");
        }
    }

    private int LerInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int v)) return v;
            Console.WriteLine("Valor inválido. Digite novamente.");
        }
    }

    private int LerIntEntre(string prompt, int min, int max)
    {
        while (true)
        {
            int v = LerInt(prompt);
            if (v >= min && v <= max) return v;
            Console.WriteLine($"Valor deve estar entre {min} e {max}.");
        }
    }

    public void PreencherAbate()
    {
        DateTime hoje = DateTime.Today;
        for (int i = 0; i < animais.Count; i++)
        {
            var g = animais[i];
            int anos = CalcularIdadeEmAnos(g.Nasc, hoje);
            char abate = (anos > 5 || g.LeiteSemana < 40.0) ? 'S' : 'N';
            g.Abate = abate;
            animais[i] = g;
        }
        Console.WriteLine("Campo 'abate' atualizado com base nas regras.");
    }

    private int CalcularIdadeEmAnos(DataNascimento nasc, DateTime hoje)
    {
        int anos = hoje.Year - nasc.Ano;
        if (hoje.Month < nasc.Mes) anos--;
        return anos;
    }

    public double TotalLeiteSemana()
    {
        return animais.Sum(a => a.LeiteSemana);
    }

    public double TotalAlimSemana()
    {
        return animais.Sum(a => a.AlimSemana);
    }

    public void ListarAnimaisParaAbate()
    {
        var lista = animais.Where(a => a.Abate == 'S').ToList();
        if (!lista.Any())
        {
            Console.WriteLine("Nenhum animal marcado para abate.");
            return;
        }

        Console.WriteLine("\nAnimais para abate:");
        foreach (var a in lista) ExibirGado(a);
    }

    private void ExibirGado(Gado g)
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Código: {g.Codigo}");
        Console.WriteLine($"Leite (semana): {g.LeiteSemana} L");
        Console.WriteLine($"Alimento (semana): {g.AlimSemana} kg");
        Console.WriteLine($"Nascimento: {g.Nasc.Mes:D2}/{g.Nasc.Ano}");
        Console.WriteLine($"Abate: {g.Abate}");
    }

    public void ListarTodos()
    {
        if (!animais.Any())
        {
            Console.WriteLine("Nenhum animal cadastrado.");
            return;
        }
        foreach (var g in animais) ExibirGado(g);
    }

    public void SalvarDados()
    {
        var json = JsonSerializer.Serialize(animais, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ARQUIVO, json);
        Console.WriteLine($"Dados salvos em '{ARQUIVO}'.");
    }

    public void CarregarDados()
    {
        if (!File.Exists(ARQUIVO))
        {
            Console.WriteLine("Arquivo de dados não encontrado.");
            return;
        }
        var json = File.ReadAllText(ARQUIVO);
        animais = JsonSerializer.Deserialize<List<Gado>>(json) ?? new List<Gado>();
        Console.WriteLine("Dados carregados.");
    }

    public void ExibirMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== CONTROLE FAZENDA DE GADO ===");
            Console.WriteLine("1. Ler / cadastrar base de dados");
            Console.WriteLine("2. Atualizar campo 'abate' (regras)");
            Console.WriteLine("3. Retornar total de leite (L/semana)");
            Console.WriteLine("4. Retornar total de alimento (kg/semana)");
            Console.WriteLine("5. Listar animais para abate");
            Console.WriteLine("6. Listar todos os animais");
            Console.WriteLine("7. Salvar dados");
            Console.WriteLine("8. Carregar dados");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");

            string op = Console.ReadLine().Trim();
            switch (op)
            {
                case "1": LerBaseDados(); break;
                case "2": PreencherAbate(); break;
                case "3":
                    Console.WriteLine($"Total de leite por semana: {TotalLeiteSemana():F2} L");
                    break;
                case "4":
                    Console.WriteLine($"Total de alimento por semana: {TotalAlimSemana():F2} kg");
                    break;
                case "5": ListarAnimaisParaAbate(); break;
                case "6": ListarTodos(); break;
                case "7": SalvarDados(); break;
                case "8": CarregarDados(); break;
                case "0": return;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        Fazenda fazenda = new Fazenda();
        fazenda.ExibirMenu();
    }
}