using System.Collections.Generic;
using ContactsApp.DataAccess;
using ContactsApp.Domain;

namespace ContactsApp.Business
{
    public static class CountryService
    {
        public static List<CountryDTO> GetAllCountries()
        {
            List<CountryDTO> countries = CountryData.GetAll();
            return countries ?? new List<CountryDTO>();
        }
    }
}
