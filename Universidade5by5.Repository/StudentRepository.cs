using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Repository;

public class StudentRepository
{
    public SqlConnection Connection { get; set; }
    PhoneRepository phonerepository = new PhoneRepository();

    public StudentRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }
    public bool InsertStudent(Student student)
    {
        using SqlConnection connection = ConnectionDB.CreateConnection();

        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            SqlCommand commandStudent = new SqlCommand(
                "SP_CadastrarAluno",
                connection,
                transaction
            )
            {
                CommandType = CommandType.StoredProcedure,
            };

            commandStudent.Parameters.AddWithValue("@pRA", student.RA);
            commandStudent.Parameters.AddWithValue("@pNOME", student.Name);
            commandStudent.Parameters.AddWithValue("@pCPF", student.CPF);

            commandStudent.ExecuteNonQuery();

            foreach (var phone in student.Phones)
            {
                phonerepository.AddPhone(
                    student.RA,
                    phone,
                    connection,
                    transaction
                );
            }

            transaction.Commit();

            return true;
        }
        catch (SqlException ex)
        {
            transaction.Rollback();

            Console.WriteLine($"Error inserting student: {ex.Message}");

            return false;
        }
    }
    public bool updateStudent(int ra, string? name = null, string? cpf = null)
    {
        try
        {
           
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_AtualizarAluno", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pRA", ra);
            command.Parameters.AddWithValue("@pNOME", name);
            command.Parameters.AddWithValue("@pCPF", cpf);
            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error updating student: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
    public bool DeleteStudent(int ra)
    {
        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ExcluirAluno", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };
            command.Parameters.AddWithValue("@pRA", ra);

            command.ExecuteNonQuery();

            return true;
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error updating student: {ex.Message}");
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }

    public List<Student> QuerryStudents(int? ra)
    {
        List<Student> students = new();

        try
        {
            Connection.Open();

            SqlCommand command = new SqlCommand("SP_ConsultarAluno", Connection)
            {
                CommandType = CommandType.StoredProcedure,
            };
            command.Parameters.AddWithValue("@pRA",(object?)ra ?? DBNull.Value);

            SqlDataReader reader = command.ExecuteReader();
            Student? current = null;

            while (reader.Read())
            {
                int studentRA = reader.GetInt32("RA");

                if (current == null || current.RA != studentRA)
                {
                    current = new Student
                    (
                        studentRA,
                        reader.GetString("NOME"),
                        reader.GetString("CPF")
                    );
                    students.Add(current);
                }

                if (!reader.IsDBNull("NUMERO"))
                {
                    current.Phones.Add(new Phone
                    (
                        reader.GetString("NUMERO"),
                        reader.GetString("TIPO")
                    ));
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error reading students: {ex.Message}");
        }
        finally
        {
            Connection.Close();
        }

        return students;
    }

}