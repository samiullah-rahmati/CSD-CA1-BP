using System.Collections.Generic;
using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// page model

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        private readonly TelemetryClient _telemetry;

        // Optional: only available when Application Insights is configured
        public BloodPressureModel(TelemetryClient telemetry = null)
        {
            _telemetry = telemetry;
        }

        [BindProperty]                              // bound on POST
        public BloodPressure BP { get; set; }

        // setup initial data
        public void OnGet()
        {
            BP = new BloodPressure() { Systolic = 100, Diastolic = 60 };
        }

        // POST, validate
        public IActionResult OnPost()
        {
            // a malformed POST without a reading would crash with HTTP 500 (null reference)
            if (BP == null)
            {
                return BadRequest();
            }

            // extra validation
            if (!(BP.Systolic > BP.Diastolic))
            {
                ModelState.AddModelError("", "Systolic must be greater than Diastolic");
            }

            // telemetry: record the category only, never the readings (health data)
            if (ModelState.IsValid)
            {
                _telemetry?.TrackEvent("BloodPressureCalculated", new Dictionary<string, string>
                {
                    ["Category"] = BP.Category.ToString()
                });
            }

            return Page();
        }
    }
}
