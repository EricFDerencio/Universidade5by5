public class SubjectEnrollment
{
    public int Id { get; set; }
    public int Absences { get; set; }
    public decimal? Grade1 { get; set; }
    public decimal? Grade2 { get; set; }
    public decimal? SubstituteGrade { get; set; }
    public decimal? FinalAverage { get; set; }
    public string? Situation { get; set; }

    public Subject Subject { get; set; }
    public Enrollment Enrollment { get; set; }

    public SubjectEnrollment(Subject subject, Enrollment enrollment)
    {
        Subject = subject;
        Enrollment = enrollment;
        Absences = 0;
    }

    public override string ToString()
    {
        return
            $"""
            ID: {Id}
            Disciplina: {Subject.Name}
            Matrícula: {Enrollment.Id}
            Faltas: {Absences}
            Nota 1: {Grade1}
            Nota 2: {Grade2}
            Substitutiva: {SubstituteGrade}
            Média final: {FinalAverage}
            Situação: {Situation}
            """;
    }
}