namespace Application.IServices
{
    public interface IPdfStorage
    {
        Task<string> SaveAsync(string folder, Stream content);

        Stream? Open(string relativePath);

        void Delete(string relativePath);
    }
}
