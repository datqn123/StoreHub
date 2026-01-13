using Managament.DTO.Request;
using Managament.DTO.Response;
using Managament.Services.CRUD;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Managament.Controllers.Store
{
    [Route("api/store")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly StoreService _storeService;

        public StoreController(StoreService storeService)
        {
            _storeService = storeService;
        }

        // create store
        [HttpPost("create")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create([FromBody] StoreRequest request)
        {
            var rs = await _storeService.CreateNewStore(request);
            return StatusCode(201, rs);
        }

        // delete store
        [HttpPost("delete/{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            var rs = await _storeService.DeleteStore(id);
            return Ok(rs);
        }

        // update store
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateStore(int id, [FromBody] StoreRequest request)
        {
            var rs = await _storeService.UpdateStore(request, id);
            return Ok(rs);
        }
    }
}
