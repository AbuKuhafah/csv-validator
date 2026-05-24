using ir_coding_task_csv_validator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ir_coding_task_csv_validator.Controllers;

[ApiController]
[Route("[controller]")]
public class ValidatorController : ControllerBase
{
    private readonly ILogger<ValidatorController> _logger;

    private readonly ValidateService _validatorService;

    public ValidatorController(ILogger<ValidatorController> logger, ValidateService validateService)
    {
        _logger = logger;
        _validatorService = validateService;
    }

    [Route("Validate")]
    [HttpPost]
    public IActionResult Validate(IFormFile csvFile, IFormFile jobTitleFile)
    {
        var results = _validatorService.ValidateAll(csvFile.OpenReadStream(), jobTitleFile.OpenReadStream());
        return Ok(results);
    }
}
