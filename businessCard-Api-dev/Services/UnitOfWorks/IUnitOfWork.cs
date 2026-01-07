namespace BusinessCardAPI.Services.UnitOfWorks;

public interface IUnitOfWork
{
    public Task<int> SaveChangesAsync();
}