
using Microsoft.Data.SqlClient;
using System.Data;

public class SubjectEnrollmentRepository
{
    public SqlConnection Connection { get; set; }

    public SubjectEnrollmentRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public bool InsertSubjectEnrollment(SubjectEnrollment SubjectEnrollment)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand(
                "SP_CadastrarDisciplinaMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pFALTAS", SubjectEnrollment.Absences);
            command.Parameters.AddWithValue("@pNOTA1",
                (object?)SubjectEnrollment.Grade1 ?? DBNull.Value);
            command.Parameters.AddWithValue("@pNOTA2",
                (object?)SubjectEnrollment.Grade2 ?? DBNull.Value);
            command.Parameters.AddWithValue("@pSUB",
                (object?)SubjectEnrollment.SubstituteGrade ?? DBNull.Value);
            command.Parameters.AddWithValue("@pFK_Disciplina",
                SubjectEnrollment.Subject.Acronym);
            command.Parameters.AddWithValue("@pFK_Matricula",
                SubjectEnrollment.Enrollment.Id);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error inserting Subject enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
    public List<SubjectEnrollment> QuerySubjectEnrollments(int? id = null, int? enrollmentId = null, string? subjectAcronym = null)
    {
        List<SubjectEnrollment> SubjectEnrollments = new();

        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand(
                "SP_ConsultarDisciplinaMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", (object?)id ?? DBNull.Value);
            command.Parameters.AddWithValue("@pFK_Matricula",
                (object?)enrollmentId ?? DBNull.Value);
            command.Parameters.AddWithValue("@pFK_Disciplina",
                (object?)subjectAcronym ?? DBNull.Value);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Subject subject = new Subject(
                    reader.GetString("FK_Disciplina").Trim(),
                    reader.GetString("NOME_DISCIPLINA"),
                    "",
                    0
                );

                Enrollment enrollment = new Enrollment(
                    reader.GetInt32("FK_Matricula"),
                    0,
                    0,
                    "",
                    0,
                    ""
                );

                SubjectEnrollments.Add(new SubjectEnrollment(subject, enrollment)
                {
                    Id = reader.GetInt32("ID"),
                    Absences = reader.GetInt32("FALTAS"),
                    Grade1 = reader.IsDBNull(reader.GetOrdinal("NOTA1"))
                        ? null : reader.GetDecimal("NOTA1"),
                    Grade2 = reader.IsDBNull(reader.GetOrdinal("NOTA2"))
                        ? null : reader.GetDecimal("NOTA2"),
                    SubstituteGrade = reader.IsDBNull(reader.GetOrdinal("SUB"))
                        ? null : reader.GetDecimal("SUB"),
                    FinalAverage = reader.IsDBNull(reader.GetOrdinal("MEDIA_FINAL"))
                        ? null : reader.GetDecimal("MEDIA_FINAL"),
                    Situation = reader.IsDBNull(reader.GetOrdinal("SITUACAO"))
                        ? null : reader.GetString("SITUACAO")
                });
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error reading Subject enrollments: {ex.Message}");
        }
        finally
        {
            Connection.Close();
        }

        return SubjectEnrollments;
    }
    public bool UpdateSubjectEnrollment( int id, int? absences = null, decimal? grade1 = null, decimal? grade2 = null, decimal? substituteGrade = null)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand(
                "SP_AtualizarDisciplinaMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", id);
            command.Parameters.AddWithValue("@pFALTAS",
                (object?)absences ?? DBNull.Value);
            command.Parameters.AddWithValue("@pNOTA1",
                (object?)grade1 ?? DBNull.Value);
            command.Parameters.AddWithValue("@pNOTA2",
                (object?)grade2 ?? DBNull.Value);
            command.Parameters.AddWithValue("@pSUB",
                (object?)substituteGrade ?? DBNull.Value);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error updating Subject enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
    public bool DeleteSubjectEnrollment(int id)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand(
                "SP_ExcluirDisciplinaMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", id);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error deleting Subject enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
}
