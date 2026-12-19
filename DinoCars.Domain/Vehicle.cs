using DinoCars.Domain.Common;

namespace DinoCars.Domain
{
    public sealed class Vehicle
    {
        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public string Make { get; private set; } = null!;
        public string Model { get; private set; } = null!;
        public string LicensePlate { get; private set; } = null!;
        public string? Vin { get; private set; }

        public Customer Customer { get; private set; } = null!;
        private Vehicle() { }

        internal Vehicle(Guid customerId, string make, string model, string licensePlate, string? vin)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(make);
            ArgumentException.ThrowIfNullOrWhiteSpace(model);
            ArgumentException.ThrowIfNullOrWhiteSpace(licensePlate);

            Id = Guid.NewGuid();
            CustomerId = customerId;
            Make = make.Trim();
            Model = model.Trim();
            LicensePlate = LicensePlateFormat.Normalize(licensePlate);
            Vin = VinFormat.NormalizeOptional(vin);
        }
    }
}