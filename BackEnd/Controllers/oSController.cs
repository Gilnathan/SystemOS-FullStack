using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BackEnd.Models;
using BackEnd.Services;
using System.Security.Claims; 

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Microsoft.AspNetCore.Authorization.Authorize] 
    public class oSController : ControllerBase
    {
        private readonly IoSService service;

        public oSController(IoSService service)
        {
            this.service = service;
        } 

        [HttpGet]
        public ActionResult Get() // Removido parametro userId
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(service.VerOs(userId));
        }

        [HttpPost]
        public ActionResult Post(OsModels os)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Vincula a OS ao utilizador logado
            os.UserId = userId;
            
            service.SalvarOs(os);
            return Ok(os);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id) // Removido parametro userId da rota
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var sucesso = service.DeletarOs(id, userId);
            
            if (!sucesso) return NotFound("OS não encontrada ou acesso negado.");
            
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, OsModels os) // Removido parametro userId da rota
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Garante que o ID do objeto é o mesmo da URL
            if(id != os.Id) return BadRequest();

            var sucesso = service.EditarOs(os, userId);
            
            if (!sucesso) return NotFound("OS não encontrada ou acesso negado.");

            return Ok();
        }
    }
}