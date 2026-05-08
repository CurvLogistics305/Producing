using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags;
using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers
{
    public class Offer
    {
        [Key]
        public int OfferId { get; set; }
        public string CustomId { get; set; }
        public string OfferType { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public DateTime RespondedDate { get; set; }
        public int NumberOfVisits { get; set; }
        public bool Uncounterable { get; set; }
        public bool Hod { get; set; }

        public string CreatedBy { get; set; } // Simplified to string
        [ForeignKey("CreatedBy")]
        public User User { get; set; }

        public int AccountDetailId { get; set; }
        [ForeignKey("AccountDetailId")]
        public AccountDetail AccountDetail { get; set; }

        public int OriginId { get; set; }
        [ForeignKey("OriginId")]
        public Origin Origin { get; set; }

        public int DestinationId { get; set; }
        [ForeignKey("DestinationId")]
        public Destination Destination { get; set; }

        public int PickUpDateId { get; set; }
        [ForeignKey("PickUpDateId")]
        public PickUpDate PickUpDate { get; set; }

        public int DeliveryDateId { get; set; }
        [ForeignKey("DeliveryDateId")]
        public DeliveryDate DeliveryDate { get; set; }

        public int TransportationId { get; set; }
        [ForeignKey("TransportationId")]
        public Transportation Transportation { get; set; }

        public int CurrencyId { get; set; }
        [ForeignKey("CurrencyId")]
        public Currency Currency { get; set; }
        public DateTime ExpiryDate { get; set; }

        public int WithdrawalId { get; set; }
        [ForeignKey("WithdrawalId")]
        public Withdrawal Withdrawal { get; set; }

        public int RejectionId { get; set; }
        [ForeignKey("RejectionId")]
        public Rejection Rejection { get; set; }

        public int CommentId { get; set; }
        [ForeignKey("CommentId")]
        public Comment Comment { get; set; }

        public string RequestSourceType { get; set; }
        public string SourceRoutingGuideId { get; set; }
        public string RoutingGuideCustomId { get; set; }
        public string RoutingGuideName { get; set; }

        public ICollection<Tag> Tags { get; set; }
        public ICollection<Quote> Quotes { get; set; }
        public ICollection<Equipment> Equipments { get; set; }
        public ICollection<OfferService> OfferServices { get; set; }
        public ICollection<Location> ShipLocations { get; set; }
        public ICollection<Order> CustomerOrders { get; set; }
    }
}
