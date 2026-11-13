namespace Domain.Pages
{
    public interface IPageRepository
    {
        Task<List<Page>> GetAllPagesAsync();
        Task<Page?> GetPageByIdAsync(int id);
        Task<Page> AddPageAsync(Page entity);
        Task<Page> UpdatePageAsync(Page entity);
        Task<bool> DeletePageAsync(int id);
        Task<bool> ExistsByRouteAsync(string route, int? exceptId = null);
    }
}
