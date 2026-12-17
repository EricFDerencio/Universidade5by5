public class Student
{
    public int RA { get; set; }
    public string Name { get; set; }
    public string CPF { get; set; }
    public List<Phone> Phones { get; set; }

    public Student(int ra, string name, string cpf)
    {
        RA = ra;
        Name = name;
        CPF = cpf;
        Phones = new List<Phone>();
    }

    public override string ToString()
    {
        string message =
            $"""
            RA: {RA}
            Nome: {Name}
            CPF: {CPF}
            """;
            foreach (var phone in Phones)
        {
           message = message + $"Número: {phone.Number} | Tipo: {phone.Type}";
        }
        return message;
    }
}