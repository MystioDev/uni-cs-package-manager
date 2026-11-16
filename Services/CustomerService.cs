using uni_cs_package_manager.Data;

namespace uni_cs_package_manager.Services;

public class CustomerService
{
    private readonly AppDbContext _dbContext;

    public CustomerService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
}
