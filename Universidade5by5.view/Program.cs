int option;

do
{
    Console.Clear();
    Console.WriteLine("================================");
    Console.WriteLine("       UNIVERSIDADE 5BY5");
    Console.WriteLine("================================");
    Console.WriteLine("1 - Alunos");
    Console.WriteLine("2 - Disciplinas");
    Console.WriteLine("3 - Matrículas");
    Console.WriteLine("4 - Disciplinas da matrícula");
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
            StudentMenu.Show();
            break;

        case 2:
            SubjectMenu.Show();
            break;

        case 3:
            EnrollmentMenu.Show();
            break;

        case 4:
            SubjectEnrollmentMenu.Show();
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