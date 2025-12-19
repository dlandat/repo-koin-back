using MediatR;

using Microsoft.AspNetCore.Mvc;

namespace koin.api.Controllers
{
    public class BaseController : Controller
    { // variables

        #region Variables

        protected readonly IMediator _mediator;

        #endregion

        // =============================
        // constructores y destructores

        #region Constructores y Destructores

        public BaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        #endregion
    }
}
