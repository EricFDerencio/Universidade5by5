using Universidade5by5.Repository;


public class SubjectMenu
{
    private static readonly SubjectRepository _subjectRepository = new();

    public static void Show()
    {
        int option;

        do
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       UNIVERSIDADE 5BY5");
            Console.WriteLine("================================");
            Console.WriteLine("1 - Cadastrar disciplina");
            Console.WriteLine("2 - Consultar disciplinas");
            Console.WriteLine("3 - Atualizar disciplina");
            Console.WriteLine("4 - Excluir disciplina");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("================================");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Opção inválida!");
                Console.ReadKey();
                option = -1;
                continue;
            }

            switch (option)
            {
                case 1:
                    InsertSubject();
                    break;

                case 2:
                    QuerySubjects();
                    break;

                case 3:
                    UpdateSubject();
                    break;

                case 4:
                    DeleteSubject();
                    break;

                case 0:
                    Console.WriteLine("Encerrando programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    break;
            }

        } while (option != 0);
    }

    private static void InsertSubject()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR DISCIPLINA ===");

        Console.Write("Sigla: ");
        string acronym = Console.ReadLine()!;

        Console.Write("Nome: ");
        string name = Console.ReadLine()!;

        Console.Write("Ementa: ");
        string syllabus = Console.ReadLine()!;

        Console.Write("Carga horária: ");
        int workload = int.Parse(Console.ReadLine()!);

        Subject subject = new Subject(acronym, name, syllabus, workload);

        bool result = _subjectRepository.InsertSubject(subject);

        Console.WriteLine(result
            ? "\nDisciplina cadastrada com sucesso!"
            : "\nErro ao cadastrar disciplina.");

        Console.ReadKey();
    }

    private static void QuerySubjects()
    {
        Console.Clear();

        Console.WriteLine("=== CONSULTAR DISCIPLINAS ===");
        Console.WriteLine("1 - Consultar todas");
        Console.WriteLine("2 - Consultar por sigla");
        Console.Write("Escolha: ");

        string option = Console.ReadLine()!;

        string? acronym = null;

        if (option == "2")
        {
            Console.Write("Digite a sigla: ");
            acronym = Console.ReadLine()!;
        }
        else if (option != "1")
        {
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            return;
        }

        List<Subject> subjects = _subjectRepository.QuerySubjects(acronym);

        if (subjects.Count == 0)
        {
            Console.WriteLine("\nNenhuma disciplina encontrada.");
        }

        foreach (var subject in subjects)
        {
            Console.WriteLine("\n--------------------------------");
            Console.WriteLine(subject);
        }

        Console.WriteLine("\nPressione qualquer tecla...");
        Console.ReadKey();
    }

    private static void UpdateSubject()
    {
        Console.Clear();

        Console.WriteLine("=== ATUALIZAR DISCIPLINA ===");

        Console.Write("Sigla da disciplina: ");
        string acronym = Console.ReadLine()!;

        Console.Write("Novo nome (Enter para manter): ");
        string? name = Console.ReadLine();

        Console.Write("Nova ementa (Enter para manter): ");
        string? syllabus = Console.ReadLine();

        Console.Write("Nova carga horária (Enter para manter): ");
        string? workloadText = Console.ReadLine();

        name = string.IsNullOrWhiteSpace(name) ? null : name;
        syllabus = string.IsNullOrWhiteSpace(syllabus) ? null : syllabus;
        int? workload = string.IsNullOrWhiteSpace(workloadText) ? null : int.Parse(workloadText);

        bool result = _subjectRepository.UpdateSubject(acronym, name, syllabus, workload);

        Console.WriteLine(result
            ? "\nDisciplina atualizada com sucesso!"
            : "\nErro ao atualizar disciplina.");

        Console.ReadKey();
    }

    private static void DeleteSubject()
    {
        Console.Clear();

        Console.WriteLine("=== EXCLUIR DISCIPLINA ===");

        Console.Write("Sigla da disciplina: ");
        string acronym = Console.ReadLine()!;

        bool result = _subjectRepository.DeleteSubject(acronym);

        Console.WriteLine(result
            ? "\nDisciplina excluída com sucesso!"
            : "\nErro ao excluir disciplina.");

        Console.ReadKey();
    }
}