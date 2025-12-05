using Demo.BussineesLayer.IRepository;
using Demo.BussineesLayer.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyController (ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        [HttpGet("list")]
        public IActionResult CompanyList()
        {
            var companyData = _companyRepository.List();
            return Ok(companyData);

        }
        [HttpPost("create")]
        public IActionResult CreateCompany(Company company)
        {
            var responce = _companyRepository.Create(company);
            if (responce == -1)
                return Ok("Record added");
            else
                return BadRequest("not add");
        }
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            var compnayData = _companyRepository.GetById(id);
            return Ok(compnayData);
        }
        [HttpPut("update")]
        public IActionResult updateCompany(Company company)
        {
            var responce = _companyRepository.Update(company);
            if (responce == -1)
                return Ok("updated");
            else
                return BadRequest("not updated");
        }
    }

}
