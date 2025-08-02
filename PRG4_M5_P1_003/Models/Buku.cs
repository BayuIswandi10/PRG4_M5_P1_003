using PRG4_M5_P1_003.Models;
using System;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace PRG4_M5_P1_003.Models
{
    public class Buku
    {
        private readonly string _connectionString;

        private readonly SqlConnection connection;

        public Buku(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            connection = new SqlConnection(_connectionString);

        }

        public List<BukuModel> getAllData()
        {
            List<BukuModel> bukuList = new List<BukuModel>();
            try
            {
                string query = "select * from Buku";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    BukuModel buku = new BukuModel
                    {
                        id = Convert.ToInt32(reader["id"].ToString()),
                        judul = reader["judul"].ToString(),
                        penulis = reader["penulis"].ToString(),
                        penerbit = reader["penerbit"].ToString(),
                        issn = reader["issn"].ToString(),
                        tahun = Convert.ToInt32(reader["tahun"].ToString()),
                        status = Convert.ToInt32(reader["status"].ToString())
                    };
                    bukuList.Add(buku);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return bukuList;
        }

        public BukuModel getData(int id)
        {
            BukuModel bukuModel = new BukuModel();
            try
            {
                string query = "select * from Buku where id=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                bukuModel.id = Convert.ToInt32(reader["id"].ToString());
                bukuModel.judul = reader["judul"].ToString();
                bukuModel.penulis = reader["penulis"].ToString();
                bukuModel.penerbit = reader["penerbit"].ToString();
                bukuModel.issn = reader["issn"].ToString();
                bukuModel.tahun = Convert.ToInt32(reader["tahun"].ToString());
                bukuModel.status = Convert.ToInt32(reader["status"].ToString());
                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return bukuModel;
        }

        public void insertData(BukuModel bukuModel)
        {
            try
            {
                string query = "insert into Buku values(@p1,@p2,@p3,@p4,@p5,@p6)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", bukuModel.judul);
                command.Parameters.AddWithValue("@p2", bukuModel.penulis);
                command.Parameters.AddWithValue("@p3", bukuModel.penerbit);
                command.Parameters.AddWithValue("@p4", bukuModel.issn);
                command.Parameters.AddWithValue("@p5", bukuModel.tahun);
                command.Parameters.AddWithValue("@p6", bukuModel.status);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void updateData(BukuModel bukuModel)
        {
            try
            {
                string query = "update Buku" +
                    "set judul = @p2" +
                    ",penulis = @p3" +
                    ",penerbit = @p4" +
                    ",issn = @p5" +
                    ",tahun = @p6" +
                    ",status = @p7" +
                    "where id = @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", bukuModel.id);
                command.Parameters.AddWithValue("@p2", bukuModel.judul);
                command.Parameters.AddWithValue("@p3", bukuModel.penulis);
                command.Parameters.AddWithValue("@p4", bukuModel.penerbit);
                command.Parameters.AddWithValue("@p5", bukuModel.issn);
                command.Parameters.AddWithValue("@p6", bukuModel.tahun);
                command.Parameters.AddWithValue("@p7", bukuModel.status);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void deleteData(int id)
        {
            try
            {
                string query = "delete from Buku where id= @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }



    }
}
