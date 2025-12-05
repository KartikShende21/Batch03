
using ITBOOSTUP.USM.Application.DTO;
using ITBOOSTUP.USM.Application.Interface;
using ITBOOSTUP.USM.Application.Services;
using ITBOOSTUP.USM.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITBOOSTUP.ProductAdmin.Api.Controllers
{

    public class RoleController : ApiBaseController
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleServices)
        {
            _roleService = roleServices;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var data = _roleService.Get();
            return Ok(data);
        }
        [HttpPost("list")]
        public IActionResult List(DataQuerayRequest requestQueary)
        {
            var data = _roleService.List(requestQueary);
            return Ok(data);
        }
        [HttpPost]
        public IActionResult Create(RoleDto request)
        {
            var data = _roleService.Create(request);
            return Ok(data);
        }
        [HttpPut]
        public IActionResult Update(RoleDto request)
        {
            var data = _roleService.Update(request);
            return Ok(data);
        }
        [HttpGet]
        public IActionResult GetById(int id)
        {
            var data = _roleService.GetById(id);
            return Ok(data);
        }
        [HttpPost("Export")]
        public IActionResult Export (DataQuerayRequest requestQueary)
        {
            var data = _roleService.Export(requestQueary);
                return Ok(data);
        }
    }
}

