using Core.Application.Interfaces;
using Core.Application.ViewModels.Client;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Client))]
    public class ClientController : Controller
    {
        private readonly IProfessionalProfileService _professionalProfileService;

        public ClientController(IProfessionalProfileService professionalProfileService)
        {
            _professionalProfileService = professionalProfileService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var dtos = await _professionalProfileService.GetAllSummariesAsync();

            var viewModels = dtos.Select(dto => new ProfessionalSummaryViewModel
            {
                Id = dto.Id,
                FullName = dto.FullName,
                Specialty = dto.Specialty.ToString(),
                Location = dto.Location,
                ShortDescription = dto.ShortDescription
            }).ToList();

            return View(viewModels);
        }
    }
}