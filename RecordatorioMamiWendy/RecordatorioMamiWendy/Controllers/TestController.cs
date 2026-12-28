using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecordatorioMamiWendy.Data;
using RecordatorioMamiWendy.Models;

namespace RecordatorioMamiWendy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        //[HttpGet]
        //public IActionResult Get()
        //{
        //    return Ok("Backend funcionando correctamente");
        //}


        //private readonly RecordatorioDbContext dbContext;
        //public TestController(RecordatorioDbContext _dbContext)
        //{
        //    this.dbContext = _dbContext;
        //}

        //[HttpGet]
        //public IActionResult Get()
        //{
        //    var medicam = dbContext.Medicamentos.ToList();

        //    return Ok(medicam);
        //}

    }
}
