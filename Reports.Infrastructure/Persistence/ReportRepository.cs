using Microsoft.EntityFrameworkCore;
using Reports.Application.Interfaces;
using Reports.Domain.Entities;

namespace Reports.Infrastructure.Persistence;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;
    public ReportRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(Report report) => await _context.Reports.AddAsync(report);
    public async Task DeleteAsync(Guid id)
    {
        var report = await _context.Reports.FindAsync(id);
        if (report != null) _context.Reports.Remove(report);
    }
    public async Task<IEnumerable<Report>> GetAllAsync() => await _context.Reports.ToListAsync();
    public async Task<Report?> GetByIdAsync(Guid id) => await _context.Reports.FindAsync(id);
    public async Task<IEnumerable<Report>> GetByDriverIdAsync(Guid driverId) =>
        await _context.Reports.Where(r => r.DriverId == driverId).ToListAsync();
    public async Task UpdateAsync(Report report) => _context.Reports.Update(report);
}