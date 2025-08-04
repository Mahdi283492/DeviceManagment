using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using DeviceManagerAPI.Models;

namespace DeviceManagerAPI.Controllers
{
    [RoutePrefix("api/devices")]
    public class DevicesController : ApiController
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

       
        [HttpGet]
        [Route("")]
        public IEnumerable<Device> Get()
        {
            var devices = new List<Device>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "SELECT Id, Name FROM Device";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        devices.Add(new Device
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return devices;
        }

        
        [HttpPost]
        [Route("")]
        public IHttpActionResult Post(Device device)
        {
            if (device == null || string.IsNullOrWhiteSpace(device.Name))
                return BadRequest("Invalid device data");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "INSERT INTO Device (Name) VALUES (@Name)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", device.Name);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok();
        }

       
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, Device device)
        {
            if (device == null || string.IsNullOrWhiteSpace(device.Name))
                return BadRequest("Invalid device data");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "UPDATE Device SET Name = @Name WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", device.Name);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok();
        }

        
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var query = "DELETE FROM Device WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok();
        }
    }
}
