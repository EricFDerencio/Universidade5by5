
using Universidade5by5.Repository;

public class SubjectEnrollmentMenu
{
    private static readonly SubjectEnrollmentRepository _repository = new();
    private static readonly SubjectRepository _subjectRepository = new();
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
            Console.WriteLine("1 - Vincular disciplina à matrícula");
            Console.WriteLine("2 - Consultar disciplinas da matrícula");
            Console.WriteLine("3 - Atualizar notas e faltas");
            Console.WriteLine("4 - Excluir disciplina da matrícula");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("0 - Voltar");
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
                    InsertSubjectEnrollment();
                    break;
                case 2:
                    QuerySubjectEnrollments();
                    break;
                case 3:
                    UpdateSubjectEnrollment();
                    break;
                case 4:
                    DeleteSubjectEnrollment();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    break;
            }

        } while (option != 0);
    }

    private static void InsertSubjectEnrollment()
    {
        Console.Clear();
        Console.WriteLine("=== VINCULAR DISCIPLINA À MATRÍCULA ===");

        Console.Write("Sigla da disciplina: ");
        string acronym = Console.ReadLine()!;

        Console.Write("ID da matrícula: ");
        if (!int.TryParse(Console.ReadLine(), out int enrollmentId))
        {
            Console.WriteLine("ID inválido!");
            Console.ReadKey();
            return;
        }

        Subject? subject = _subjectRepository.QuerySubjects(acronym).FirstOrDefault();

        Enrollment? enrollment = _enrollmentRepository
            .QueryEnrollments(enrollmentId).FirstOrDefault();

        if (subject == null || enrollment == null)
        {
            Console.WriteLine("Disciplina ou matrícula não encontrada!");
            Console.ReadKey();
            return;
        }

        SubjectEnrollment SubjectEnrollment =
            new SubjectEnrollment(subject, enrollment);

        Console.Write("Faltas: ");
        if (int.TryParse(Console.ReadLine(), out int absences))
        {
            SubjectEnrollment.Absences = absences;
        }

        Console.Write("Nota 1: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal grade1))
        {
            SubjectEnrollment.Grade1 = grade1;
        }

        Console.Write("Nota 2: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal grade2))
        {
            SubjectEnrollment.Grade2 = grade2;
        }

        Console.Write("Nota substitutiva: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal substituteGrade))
        {
            SubjectEnrollment.SubstituteGrade = substituteGrade;
        }

        if (_repository.InsertSubjectEnrollment(SubjectEnrollment))
            Console.WriteLine("Disciplina vinculada com sucesso!");
        else
            Console.WriteLine("Erro ao vincular disciplina!");

        Console.ReadKey();
    }

    private static void QuerySubjectEnrollments()
    {
        Console.Clear();
        Console.WriteLine("=== CONSULTAR DISCIPLINAS DA MATRÍCULA ===");
        Console.WriteLine("1 - Consultar todas");
        Console.WriteLine("2 - Consultar por ID do vínculo");
        Console.WriteLine("3 - Consultar por matrícula");
        Console.WriteLine("4 - Consultar por disciplina");
        Console.Write("Escolha uma opção: ");

        if (!int.TryParse(Console.ReadLine(), out int option))
        {
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            return;
        }

        List<SubjectEnrollment> SubjectEnrollments = new();

        switch (option)
        {
            case 1:
                SubjectEnrollments = _repository.QuerySubjectEnrollments();
                break;

            case 2:
                Console.Write("ID do vínculo: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                    SubjectEnrollments = _repository.QuerySubjectEnrollments(id: id);
                break;

            case 3:
                Console.Write("ID da matrícula: ");
                if (int.TryParse(Console.ReadLine(), out int enrollmentId))
                    SubjectEnrollments = _repository.QuerySubjectEnrollments(
                        enrollmentId: enrollmentId);
                break;

            case 4:
                Console.Write("Sigla da disciplina: ");
                string acronym = Console.ReadLine()!;
                SubjectEnrollments = _repository.QuerySubjectEnrollments(
                    subjectAcronym: acronym);
                break;

            default:
                Console.WriteLine("Opção inválida!");
                Console.ReadKey();
                return;
        }

        Console.WriteLine("\n=== RESULTADOS ===");

        if (SubjectEnrollments.Count == 0)
        {
            Console.WriteLine("Nenhum registro encontrado.");
        }
        else
        {
            foreach (SubjectEnrollment SubjectEnrollment in SubjectEnrollments)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine(SubjectEnrollment);
            }
        }

        Console.ReadKey();
    }

    private static void UpdateSubjectEnrollment()
    {
        Console.Clear();
        Console.WriteLine("=== ATUALIZAR NOTAS E FALTAS ===");

        Console.Write("ID do vínculo: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido!");
            Console.ReadKey();
            return;
        }

        Console.Write("Faltas (Enter para manter): ");
        string absencesInput = Console.ReadLine()!;
        int? absences = int.TryParse(absencesInput, out int absencesValue)
            ? absencesValue : null;

        Console.Write("Nota 1 (Enter para manter): ");
        string grade1Input = Console.ReadLine()!;
        decimal? grade1 = decimal.TryParse(grade1Input, out decimal grade1Value)
            ? grade1Value : null;

        Console.Write("Nota 2 (Enter para manter): ");
        string grade2Input = Console.ReadLine()!;
        decimal? grade2 = decimal.TryParse(grade2Input, out decimal grade2Value)
            ? grade2Value : null;

        Console.Write("Nota substitutiva (Enter para manter): ");
        string substituteInput = Console.ReadLine()!;
        decimal? substituteGrade = decimal.TryParse(
            substituteInput, out decimal substituteValue)
            ? substituteValue : null;

        if (_repository.UpdateSubjectEnrollment(
            id, absences, grade1, grade2, substituteGrade))
            Console.WriteLine("Registro atualizado com sucesso!");
        else
            Console.WriteLine("Erro ao atualizar registro!");

        Console.ReadKey();
    }

    private static void DeleteSubjectEnrollment()
    {
        Console.Clear();
        Console.WriteLine("=== EXCLUIR DISCIPLINA DA MATRÍCULA ===");

        Console.Write("ID do vínculo: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido!");
            Console.ReadKey();
            return;
        }

        if (_repository.DeleteSubjectEnrollment(id))
            Console.WriteLine("Registro excluído com sucesso!");
        else
            Console.WriteLine("Erro ao excluir registro!");

        Console.ReadKey();
    }
}
