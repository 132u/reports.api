using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reports.Application.Services;
using Reports.Domain.Entities;
using System.Security.Claims;

namespace Reports.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // все методы требуют авторизацию
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        // GET /api/reports
        [HttpGet]
        public async Task<IActionResult> GetReports()
        {
            var user = GetCurrentUser();
            var reports = await _reportService.GetReportsAsync(user);
            return Ok(reports);
        }

        // POST /api/reports
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReportRequest request)
        {
            var user = GetCurrentUser();
            var report = await _reportService.CreateReportAsync(user, request.Date, request.Price, request.Description, request.PaymentType);
            return Ok(report);
        }

        // PUT /api/reports/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReportRequest request)
        {
            var user = GetCurrentUser();
            var updated = await _reportService.UpdateReportAsync(user, id, request.Date, request.Price, request.Description, request.PaymentType);
            if (updated == null) return Forbid();
            return Ok(updated);
        }

        private User GetCurrentUser()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var name = User.FindFirstValue(ClaimTypes.Name)!;
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "placeholder@email.com";
            var roles = (UserRole)Enum.Parse(typeof(UserRole), User.FindFirstValue(ClaimTypes.Role)!);

            return new User(userId, name, email, "hashed", roles);
        }
    }

    public class CreateReportRequest
    {
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentType PaymentType { get; set; }
    }

    public class UpdateReportRequest : CreateReportRequest { }
}