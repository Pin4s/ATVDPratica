using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> nomes      = new List<string>();
    static List<string> grupos     = new List<string>();
    static List<double> cargas     = new List<double>();
    static List<int>    repeticoes = new List<int>();

    static void Main(string[] args)
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.Clear();
            ExibirMenu();
            opcao = LerOpcao();

            switch (opcao)
            {
                case 1: AdicionarExercicio();  break;
                case 2: ListarExercicios();    break;
                case 3: BuscarPorNome();       break;
                case 4: FiltrarPorGrupo();     break;
                case 5: CalcularCargaTotal();  break;
                case 6: ExibirMaisPesado();    break;
                case 7: RemoverExercicio();    break;
                case 0: Console.WriteLine("\n  Encerrando o sistema. Ate logo!"); break;
                default: Console.WriteLine("\n  Opcao invalida! Tente novamente."); break;
            }

            if (opcao != 0)
            {
                Console.Write("\n  Pressione ENTER para voltar ao menu...");
                Console.ReadLine();
            }
        }
    }

    // mostrar  menu
    static void ExibirMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("     SISTEMA DE TREINO - ACADEMIA       ");
        Console.WriteLine("========================================");
        Console.WriteLine("  1 - Adicionar exercicio");
        Console.WriteLine("  2 - Listar exercicios");
        Console.WriteLine("  3 - Buscar exercicio por nome");
        Console.WriteLine("  4 - Filtrar por grupo muscular");
        Console.WriteLine("  5 - Calcular carga total do treino");
        Console.WriteLine("  6 - Exibir exercicio mais pesado");
        Console.WriteLine("  7 - Remover exercicio");
        Console.WriteLine("  0 - Sair");
        Console.WriteLine("========================================");
    }

    // ler e validar
    static int LerOpcao()
    {
        Console.Write("  Escolha uma opcao: ");
        if (int.TryParse(Console.ReadLine(), out int opcao))
            return opcao;
        return -1;
    }

    // verifica se tem cadastro 
    static bool ListaVazia()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("\n  Nenhum exercicio cadastrado.");
            return true;
        }
        return false;
    }

    // exibe um exercicio pelo indice
    static void ExibirExercicio(int i)
    {
        Console.WriteLine("  ----------------------------------------");
        Console.WriteLine($"  Nome       : {nomes[i]}");
        Console.WriteLine($"  Grupo      : {grupos[i]}");
        Console.WriteLine($"  Carga      : {cargas[i]} kg");
        Console.WriteLine($"  Repeticoes : {repeticoes[i]}");
        Console.WriteLine("  ----------------------------------------");
    }

    static void AdicionarExercicio()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("         ADICIONAR EXERCICIO            ");
        Console.WriteLine("========================================\n");

        string nome = "";
        while (string.IsNullOrWhiteSpace(nome))
        {
            Console.Write("  Nome do exercicio: ");
            nome = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nome))
                Console.WriteLine("  Nome nao pode ser vazio.\n");
        }

        string grupo = "";
        while (string.IsNullOrWhiteSpace(grupo))
        {
            Console.Write("  Grupo muscular (ex: Peito, Perna, Costas): ");
            grupo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(grupo))
                Console.WriteLine("  Grupo nao pode ser vazio.\n");
        }

        double carga = -1;
        while (carga < 0)
        {
            Console.Write("  Carga (kg): ");
            if (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
            {
                carga = -1;
                Console.WriteLine("  Carga invalida. Digite um numero maior ou igual a 0.\n");
            }
        }

        int reps = 0;
        while (reps < 1)
        {
            Console.Write("  Repeticoes: ");
            if (!int.TryParse(Console.ReadLine(), out reps) || reps < 1)
            {
                reps = 0;
                Console.WriteLine("  Repeticoes invalidas. Digite um numero maior ou igual a 1.\n");
            }
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

        Console.WriteLine("\n  Exercicio adicionado com sucesso!");
    }

    static void ListarExercicios()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("          LISTA DE EXERCICIOS           ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        Console.WriteLine($"  {"#",-4} {"Nome",-20} {"Grupo",-12} {"Carga (kg)",-12} {"Repeticoes"}");
        Console.WriteLine($"  {"----",-4} {"--------------------",-20} {"------------",-12} {"----------",-12} {"----------"}");

        for (int i = 0; i < nomes.Count; i++)
            Console.WriteLine($"  {i + 1,-4} {nomes[i],-20} {grupos[i],-12} {cargas[i],-12} {repeticoes[i]}");

        Console.WriteLine($"\n  Total: {nomes.Count} exercicio(s)");
    }

    static void BuscarPorNome()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("       BUSCAR EXERCICIO POR NOME        ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        Console.Write("  Nome do exercicio: ");
        string busca = Console.ReadLine();

        int indice = -1;
        for (int i = 0; i < nomes.Count; i++)
        {
            if (nomes[i].Equals(busca, StringComparison.OrdinalIgnoreCase))
            {
                indice = i;
                break;
            }
        }

        Console.WriteLine();
        if (indice == -1)
            Console.WriteLine("  Exercicio nao encontrado.");
        else
        {
            Console.WriteLine("  Exercicio encontrado!\n");
            ExibirExercicio(indice);
        }
    }

    static void FiltrarPorGrupo()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("      FILTRAR POR GRUPO MUSCULAR        ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        Console.Write("  Grupo muscular: ");
        string filtro = Console.ReadLine();

        bool achou = false;
        Console.WriteLine();

        for (int i = 0; i < grupos.Count; i++)
        {
            if (grupos[i].Equals(filtro, StringComparison.OrdinalIgnoreCase))
            {
                ExibirExercicio(i);
                achou = true;
            }
        }

        if (!achou)
            Console.WriteLine($"  Nenhum exercicio encontrado para o grupo \"{filtro}\".");
    }

    static void CalcularCargaTotal()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("        CARGA TOTAL DO TREINO           ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        double total = cargas.Sum();

        for (int i = 0; i < nomes.Count; i++)
            Console.WriteLine($"  {nomes[i],-20} {cargas[i]} kg");

        Console.WriteLine($"\n  Total: {total} kg");
    }

    static void ExibirMaisPesado()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("        EXERCICIO MAIS PESADO           ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        int indice = 0;
        for (int i = 1; i < cargas.Count; i++)
        {
            if (cargas[i] > cargas[indice])
                indice = i;
        }

        Console.WriteLine("  Exercicio mais pesado:\n");
        ExibirExercicio(indice);
    }

    static void RemoverExercicio()
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine("           REMOVER EXERCICIO            ");
        Console.WriteLine("========================================\n");

        if (ListaVazia()) return;

        Console.Write("  Nome do exercicio a remover: ");
        string busca = Console.ReadLine();

        int indice = -1;
        for (int i = 0; i < nomes.Count; i++)
        {
            if (nomes[i].Equals(busca, StringComparison.OrdinalIgnoreCase))
            {
                indice = i;
                break;
            }
        }

        Console.WriteLine();
        if (indice == -1)
        {
            Console.WriteLine("  Exercicio nao encontrado.");
        }
        else
        {
            string removido = nomes[indice];
            nomes.RemoveAt(indice);
            grupos.RemoveAt(indice);
            cargas.RemoveAt(indice);
            repeticoes.RemoveAt(indice);
            Console.WriteLine($"  Exercicio \"{removido}\" removido com sucesso.");
        }
    }
}
