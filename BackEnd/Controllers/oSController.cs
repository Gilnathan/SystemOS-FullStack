using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BackEnd.Models;
using BackEnd.Services;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class oSController : ControllerBase
    {
        private readonly IoSService service;

        public oSController(IoSService service)
        {
            this.service = service;
        } 


        [HttpGet]
        public ActionResult Get()
        {
            return Ok(service.VerOs());
        }

        [HttpPost]
        public ActionResult Post( OsModels os)
        {
            service.SalvarOs(os);
            return Ok(os);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            service.DeletarOs(id);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, OsModels os)
        {
            service.EditarOs(os);
            return Ok();
        }

        

 
    
    }


}
