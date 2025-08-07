using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CashDeskController : ControllerBase
    {
        private readonly ICashDeskService _cashDeskService;

        public CashDeskController(ICashDeskService cashDeskService)
        {
            _cashDeskService = cashDeskService;
        }

        [HttpGet]
        public IActionResult GetCashDesks()
        {
            IEnumerable<CashDesk> cashDesks = _cashDeskService.GetCashDesks();
            return Ok(cashDesks);
        }
    }

    public class CashDesk
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
    }

    public interface ICashDeskService
    {
        IEnumerable<CashDesk> GetCashDesks();
    }
}