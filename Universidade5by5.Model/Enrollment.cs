
public class Enrollment
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Semester { get; set; }
    public string Status { get; set; }
    public int StudentRA { get; set; }
    public string StudentName { get; set; }

    public Enrollment(int id, int year, int semester,
        string status, int studentRA, string studentName)
    {
        Id = id;
        Year = year;
        Semester = semester;
        Status = status;
        StudentRA = studentRA;
        StudentName = studentName;
    }

    public Enrollment(int year, int semester,
        string status, int studentRA)
    {
        Year = year;
        Semester = semester;
        Status = status;
        StudentRA = studentRA;
        StudentName = "";
    }

    public override string ToString()
    {
        return
            $"""
            ID: {Id}
            Ano: {Year}
            Semestre: {Semester}
            Status: {Status}
            RA: {StudentRA}
            Aluno: {StudentName}
            """;
    }
}
