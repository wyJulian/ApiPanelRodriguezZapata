namespace Domain.Clients
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllClientsAsync();
        Task<Client?> GetClientByIdAsync(int id);
        Task<Client> AddClientAsync(Client entity);
        Task<Client> UpdateClientAsync(Client entity);
        Task<bool> DeleteClientAsync(int id);
        Task<bool> ExistsByNameAsync(string value, int? exceptId = null);
    }
}
