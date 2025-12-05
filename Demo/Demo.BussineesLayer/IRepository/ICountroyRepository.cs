using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.BussineesLayer.Model;

namespace Demo.BussineesLayer.IRepository
{
    internal interface ICountroyRepository
    {
        public interface ICountryRepository
        {
            public int Create(Country country);
            public int Update(Country country);
            public void Delete(int id);

            public List<Country> List();
            public Country GetElementById(int id);
        }
    }
}
