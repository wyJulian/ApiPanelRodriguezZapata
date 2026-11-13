namespace Domain.DocumentExpirations
{
    public interface IDocumentExpirationRepository
    {
        Task<List<DocumentExpiration>> GetAllDocumentExpirationsAsync(int? truckId = null);
        Task<DocumentExpiration?> GetDocumentExpirationByIdAsync(int id);
        Task<DocumentExpiration> AddDocumentExpirationAsync(DocumentExpiration entity);
        Task<DocumentExpiration> UpdateDocumentExpirationAsync(DocumentExpiration entity);
        Task<bool> DeleteDocumentExpirationAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
    }
}
