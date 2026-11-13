namespace Domain.DocumentExpirations
{
    public class DocumentExpirationDTO
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public required string Document { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
