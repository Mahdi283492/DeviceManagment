using DeviceManager.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;
using DeviceManager.Models; 

namespace YourProjectName.Controllers
{
    [RoutePrefix("api/clients")]
    public class ClientController : ApiController
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllClients()
        {
            List<Client> clients = new List<Client>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Client";
                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clients.Add(new Client
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Type = (int)reader["Type"],
                        BirthDate = reader["BirthDate"] == DBNull.Value ? null : (DateTime?)reader["BirthDate"]
                    });
                }
            }

            return Ok(clients);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult AddClient(Client client)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Client (Name, Type, BirthDate) VALUES (@Name, @Type, @BirthDate)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", client.Name);
                cmd.Parameters.AddWithValue("@Type", client.Type);
                cmd.Parameters.AddWithValue("@BirthDate", (object)client.BirthDate ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }

        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateClient(int id, Client client)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Client SET Name = @Name, Type = @Type, BirthDate = @BirthDate WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", client.Name);
                cmd.Parameters.AddWithValue("@Type", client.Type);
                cmd.Parameters.AddWithValue("@BirthDate", (object)client.BirthDate ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }

        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteClient(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Client WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }
    }
}
