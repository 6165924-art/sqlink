using auction.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace auction.Api.Controllers
{
    [ApiController]
    [Route("api/auctions")]
    public class AuctionsController : ControllerBase
    {
        private readonly IAuctionService _service;

        public AuctionsController(IAuctionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAuctions());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var auction = await _service.GetAuction(id);
            if (auction == null) return NotFound();
            return Ok(auction);
        }

        [HttpPost("{id}/bid")]
        public async Task<IActionResult> PlaceBid(int id, [FromBody] decimal amount)
        {
            var result = await _service.PlaceBid(id, amount);
            if (!result) return BadRequest("Invalid bid");
            return Ok();
        }
    }
}