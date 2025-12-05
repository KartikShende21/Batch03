

using Demo.BussineesLayer.Model;

namespace Demo.BussineesLayer.IRepository
{
    public interface ICompanyRepository
    {
        public int Create(Company company);
        public int Update(Company company);
        public List<Company> List();
        public Company GetById(int id);
        public void Delete(int id);
    }
}
