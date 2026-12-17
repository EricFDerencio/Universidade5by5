using Microsoft.Data.SqlClient;
using System.Data;

namespace Universidade5by5.Repository
{
    public class PhoneRepository
    {
        public SqlConnection Connection { get; set; }
        public PhoneRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool AddPhone(int RA, Phone phone)
        {
            try
            {
                Connection.Open();

                SqlTransaction transaction = Connection.BeginTransaction();

                SqlCommand command = new SqlCommand("SP_AdicionarTelefone", Connection)
                {
                    CommandType = CommandType.StoredProcedure,
                };

                command.Parameters.AddWithValue("@pRA", RA);
                command.Parameters.AddWithValue("@pTelefone", phone.Number);
                command.Parameters.AddWithValue("@pTipoTelefone", phone.Type);
                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error inserting student: {ex.Message}");
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }
        public bool AddPhone(int RA, Phone phone, SqlConnection connection, SqlTransaction transaction)
        {
            SqlCommand command = new SqlCommand("SP_AdicionarTelefone", connection, transaction)
            {
                CommandType = CommandType.StoredProcedure,
            };

            command.Parameters.AddWithValue("@pRA", RA);
            command.Parameters.AddWithValue("@pTelefone", phone.Number);
            command.Parameters.AddWithValue("@pTipoTelefone", phone.Type);

            command.ExecuteNonQuery();

            return true;
        }
        public bool updatePhone(int ra, string currentNumber, string? newNumber = null, string? type = null)
        {
            try
            {
                using SqlConnection connection = ConnectionDB.CreateConnection();
                connection.Open();

                SqlCommand command = new SqlCommand("SP_AtualizarTelefone", Connection)
                {
                    CommandType = CommandType.StoredProcedure,
                };

                command.Parameters.AddWithValue("@pRA", ra);
                command.Parameters.AddWithValue("@pTelefoneAtual", currentNumber);
                command.Parameters.AddWithValue("@pTelefoneNovo", newNumber);
                command.Parameters.AddWithValue("@pTipoTelefone", type);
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
        public bool RemovePhone(int ra, string number)
        {
            try
            {
              
                Connection.Open();

                SqlCommand command = new SqlCommand("SP_RemoverTelefone", Connection)
                {
                    CommandType = CommandType.StoredProcedure,
                };

                command.Parameters.AddWithValue("@pRA", ra);
                command.Parameters.AddWithValue("@pTelefone", number);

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
    }
}