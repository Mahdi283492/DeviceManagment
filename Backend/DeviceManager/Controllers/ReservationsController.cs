using DeviceManager.Models;
using DeviceManagerAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Http;

namespace DeviceManagerAPI.Controllers
{
    [RoutePrefix("api/reservations")]
    public class ReservationsController : ApiController
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;

       
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetReservations()
        {
            var reservations = new List<Reservation>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT r.Id, r.ClientId, c.Name AS ClientName, p.Number AS PhoneNumber,
                           r.BeginEffectiveDate, r.EndEffectiveDate
                    FROM PhoneNumberReservation r
                    INNER JOIN Client c ON r.ClientId = c.Id
                    INNER JOIN PhoneNumbers p ON r.PhoneNumberId = p.Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    reservations.Add(new Reservation
                    {
                        Id = (int)reader["Id"],
                        ClientId = (int)reader["ClientId"],
                        ClientName = reader["ClientName"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        BeginEffectiveDate = reader["BeginEffectiveDate"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["BeginEffectiveDate"],
                        EndEffectiveDate = reader["EndEffectiveDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["EndEffectiveDate"]
                    });
                }
            }

            return Ok(reservations);
        }

        [HttpGet]
        [Route("client/{clientId}")]
        public IHttpActionResult GetReservedPhonesByClient(int clientId)
        {
            var results = new List<PhoneNumber>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT p.Id, p.Number
                    FROM PhoneNumbers p
                    INNER JOIN PhoneNumberReservation r ON p.Id = r.PhoneNumberId
                    WHERE r.ClientId = @ClientId AND r.EndEffectiveDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Add(new PhoneNumber
                    {
                        Id = (int)reader["Id"],
                        Number = reader["Number"].ToString()
                    });
                }
            }

            return Ok(results);
        }

        
        [HttpGet]
        [Route("unreserved")]
        public IHttpActionResult GetUnreservedPhoneNumbers()
        {
            var results = new List<PhoneNumber>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                   SELECT p.Id, p.Number
FROM PhoneNumbers p
WHERE NOT EXISTS (
    SELECT 1 FROM PhoneNumberReservation r
    WHERE r.PhoneNumberId = p.Id AND r.EndEffectiveDate IS NULL
)
";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Add(new PhoneNumber
                    {
                        Id = (int)reader["Id"],
                        Number = reader["Number"].ToString()
                    });
                }
            }

            return Ok(results);
        }

       
        [HttpPost]
        [Route("reserve")]
        public IHttpActionResult ReservePhoneNumber(ReservationRequest req)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO PhoneNumberReservation (ClientId, PhoneNumberId, BeginEffectiveDate, EndEffectiveDate)
                    VALUES (@ClientId, @PhoneNumberId, GETDATE(), NULL);";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", req.ClientId);
                cmd.Parameters.AddWithValue("@PhoneNumberId", req.PhoneNumberId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }

        
        [HttpPost]
        [Route("unreserve")]
        public IHttpActionResult UnreservePhoneNumber(ReservationRequest req)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE PhoneNumberReservation
                    SET EndEffectiveDate = GETDATE()
                    WHERE ClientId = @ClientId AND PhoneNumberId = @PhoneNumberId AND EndEffectiveDate IS NULL;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ClientId", req.ClientId);
                cmd.Parameters.AddWithValue("@PhoneNumberId", req.PhoneNumberId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return Ok();
        }
    }
}
