using Reports.Application.Interfaces;
using Reports.Domain.Entities;

namespace Reports.Application.Services;

public class ReportService
{
    private readonly IReportRepository _repository;

    public ReportService(IReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<Report> CreateReportAsync(User user, DateTime date, decimal price, string description, PaymentType paymentType)
    {
        var report = new Report(user.Id, date, price, description, paymentType);
        await _repository.AddAsync(report);
        return report;
    }

    public async Task<Report?> UpdateReportAsync(User user, Guid reportId, DateTime date, decimal price, string description, PaymentType paymentType)
    {
        var report = await _repository.GetByIdAsync(reportId);
        if (report == null) return null;

        if (!user.HasRole(UserRole.Admin) && report.DriverId != user.Id)
            return null; // водитель может менять только свои отчеты

        report.Update(date, price, description, paymentType);
        await _repository.UpdateAsync(report);
        return report;
    }

    public async Task<IEnumerable<Report>> GetReportsAsync(User user)
    {
        if (user.HasRole(UserRole.Admin))
            return await _repository.GetAllAsync();
        else
            return await _repository.GetByDriverIdAsync(user.Id);
    }
}