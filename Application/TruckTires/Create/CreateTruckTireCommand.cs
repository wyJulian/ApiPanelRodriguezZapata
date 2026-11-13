using Domain.Trucks;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.Create
{
    public class CreateTruckTireCommand : IRequest<TruckTireDTO>
    {
        public int TruckId { get; set; }
        public required string Position { get; set; }
        public string? Brand { get; set; }
        public decimal? TreadDepthMm { get; set; }
        public int? PressurePsi { get; set; }
        public string? Condition { get; set; }
        public string? Notes { get; set; }
    }
}
