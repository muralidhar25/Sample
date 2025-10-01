using Dalim.Graphite.Portal.ApplicationCore.Extensions;

namespace Dalim.Graphite.Portal.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectCatalogController : ControllerBase
{
    private readonly ILogger<ProjectCatalogController> _logger;
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectCatalogController"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="mediator">The mediator.</param>
    public ProjectCatalogController(ILogger<ProjectCatalogController> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    /// <summary>
    /// Searches the catalogs using the search string and provides a list of project catalog
    /// </summary>
    /// <param name="searchString">The search string</param>
    /// <param name="pageNumber">The page number</param>
    /// <param name="sortDir">The sort direction</param>
    /// <param name="pageSize">The page size</param>
    /// <param name="email">The email</param>
    /// <returns>A list of type GetProjectCatalogPageRequestModel</returns>
    /// <response code="200">Returns a list of type GetProjectCatalogPageRequestModel</response>
    /// <response code="400">Returns a JSON result with exception details</response>
    /// <response code="401">Returns with no content</response>
    /// <response code="500">Returns an internal server error</response>
    [Authorize]
    [HttpGet("search")]
    [ProducesResponseType(typeof(List<GetProjectCatalogResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ServiceFilter(typeof(BadRequestExceptionFilter))]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] string searchString = "",
        [FromQuery] int pageNumber = 1,
        [FromQuery] string sortDir = "ASC",
        [FromQuery] int pageSize = 10,
        [FromQuery] string email = "")
    {
        return Ok(await _mediator.Send(new GetProjectCatalogPageRequestModel(searchString?.ToSanitizedString(), pageNumber, sortDir, pageSize, email)));
    }
}
