using System.Collections.Generic;
using ContactsApp.DataAccess;
using ContactsApp.Domain;

namespace ContactsApp.Business
{
    public static class ContactService
    {
        public static ContactDTO GetById(int contactID)
        {
            if (contactID <= 0)
                return null;

            return ContactData.GetById(contactID);
        }

        public static List<ContactDTO> GetAll()
        {
            List<ContactDTO> contacts = ContactData.GetAll();
            return contacts ?? new List<ContactDTO>();
        }

        public static int CreateContact(ContactDTO contact)
        {
            if (!IsValid(contact))
                return -1;

            int newID = ContactData.Add(contact);

            if (newID > 0)
                contact.ContactID = newID;

            return newID;
        }

        public static bool UpdateContact(ContactDTO contact)
        {
            if (contact == null || contact.ContactID <= 0 || !IsValid(contact))
                return false;

            return ContactData.Update(contact);
        }

        public static bool DeleteContact(int contactID)
        {
            if (contactID <= 0)
                return false;

            return ContactData.Delete(contactID);
        }

        private static bool IsValid(ContactDTO contact)
        {
            if (contact == null)
                return false;

            if (string.IsNullOrWhiteSpace(contact.FirstName) || contact.FirstName.Trim().Length > 50)
                return false;

            if (string.IsNullOrWhiteSpace(contact.LastName) || contact.LastName.Trim().Length > 50)
                return false;

            if (!string.IsNullOrWhiteSpace(contact.Email) && contact.Email.Trim().Length > 100)
                return false;

            if (!string.IsNullOrWhiteSpace(contact.Phone) && contact.Phone.Trim().Length > 20)
                return false;

            if (!string.IsNullOrWhiteSpace(contact.Address) && contact.Address.Trim().Length > 200)
                return false;

            return contact.CountryID > 0;
        }
    }
}
