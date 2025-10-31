using System;
using System.Collections.Generic;
using System.Linq;

class Tarefa
{
    public int Id { get; private set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public int Prioridade { get; set; } // 1=Alta, 2=Média, 3=Baixa
    public string Status { get; private set; } // Aberta, Fechada, Cancelada
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataConclusao { get; private set; }

    public Tarefa(int id, string titulo, string descricao, int prioridade)
    {
        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        Prioridade = prioridade;
        Status = "Aberta";
        DataCriacao = DateTime.Now;
        DataConclusao = null;
    }

    public void Concluir()
    {
        if (Status == "Aberta")
        {
            Status = "Fechada";
            DataConclusao = DateTime.Now;
        }
    }

    public void Cancelar()
    {
        if (Status == "Aberta")
        {
            Status = "Cancelada";
            DataConclusao = DateTime.Now;
        }
    }

    public void Reabrir()
    {
        if (Status == "Fechada" || Status == "Cancelada")
        {
            Status = "Aberta";
            DataConclusao = null;
        }
    }

    public override string ToString()
    {
        string prioridadeTxt = Prioridade == 1 ? "Alta" : (Prioridade == 2 ? "Média" : "Baixa");
        string dataConc = DataConclusao.HasValue ? DataConclusao.Value.ToShortDateString() : "-";
        return $"[ID:{Id}] {Titulo} ({prioridadeTxt}) - {Status} - Criada: {DataCriacao.ToShortDateString()} - Conclusão: {dataConc}";
    }

    public override bool Equals(object obj)
    {
        if (obj == null || !(obj is Tarefa)) return false;
        Tarefa t = (Tarefa)obj;
        return this.Id == t.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}

class Projeto
{
    public int Id { get; private set; }
    public string Nome { get; set; }
    private List<Tarefa> tarefas;

    public Projeto(int id, string nome)
    {
        Id = id;
        Nome = nome;
        tarefas = new List<Tarefa>();
    }

    public void AdicionarTarefa(Tarefa t)
    {
        tarefas.Add(t);
    }

    public bool RemoverTarefa(Tarefa t)
    {
        return tarefas.Remove(t);
    }

    public Tarefa BuscarTarefa(Tarefa t)
    {
        return tarefas.Find(x => x.Equals(t));
    }

    public List<Tarefa> TarefasPorStatus(string s)
    {
        return tarefas.Where(x => x.Status == s).ToList();
    }

    public List<Tarefa> TarefasPorPrioridade(int p)
    {
        return tarefas.Where(x => x.Prioridade == p).ToList();
    }

    public int TotalAbertas() => tarefas.Count(x => x.Status == "Aberta");
    public int TotalFechadas() => tarefas.Count(x => x.Status == "Fechada");
    public int TotalCanceladas() => tarefas.Count(x => x.Status == "Cancelada");

    public List<Tarefa> ListarTarefas() => tarefas;

    public override string ToString()
    {
        return $"Projeto {Id}: {Nome} - Tarefas: {tarefas.Count} (Abertas: {TotalAbertas()}, Fechadas: {TotalFechadas()}, Canceladas: {TotalCanceladas()})";
    }

    public override bool Equals(object obj)
    {
        if (obj == null || !(obj is Projeto)) return false;
        Projeto p = (Projeto)obj;
        return this.Id == p.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}

class Projetos
{
    private List<Projeto> itens;

    public Projetos()
    {
        itens = new List<Projeto>();
    }

    public bool Adicionar(Projeto p)
    {
        if (!itens.Contains(p))
        {
            itens.Add(p);
            return true;
        }
        return false;
    }

    public bool Remover(Projeto p)
    {
        Projeto existente = Buscar(p);
        if (existente != null && existente.ListarTarefas().Count == 0)
        {
            itens.Remove(existente);
            return true;
        }
        return false;
    }

    public Projeto Buscar(Projeto p)
    {
        return itens.Find(x => x.Equals(p));
    }

    public List<Projeto> Listar() => itens;
}

class Program
{
    static void Main()
    {
        Projetos sistema = new Projetos();
        int opcao;
        int nextProjId = 1;
        int nextTaskId = 1;

        do
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Adicionar projeto");
            Console.WriteLine("2. Pesquisar projeto");
            Console.WriteLine("3. Remover projeto");
            Console.WriteLine("4. Adicionar tarefa");
            Console.WriteLine("5. Concluir tarefa");
            Console.WriteLine("6. Cancelar tarefa");
            Console.WriteLine("7. Reabrir tarefa");
            Console.WriteLine("8. Listar tarefas de projeto");
            Console.WriteLine("9. Filtrar tarefas (status/prioridade) em projeto");
            Console.WriteLine("10. Filtrar tarefas (status/prioridade) em todos os projetos");
            Console.WriteLine("11. Resumo geral");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Nome do projeto: ");
                    string nome = Console.ReadLine();
                    sistema.Adicionar(new Projeto(nextProjId++, nome));
                    Console.WriteLine("Projeto adicionado!");
                    break;

                case 2:
                    Console.Write("ID do projeto: ");
                    int idPesq = int.Parse(Console.ReadLine());
                    Projeto projPesq = sistema.Buscar(new Projeto(idPesq, ""));
                    if (projPesq != null)
                    {
                        Console.WriteLine(projPesq);
                        Console.WriteLine("\nTarefas Abertas:");
                        projPesq.TarefasPorStatus("Aberta").ForEach(t => Console.WriteLine("  " + t));
                        Console.WriteLine("\nTarefas Fechadas:");
                        projPesq.TarefasPorStatus("Fechada").ForEach(t => Console.WriteLine("  " + t));
                        Console.WriteLine("\nTarefas Canceladas:");
                        projPesq.TarefasPorStatus("Cancelada").ForEach(t => Console.WriteLine("  " + t));
                    }
                    else
                        Console.WriteLine("Projeto não encontrado.");
                    break;

                case 3:
                    Console.Write("ID do projeto: ");
                    int idRem = int.Parse(Console.ReadLine());
                    if (sistema.Remover(new Projeto(idRem, "")))
                        Console.WriteLine("Projeto removido!");
                    else
                        Console.WriteLine("Não é possível remover (pode ter tarefas).");
                    break;

                case 4:
                    Console.Write("ID do projeto: ");
                    int idProjT = int.Parse(Console.ReadLine());
                    Projeto projT = sistema.Buscar(new Projeto(idProjT, ""));
                    if (projT != null)
                    {
                        Console.Write("Título da tarefa: ");
                        string tit = Console.ReadLine();
                        Console.Write("Descrição: ");
                        string desc = Console.ReadLine();
                        Console.Write("Prioridade (1=Alta,2=Média,3=Baixa): ");
                        int pri = int.Parse(Console.ReadLine());
                        projT.AdicionarTarefa(new Tarefa(nextTaskId++, tit, desc, pri));
                        Console.WriteLine("Tarefa adicionada!");
                    }
                    else
                        Console.WriteLine("Projeto não encontrado.");
                    break;

                case 5:
                case 6:
                case 7:
                    Console.Write("ID do projeto: ");
                    int idProjAcao = int.Parse(Console.ReadLine());
                    Projeto projAcao = sistema.Buscar(new Projeto(idProjAcao, ""));
                    if (projAcao != null)
                    {
                        Console.Write("ID da tarefa: ");
                        int idT = int.Parse(Console.ReadLine());
                        Tarefa tarefa = projAcao.BuscarTarefa(new Tarefa(idT, "", "", 1));
                        if (tarefa != null)
                        {
                            if (opcao == 5) tarefa.Concluir();
                            else if (opcao == 6) tarefa.Cancelar();
                            else tarefa.Reabrir();
                            Console.WriteLine("Operação realizada!");
                        }
                        else
                            Console.WriteLine("Tarefa não encontrada.");
                    }
                    else
                        Console.WriteLine("Projeto não encontrado.");
                    break;

                case 8:
                    Console.Write("ID do projeto: ");
                    int idList = int.Parse(Console.ReadLine());
                    Projeto projList = sistema.Buscar(new Projeto(idList, ""));
                    if (projList != null)
                    {
                        Console.WriteLine($"Tarefas do projeto {projList.Nome}:");
                        projList.ListarTarefas().ForEach(t => Console.WriteLine("  " + t));
                    }
                    else
                        Console.WriteLine("Projeto não encontrado.");
                    break;

                case 9:
                    Console.Write("ID do projeto: ");
                    int idFilt = int.Parse(Console.ReadLine());
                    Projeto projFilt = sistema.Buscar(new Projeto(idFilt, ""));
                    if (projFilt != null)
                    {
                        Console.Write("Filtrar por (1=Status, 2=Prioridade): ");
                        int tipo = int.Parse(Console.ReadLine());
                        if (tipo == 1)
                        {
                            Console.Write("Status (Aberta/Fechada/Cancelada): ");
                            string s = Console.ReadLine();
                            projFilt.TarefasPorStatus(s).ForEach(t => Console.WriteLine("  " + t));
                        }
                        else
                        {
                            Console.Write("Prioridade (1/2/3): ");
                            int p = int.Parse(Console.ReadLine());
                            projFilt.TarefasPorPrioridade(p).ForEach(t => Console.WriteLine("  " + t));
                        }
                    }
                    else
                        Console.WriteLine("Projeto não encontrado.");
                    break;

                case 10:
                    Console.Write("Filtrar por (1=Status, 2=Prioridade): ");
                    int tipoG = int.Parse(Console.ReadLine());
                    if (tipoG == 1)
                    {
                        Console.Write("Status (Aberta/Fechada/Cancelada): ");
                        string s = Console.ReadLine();
                        foreach (var p in sistema.Listar())
                            p.TarefasPorStatus(s).ForEach(t => Console.WriteLine($"[{p.Nome}] {t}"));
                    }
                    else
                    {
                        Console.Write("Prioridade (1/2/3): ");
                        int p = int.Parse(Console.ReadLine());
                        foreach (var pr in sistema.Listar())
                            pr.TarefasPorPrioridade(p).ForEach(t => Console.WriteLine($"[{pr.Nome}] {t}"));
                    }
                    break;

                case 11:
                    int totalProj = sistema.Listar().Count;
                    int abertos = sistema.Listar().Sum(p => p.TotalAbertas());
                    int fechados = sistema.Listar().Sum(p => p.TotalFechadas());
                    int cancelados = sistema.Listar().Sum(p => p.TotalCanceladas());
                    int totalTarefas = abertos + fechados + cancelados;
                    double perc = totalTarefas == 0 ? 0 : (double)fechados / totalTarefas * 100;
                    Console.WriteLine($"\nResumo geral:");
                    Console.WriteLine($"Projetos: {totalProj}");
                    Console.WriteLine($"Tarefas abertas: {abertos}");
                    Console.WriteLine($"Tarefas fechadas: {fechados}");
                    Console.WriteLine($"Tarefas canceladas: {cancelados}");
                    Console.WriteLine($"% Concluídas: {perc:F2}%");
                    break;
            }
        } while (opcao != 0);
    }
}