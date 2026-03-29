using Clashcore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Clashcore.Controllers;

public class ProPlayerController : Controller
{
    private readonly IProfileService _profileService;

    public ProPlayerController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [Route("ProPlayer/{id:int}")]
    public async Task<IActionResult> Index(int id)
    {
        var model = await _profileService.GetProPlayerAsync(id);

        if (model == null)
            return View("NotFound");

        return View(model);
    }
}
