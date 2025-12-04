using BackEnd.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BackEnd.Models;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService service;

        public ClienteController(IClienteService service)
        {
            this.service = service;
        }


        [HttpGet]
        public ActionResult  Get()
        {
            return Ok(service.VerClientes());

        }

        [HttpPost]
        public ActionResult Post(ClienteModel cliente)
        {
            return Ok(service.SalvarCliente(cliente));
        }





    }
}
