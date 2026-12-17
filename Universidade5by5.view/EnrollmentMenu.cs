
using Universidade5by5.Repository;

public class EnrollmentMenu
{
    private static readonly EnrollmentRepository _enrollmentRepository = new();

    public static void Show()
    {
        int option;

        do
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       UNIVERSIDADE 5BY5");
            Console.WriteLine("================================");
            Console.WriteLine("1 - Cadastrar matrícula");
            Console.WriteLine("2 - Consultar matrículas");
            Console.WriteLine("3 - Atualizar matrícula");
            Console.WriteLine("4 - Excluir matrícula");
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
                    InsertEnrollment();
                    break;

                case 2:
                    QueryEnrollments();
                    break;

                case 3:
                    UpdateEnrollment();
                    break;

                case 4:
                    DeleteEnrollment();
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

    private static void InsertEnrollment()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR MATRÍCULA ===");

        Console.Write("Ano: ");
        int year = int.Parse(Console.ReadLine()!);

        Console.Write("Semestre: ");
        int semester = int.Parse(Console.ReadLine()!);

        Console.Write("RA do aluno: ");
        int studentRA = int.Parse(Console.ReadLine()!);

        Console.Write("Status (Enter para padrão A): ");
        string? status = Console.ReadLine();

        status = string.IsNullOrWhiteSpace(status) ? "A" : status;

        Enrollment enrollment = new Enrollment(
            year,
            semester,
            status,
            studentRA
        );

        bool result = _enrollmentRepository.InsertEnrollment(enrollment);

        Console.WriteLine(result
            ? "\nMatrícula cadastrada com sucesso!"
            : "\nErro ao cadastrar matrícula.");

        Console.ReadKey();
    }

    private static void QueryEnrollments()
    {
        Console.Clear();

        Console.WriteLine("=== CONSULTAR MATRÍCULAS ===");
        Console.WriteLine("1 - Consultar todas");
        Console.WriteLine("2 - Consultar por ID");
        Console.WriteLine("3 - Consultar por RA");
        Console.Write("Escolha: ");

        string option = Console.ReadLine()!;

        int? id = null;
        int? studentRA = null;

        if (option == "2")
        {
            Console.Write("Digite o ID da matrícula: ");
            id = int.Parse(Console.ReadLine()!);
        }
        else if (option == "3")
        {
            Console.Write("Digite o RA do aluno: ");
            studentRA = int.Parse(Console.ReadLine()!);
        }
        else if (option != "1")
        {
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            return;
        }

        List<Enrollment> enrollments =
            _enrollmentRepository.QueryEnrollments(id, studentRA);

        if (enrollments.Count == 0)
        {
            Console.WriteLine("\nNenhuma matrícula encontrada.");
        }

        foreach (var enrollment in enrollments)
        {
            Console.WriteLine("\n--------------------------------");
            Console.WriteLine(enrollment);
        }

        Console.WriteLine("\nPressione qualquer tecla...");
        Console.ReadKey();
    }

    private static void UpdateEnrollment()
    {
        Console.Clear();

        Console.WriteLine("=== ATUALIZAR MATRÍCULA ===");

        Console.Write("ID da matrícula: ");
        int id = int.Parse(Console.ReadLine()!);

        Console.Write("Novo ano (Enter para manter): ");
        string? yearText = Console.ReadLine();

        Console.Write("Novo semestre (Enter para manter): ");
        string? semesterText = Console.ReadLine();

        Console.Write("Novo status (Enter para manter): ");
        string? status = Console.ReadLine();

        int? year = string.IsNullOrWhiteSpace(yearText)
            ? null
            : int.Parse(yearText);

        int? semester = string.IsNullOrWhiteSpace(semesterText)
            ? null
            : int.Parse(semesterText);

        status = string.IsNullOrWhiteSpace(status) ? null : status;

        bool result = _enrollmentRepository.UpdateEnrollment(
            id,
            year,
            semester,
            status
        );

        Console.WriteLine(result
            ? "\nMatrícula atualizada com sucesso!"
            : "\nErro ao atualizar matrícula.");

        Console.ReadKey();
    }

    private static void DeleteEnrollment()
    {
        Console.Clear();

        Console.WriteLine("=== EXCLUIR MATRÍCULA ===");

        Console.Write("ID da matrícula: ");
        int id = int.Parse(Console.ReadLine()!);

        bool result = _enrollmentRepository.DeleteEnrollment(id);

        Console.WriteLine(result
            ? "\nMatrícula excluída com sucesso!"
            : "\nErro ao excluir matrícula.");

        Console.ReadKey();
    }
}
