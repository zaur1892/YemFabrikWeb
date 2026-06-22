using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using YemFabrikWeb.Models;
using YemFabrikWeb.Services;

namespace YemFabrikWeb.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IYemFabrikRepository _repository;

        public IndexModel(IYemFabrikRepository repository)
        {
            _repository = repository;
        }

        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? VehicleNumber { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ProductName { get; set; }

        public AnbarSummary Summary { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!StartDate.HasValue || !EndDate.HasValue)
            {
                var maxDate = await _repository.GetMaxRecordDateAsync();
                EndDate = maxDate.Date;
                StartDate = maxDate.Date.AddDays(-30);
            }

            var filter = new AnbarFilter
            {
                StartDate = StartDate.Value,
                EndDate = EndDate.Value,
                VehicleNumber = VehicleNumber,
                ProductName = ProductName
            };

            Summary = await _repository.GetAnbarSummaryAsync(filter);
            return Page();
        }

        public async Task<IActionResult> OnGetDataAsync()
        {
            if (!StartDate.HasValue || !EndDate.HasValue)
            {
                var maxDate = await _repository.GetMaxRecordDateAsync();
                EndDate = maxDate.Date;
                StartDate = maxDate.Date.AddDays(-30);
            }

            var filter = new AnbarFilter
            {
                StartDate = StartDate.Value,
                EndDate = EndDate.Value,
                VehicleNumber = VehicleNumber,
                ProductName = ProductName
            };

            var records = await _repository.GetAnbarRecordsAsync(filter);
            var summary = await _repository.GetAnbarSummaryAsync(filter);

            return new JsonResult(new
            {
                records,
                summary
            });
        }
    }
}
