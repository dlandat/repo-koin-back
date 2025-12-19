using MediatR;

using Microsoft.AspNetCore.Mvc;

namespace koin.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AntiFraudController : BaseController
    {
        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        public AntiFraudController(IMediator mediator)  
            : base(mediator)
        {
        }

        #endregion

        [HttpPost(Name = "Antifraud")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<string>> OnlinePay([FromBody] string request)
        {
            var response = await _mediator.Send(request);

            return Ok(response);
        }
    }
}
