using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ContactsApp.Domain;

namespace ContactsApp.DataAccess
{
    public static class ContactData
    {
        public static ContactDTO GetById(int contactID)
        {
            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Contacts_GetById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ContactID", SqlDbType.Int).Value = contactID;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return MapContact(reader);
                }
            }
        }

        public static List<ContactDTO> GetAll()
        {
            List<ContactDTO> contacts = new List<ContactDTO>();

            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Contacts_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        contacts.Add(MapContact(reader));
                }
            }

            return contacts;
        }

        public static int Add(ContactDTO contact)
        {
            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Contacts_Create", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                AddContactParameters(command, contact);

                connection.Open();
                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return -1;

                return Convert.ToInt32(result);
            }
        }

        public static bool Update(ContactDTO contact)
        {
            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Contacts_Update", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ContactID", SqlDbType.Int).Value = contact.ContactID;
                AddContactParameters(command, contact);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public static bool Delete(int contactID)
        {
            using (SqlConnection connection = new SqlConnection(DataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("dbo.sp_Contacts_Delete", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ContactID", SqlDbType.Int).Value = contactID;

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private static ContactDTO MapContact(SqlDataReader reader)
        {
            return new ContactDTO(
                Convert.ToInt32(reader["ContactID"]),
                ReadString(reader, "FirstName"),
                ReadString(reader, "LastName"),
                ReadString(reader, "Email"),
                ReadString(reader, "Phone"),
                ReadString(reader, "Address"),
                reader["CountryID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CountryID"])
            );
        }

        private static string ReadString(SqlDataReader reader, string columnName)
        {
            object value = reader[columnName];
            return value == DBNull.Value ? string.Empty : value.ToString();
        }

        private static object DbString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static void AddContactParameters(SqlCommand command, ContactDTO contact)
        {
            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = contact.FirstName.Trim();
            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = contact.LastName.Trim();
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = DbString(contact.Email);
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = DbString(contact.Phone);
            command.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = DbString(contact.Address);
            command.Parameters.Add("@CountryID", SqlDbType.Int).Value = contact.CountryID;
        }
    }
}
