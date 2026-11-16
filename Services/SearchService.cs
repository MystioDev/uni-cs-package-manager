using uni_cs_package_manager.Data;

namespace uni_cs_package_manager.Services;

public class SearchService
{
    private readonly AppDbContext _dbContext;

    public SearchService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
}
