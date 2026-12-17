using Microsoft.Data.SqlClient;
using System.Data;

public class SubjectRepository
{
    public SqlConnection Connection { get; set; }
    public SubjectRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public bool InsertSubject(Subject subject)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_CadastrarDisciplina", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pSIGLA", subject.Acronym);
            command.Parameters.AddWithValue("@pNOME", subject.Name);
            command.Parameters.AddWithValue("@pEMENTA", subject.Syllabus);
            command.Parameters.AddWithValue("@pCargaHoraria", subject.Workload);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error inserting subject: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool UpdateSubject(string acronym, string? name = null, string? syllabus = null, int? workload = null)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_AtualizarDisciplina", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pSIGLA", acronym);
            command.Parameters.AddWithValue("@pNOME", (object?)name ?? DBNull.Value);
            command.Parameters.AddWithValue("@pEMENTA", (object?)syllabus ?? DBNull.Value);
            command.Parameters.AddWithValue("@pCargaHoraria", (object?)workload ?? DBNull.Value);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error updating subject: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool DeleteSubject(string acronym)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ExcluirDisciplina", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pSIGLA", acronym);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error deleting subject: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public List<Subject> QuerySubjects(string? acronym = null)
    {
        List<Subject> subjects = new();

        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ConsultarDisciplina", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pSIGLA", (object?)acronym ?? DBNull.Value);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                subjects.Add(new Subject
                (
                    reader.GetString("SIGLA"),
                    reader.GetString("NOME"),
                    reader.GetString("EMENTA"),
                    reader.GetInt32("CARGA_HORARIA")
                ));
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error reading subjects: {ex.Message}");
        }
        finally
        {
            Connection.Close();
        }

        return subjects;
    }
}