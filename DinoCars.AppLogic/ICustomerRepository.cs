using DinoCars.Domain;

namespace DinoCars.AppLogic
{
    public interface ICustomerRepository
    {
        /// <param name="phone">In the stored format (<see cref="Domain.Common.PhoneNumberFormat.Normalize"/>).</param>
        Task<Customer?> FindByPhoneAsync(string phone, CancellationToken cancellationToken = default);
        void Add(Customer customer);
    }
}
