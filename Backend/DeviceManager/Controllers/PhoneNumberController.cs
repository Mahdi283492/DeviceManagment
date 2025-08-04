using DeviceManager.Models;
using DeviceManagerAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;

namespace DeviceManagerAPI.Controllers
{
    [RoutePrefix("api/phonenumbers")]
    public class PhoneNumberController : ApiController
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

        [HttpGet]
        [Route("client/{clientId}")]
        public IHttpActionResult GetPhoneNumbersByClient(int clientId)
        {
            var phoneNumbers = new List<PhoneNumberDto>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.Id, p.ClientId, p.Number, p.DeviceId, d.Name AS DeviceName
                    FROM PhoneNumbers p
                    LEFT JOIN Device d ON p.DeviceId = d.Id
                    WHERE p.ClientId = @ClientId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phoneNumbers.Add(new PhoneNumberDto
                    {
                        Id = (int)reader["Id"],
                        ClientId = (int)reader["ClientId"],
                        Number = reader["Number"].ToString(),
                        DeviceId = reader["DeviceId"] == DBNull.Value ? (int?)null : (int)reader["DeviceId"],
                        DeviceName = reader["DeviceName"]?.ToString()
                    });
                }
            }

            return Ok(phoneNumbers);
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllPhoneNumbers()
        {
            var phoneNumbers = new List<PhoneNumberDto>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.Id, p.ClientId, p.Number, p.DeviceId, d.Name AS DeviceName
                    FROM PhoneNumbers p
                    LEFT JOIN Device d ON p.DeviceId = d.Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    phoneNumbers.Add(new PhoneNumberDto
                    {
                        Id = (int)reader["Id"],
                        ClientId = (int)reader["ClientId"],
                        Number = reader["Number"].ToString(),
                        DeviceId = reader["DeviceId"] == DBNull.Value ? (int?)null : (int)reader["DeviceId"],
                        DeviceName = reader["DeviceName"]?.ToString()
                    });
                }
            }

            return Ok(phoneNumbers);
        }

        private bool ClientExists(int clientId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Client WHERE Id = @ClientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private bool PhoneNumberExistsForClient(int clientId, string number)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM PhoneNumbers WHERE ClientId = @ClientId AND Number = @Number";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                cmd.Parameters.AddWithValue("@Number", number);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult AddPhoneNumber([FromBody] PhoneNumberDto phone)
        {
            if (phone == null)
                return BadRequest("Phone data is required.");

            if (phone.ClientId <= 0 || !ClientExists(phone.ClientId))
                return BadRequest("Invalid or non-existent Client ID.");

            if (string.IsNullOrWhiteSpace(phone.Number))
                return BadRequest("Phone number is required.");

            string trimmedNumber = phone.Number.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedNumber, @"^\d{8,15}$"))
                return BadRequest("Phone number must be digits only and 8–15 digits long.");

            if (PhoneNumberExistsForClient(phone.ClientId, trimmedNumber))
                return BadRequest("This phone number already exists for this client.");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO PhoneNumbers (ClientId, Number, DeviceId) 
                    VALUES (@ClientId, @Number, @DeviceId)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", phone.ClientId);
                cmd.Parameters.AddWithValue("@Number", trimmedNumber);
                cmd.Parameters.AddWithValue("@DeviceId", (object)phone.DeviceId ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }

        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeletePhoneNumber(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

               
                string checkQuery = "SELECT COUNT(*) FROM PhoneNumberReservation WHERE PhoneNumberId = @Id";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Id", id);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        return BadRequest("This phone number is reserved and cannot be deleted.");
                    }
                }

                string query = "DELETE FROM PhoneNumbers WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound();
                }
            }

            return Ok();
        }

    }
}
