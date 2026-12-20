using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ContactsApp.Domain;

namespace ContactsApp.DataAccess
{
    public static class CountryData
    {
        public static List<CountryDTO> GetAll()
        {
            List<CountryDTO> countries = new List<CountryDTO>();

            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Countries_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        countries.Add(new CountryDTO(
                            Convert.ToInt32(reader["CountryID"]),
                            reader["CountryName"].ToString()
                        ));
                    }
                }
            }

            return countries;
        }
    }
}
