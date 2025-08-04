using DeviceManager.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace DeviceManager.Controllers
{
    [RoutePrefix("api/reports")]
    public class ReportsController : ApiController
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["DeviceDB"].ConnectionString;


        [HttpGet]
        [Route("clients-per-type")]
        public IEnumerable<ClientTypeReport> GetClientsPerType(int? typeId = null)
        {
            List<ClientTypeReport> list = new List<ClientTypeReport>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT 
                        CASE 
                            WHEN Type = 0 THEN 'Individual' 
                            WHEN Type = 1 THEN 'Organization' 
                            ELSE 'Unknown' END AS Type,
                        COUNT(*) AS NoOfClients
                    FROM Client
                    WHERE (@typeId IS NULL OR Type = @typeId)
                    GROUP BY Type";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@typeId", (object)typeId ?? DBNull.Value);

                conn.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new ClientTypeReport
                        {
                            Type = rdr["Type"].ToString(),
                            NoOfClients = Convert.ToInt32(rdr["NoOfClients"])
                        });
                    }
                }
            }
            return list;
        }

        [HttpGet]
        [Route("phone-status-per-device")]
        public IEnumerable<PhoneNumberStatusReport> GetPhoneStatusPerDevice(int? deviceId = null, string status = null)
        {
            List<PhoneNumberStatusReport> list = new List<PhoneNumberStatusReport>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT 
                d.Name AS Device,
                CASE 
                    WHEN r.Id IS NOT NULL THEN 'Reserved' 
                    ELSE 'Unreserved' 
                END AS Status,
                COUNT(*) AS Count
            FROM PhoneNumbers p
            INNER JOIN Device d ON p.DeviceId = d.Id
            LEFT JOIN PhoneNumberReservation r 
                ON r.PhoneNumberId = p.Id
                AND r.EndEffectiveDate IS NULL
            WHERE (@deviceId IS NULL OR d.Id = @deviceId)
            GROUP BY d.Name, CASE WHEN r.Id IS NOT NULL THEN 'Reserved' ELSE 'Unreserved' END";

                if (!string.IsNullOrEmpty(status))
                {
                    sql = $@"SELECT * FROM ({sql}) AS t WHERE t.Status = @status";
                }

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@deviceId", (object)deviceId ?? DBNull.Value);
                if (!string.IsNullOrEmpty(status))
                    cmd.Parameters.AddWithValue("@status", status);

                conn.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new PhoneNumberStatusReport
                        {
                            Device = rdr["Device"].ToString(),
                            Status = rdr["Status"].ToString(),
                            Count = Convert.ToInt32(rdr["Count"])
                        });
                    }
                }
            }
            return list;
        }

    }
}