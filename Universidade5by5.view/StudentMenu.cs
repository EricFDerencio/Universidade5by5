
using Universidade5by5.Repository;


public class StudentMenu
{
    private static readonly StudentRepository _studentRepository = new();
    private static readonly PhoneRepository _phoneRepository = new();

    public static void Show()
    {
        int option;

        do
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       UNIVERSIDADE 5BY5");
            Console.WriteLine("================================");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Consultar alunos");
            Console.WriteLine("3 - Atualizar aluno");
            Console.WriteLine("4 - Excluir aluno");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("5 - Adicionar telefone");
            Console.WriteLine("6 - Atualizar telefone");
            Console.WriteLine("7 - Remover telefone");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("================================");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Opção inválida!");
                Console.ReadKey();
                continue;
            }

            switch (option)
            {
                case 1:
                    InsertStudent();
                    break;

                case 2:
                    QueryStudents();
                    break;

                case 3:
                    UpdateStudent();
                    break;

                case 4:
                    DeleteStudent();
                    break;

                case 5:
                    AddPhone();
                    break;

                case 6:
                    UpdatePhone();
                    break;

                case 7:
                    RemovePhone();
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

    // =====================================
    // CADASTRAR ALUNO
    // =====================================

    private static void InsertStudent()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR ALUNO ===");

        Console.Write("RA: ");
        int ra = int.Parse(Console.ReadLine()!);

        Console.Write("Nome: ");
        string name = Console.ReadLine()!;

        Console.Write("CPF: ");
        string cpf = Console.ReadLine()!;

        Student student = new Student(ra, name, cpf);

        List<Phone> phones = new();

        Console.Write("Deseja cadastrar telefones? (S/N): ");
        string answer = Console.ReadLine()!.ToUpper();

        while (answer == "S")
        {
            Console.Write("Número: ");
            string number = Console.ReadLine()!;

            Console.Write("Tipo: ");
            string type = Console.ReadLine()!;

            phones.Add(new Phone(number, type));

            Console.Write("Adicionar outro telefone? (S/N): ");
            answer = Console.ReadLine()!.ToUpper();
        }

        student.Phones = phones;

        bool result = _studentRepository.InsertStudent(student);

        Console.WriteLine(result
            ? "\nAluno cadastrado com sucesso!"
            : "\nErro ao cadastrar aluno.");

        Console.ReadKey();
    }

    // =====================================
    // CONSULTAR ALUNOS
    // =====================================

    private static void QueryStudents()
    {
        Console.Clear();

        Console.WriteLine("=== CONSULTAR ALUNOS ===");
        Console.WriteLine("1 - Consultar todos");
        Console.WriteLine("2 - Consultar por RA");
        Console.Write("Escolha: ");

        string option = Console.ReadLine()!;

        int? ra = null;

        if (option == "2")
        {
            Console.Write("Digite o RA: ");
            ra = int.Parse(Console.ReadLine()!);
        }
        else if (option != "1")
        {
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            return;
        }

        List<Student> students = _studentRepository.QuerryStudents(ra);

        if (students.Count == 0)
        {
            Console.WriteLine("\nNenhum aluno encontrado.");
        }

        foreach (var student in students)
        {
            Console.WriteLine("\n--------------------------------");
            Console.WriteLine(student);
        }

        Console.WriteLine("\nPressione qualquer tecla...");
        Console.ReadKey();
    }

    // =====================================
    // ATUALIZAR ALUNO
    // =====================================

    private static void UpdateStudent()
    {
        Console.Clear();

        Console.WriteLine("=== ATUALIZAR ALUNO ===");

        Console.Write("RA do aluno: ");
        int ra = int.Parse(Console.ReadLine()!);

        Console.Write("Novo nome (Enter para manter): ");
        string? name = Console.ReadLine();

        Console.Write("Novo CPF (Enter para manter): ");
        string? cpf = Console.ReadLine();

        name = string.IsNullOrWhiteSpace(name) ? null : name;
        cpf = string.IsNullOrWhiteSpace(cpf) ? null : cpf;

        bool result = _studentRepository.updateStudent(ra, name, cpf);

        Console.WriteLine(result
            ? "\nAluno atualizado com sucesso!"
            : "\nErro ao atualizar aluno.");

        Console.ReadKey();
    }

    // =====================================
    // EXCLUIR ALUNO
    // =====================================

    private static void DeleteStudent()
    {
        Console.Clear();

        Console.WriteLine("=== EXCLUIR ALUNO ===");

        Console.Write("RA do aluno: ");
        int ra = int.Parse(Console.ReadLine()!);

        bool result = _studentRepository.DeleteStudent(ra);

        Console.WriteLine(result
            ? "\nAluno excluído com sucesso!"
            : "\nErro ao excluir aluno.");

        Console.ReadKey();
    }

    // =====================================
    // ADICIONAR TELEFONE
    // =====================================

    private static void AddPhone()
    {
        Console.Clear();

        Console.WriteLine("=== ADICIONAR TELEFONE ===");

        Console.Write("RA do aluno: ");
        int ra = int.Parse(Console.ReadLine()!);

        Console.Write("Número: ");
        string number = Console.ReadLine()!;

        Console.Write("Tipo: ");
        string type = Console.ReadLine()!;

        Phone phone = new Phone(number, type);

        bool result = _phoneRepository.AddPhone(ra, phone);

        Console.WriteLine(result
            ? "\nTelefone adicionado com sucesso!"
            : "\nErro ao adicionar telefone.");

        Console.ReadKey();
    }

    // =====================================
    // ATUALIZAR TELEFONE
    // =====================================

    private static void UpdatePhone()
    {
        Console.Clear();

        Console.WriteLine("=== ATUALIZAR TELEFONE ===");

        Console.Write("RA do aluno: ");
        int ra = int.Parse(Console.ReadLine()!);

        Console.Write("Número atual: ");
        string currentNumber = Console.ReadLine()!;

        Console.Write("Novo número (Enter para manter): ");
        string? newNumber = Console.ReadLine();

        Console.Write("Novo tipo (Enter para manter): ");
        string? type = Console.ReadLine();

        newNumber = string.IsNullOrWhiteSpace(newNumber) ? null : newNumber;
        type = string.IsNullOrWhiteSpace(type) ? null : type;

        bool result = _phoneRepository.updatePhone(
            ra,
            currentNumber,
            newNumber,
            type
        );

        Console.WriteLine(result
            ? "\nTelefone atualizado com sucesso!"
            : "\nErro ao atualizar telefone.");

        Console.ReadKey();
    }

    // =====================================
    // REMOVER TELEFONE
    // =====================================

    private static void RemovePhone()
    {
        Console.Clear();

        Console.WriteLine("=== REMOVER TELEFONE ===");

        Console.Write("RA do aluno: ");
        int ra = int.Parse(Console.ReadLine()!);

        Console.Write("Número do telefone: ");
        string number = Console.ReadLine()!;

        bool result = _phoneRepository.RemovePhone(ra, number);

        Console.WriteLine(result
            ? "\nTelefone removido com sucesso!"
            : "\nErro ao remover telefone.");

        Console.ReadKey();
    }
}