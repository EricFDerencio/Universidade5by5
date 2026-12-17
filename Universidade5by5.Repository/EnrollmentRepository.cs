
using Microsoft.Data.SqlClient;
using System.Data;

public class EnrollmentRepository
{
    public SqlConnection Connection { get; set; }

    public EnrollmentRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public bool InsertEnrollment(Enrollment enrollment)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_CadastrarMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pANO", enrollment.Year);
            command.Parameters.AddWithValue("@pSEMESTRE", enrollment.Semester);
            command.Parameters.AddWithValue("@pRA", enrollment.StudentRA);
            command.Parameters.AddWithValue("@pSTATUS",
                (object?)enrollment.Status ?? DBNull.Value);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error inserting enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public List<Enrollment> QueryEnrollments(int? id = null, int? studentRA = null)
    {
        List<Enrollment> enrollments = new();

        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ConsultarMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", (object?)id ?? DBNull.Value);
            command.Parameters.AddWithValue("@pRA", (object?)studentRA ?? DBNull.Value);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                enrollments.Add(new Enrollment(
                    reader.GetInt32("ID"),
                    reader.GetInt32("ANO"),
                    reader.GetInt32("SEMESTRE"),
                    reader.GetString("STATUS").Trim(),
                    reader.GetInt32("FK_Aluno"),
                    reader.GetString("NOME")
                ));
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error reading enrollments: {ex.Message}");
        }
        finally
        {
            Connection.Close();
        }

        return enrollments;
    }

    public bool UpdateEnrollment(int id, int? year = null, int? semester = null, string? status = null)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_AtualizarMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", id);
            command.Parameters.AddWithValue("@pANO", (object?)year ?? DBNull.Value);
            command.Parameters.AddWithValue("@pSEMESTRE", (object?)semester ?? DBNull.Value);
            command.Parameters.AddWithValue("@pSTATUS", (object?)status ?? DBNull.Value);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error updating enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public bool DeleteEnrollment(int id)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ExcluirMatricula", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pID", id);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error deleting enrollment: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
}
