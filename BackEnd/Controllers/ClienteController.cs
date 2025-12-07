using BackEnd.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BackEnd.Models;
using System.Security.Claims;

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
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            return Ok(service.VerClientes(userId));

        }

        [HttpPost]
        public ActionResult Post(ClienteModel cliente)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            cliente.UserId = userId; 

            return Ok(service.SalvarCliente(cliente));
        }





    }
}
