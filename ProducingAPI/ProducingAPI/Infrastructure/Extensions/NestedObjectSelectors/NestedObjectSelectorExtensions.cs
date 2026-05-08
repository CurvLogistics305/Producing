using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Extensions.NestedObjectSelectors
{
    public static class NestedObjectSelectorExtensions
    {
        public static Expression<Func<Address, GetAddressDto>> AddressSelector()
        {
            return a => new GetAddressDto
            {
                AddressId = a.AddressId,
                Line1 = a.Line1,
                Line2 = a.Line2,
                City = a.City,
                State = a.State,
                Zip = a.Zip,
                Lon = a.Lon,
                Lat = a.Lat,
                Type = a.Type,
                IsPrimary = a.IsPrimary,
                Deleted = a.Deleted,
                CountryId = a.CountryId,
                CountryName = a.Country != null ? a.Country.CountryName : null,
                ContactInfoId = a.ContactInfoId.Value,
                CreatedDate = a.CreatedDate,
                BillingIds = new List<int>()
            };
        }

        public static Expression<Func<Email, GetEmailDto>> EmailSelector()
        {
            return e => new GetEmailDto
            {
                EmailId = e.EmailId,
                EmailAddress = e.EmailAddress,
                Type = e.Type,
                IsPrimary = e.IsPrimary,
                ContactInfoId = e.ContactInfoId.Value,
                CreatedDate = e.CreatedDate
            };
        }

        public static Expression<Func<Phone, GetPhoneDto>> PhoneSelector()
        {
            return p => new GetPhoneDto
            {
                PhoneId = p.PhoneId,
                Number = p.Number,
                Extension = p.Extension,
                Type = p.Type,
                IsPrimary = p.IsPrimary,
                Deleted = p.Deleted,
                CountryId = p.CountryId,
                CountryName = p.Country != null ? p.Country.CountryName : null,
                ContactInfoId = p.ContactInfoId.Value,
                CreatedDate = p.CreatedDate
            };
        }
    }
}
