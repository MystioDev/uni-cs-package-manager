using uni_cs_package_manager.Data;

namespace uni_cs_package_manager.Services;

public class ReportService
{
    private readonly AppDbContext _dbContext;

    public ReportService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
}
