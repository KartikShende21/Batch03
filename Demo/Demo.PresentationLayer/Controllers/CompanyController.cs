
using Demo.BussineesLayer.IRepository;
using Microsoft.AspNetCore.Mvc;
using Demo.BussineesLayer.Model;
using Demo.PresentationLayer.Filters;


namespace Demo.PresentationLayer.Controllers
{
    [ServiceFilter(typeof(CustomActionFilters))]
    public class CompanyController : Controller
    {

        ICompanyRepository _companyRepository;
        public CompanyController(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }
       
        public IActionResult Company()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Company company)
        {
            _companyRepository.Create(company);
            return RedirectToAction("Company");
        }

        public IActionResult Delete(int id)
        {
            _companyRepository.Delete(id);
            return RedirectToAction("Company");
        }
        public IActionResult CompanyView(int id)
        {
            var company = _companyRepository.GetById(id);
            return View(company);
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var company = _companyRepository.GetById(id);
            return View(company);
        }
        [HttpPost]
        public IActionResult Update(Company company)
        {
            var Company = _companyRepository.Update(company);
            return RedirectToAction("Company");
        }
    }
}
