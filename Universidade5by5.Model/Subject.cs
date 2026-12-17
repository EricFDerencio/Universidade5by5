public class Subject
{
    public string Acronym { get; set; }
    public string Name { get; set; }
    public string Syllabus { get; set; }
    public int Workload { get; set; }

    public Subject(string acronym, string name, string syllabus, int workload)
    {
        Acronym = acronym;
        Name = name;
        Syllabus = syllabus;
        Workload = workload;
    }

    public override string ToString()
    {
        return
            $"""
            Sigla: {Acronym}
            Nome: {Name}
            Ementa: {Syllabus}
            Carga horária: {Workload}h
            """;
    }
}