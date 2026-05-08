using Microsoft.EntityFrameworkCore;

#region Entities
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Loads;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Core.Domain.Entities.Chat;
using ProducingAPI.Core.Domain.Entities.Global;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Core.Domain.Entities.Products;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
#endregion

#region Configurations
using ProducingAPI.Configurations.EntityConfigs.Assets;
using ProducingAPI.Configurations.EntityConfigs.Carriers;
using ProducingAPI.Configurations.EntityConfigs.Chat;
using ProducingAPI.Configurations.EntityConfigs.ContactInfo;
using ProducingAPI.Configurations.EntityConfigs.Customers;
using ProducingAPI.Configurations.EntityConfigs.Documents;
using ProducingAPI.Configurations.EntityConfigs.Factors;
using ProducingAPI.Configurations.EntityConfigs.Global;
using ProducingAPI.Configurations.EntityConfigs.Global.Groups;
using ProducingAPI.Configurations.EntityConfigs.Insurance;
using ProducingAPI.Configurations.EntityConfigs.Loads;
using ProducingAPI.Configurations.EntityConfigs.Locations;
using ProducingAPI.Configurations.EntityConfigs.Orders;
using ProducingAPI.Configurations.EntityConfigs.Payments;
using ProducingAPI.Configurations.EntityConfigs.Products;
using ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory;
using ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages;
using ProducingAPI.Configurations.EntityConfigs.Shipments;
using ProducingAPI.Configurations.EntityConfigs.Temperatures;
using ProducingAPI.Configurations.EntityConfigs.Payments.Costs;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Dates;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Deliveries;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Drivers;
using ProducingAPI.Configurations.EntityConfigs.Shipments.PickUps;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Routes;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Thresholds;
using ProducingAPI.Configurations.EntityConfigs.Shipments.Times;
using ProducingAPI.Configurations.EntityConfigs.Accounts;
using ProducingAPI.Configurations.EntityConfigs.Offers.Quotes;
using ProducingAPI.Configurations.EntityConfigs.Offers.Rejections;
using ProducingAPI.Configurations.EntityConfigs.Products.Metrics;
using ProducingAPI.Configurations.EntityConfigs.Offers.Withdrawals;
using ProducingAPI.Configurations.EntityConfigs.Offers;
using ProducingAPI.Configurations.EntityConfigs.Assets.Equipments;
using ProducingAPI.Configurations.EntityConfigs.Tasks;
using ProducingAPI.Configurations.EntityConfigs.Orders.Flexes;
using ProducingAPI.Configurations.EntityConfigs.Incidents;
using ProducingAPI.Configurations.EntityConfigs.Assets.Vehicles;
using ProducingAPI.Configurations.EntityConfigs;
using ProducingAPI.Configurations.EntityConfigs.Tags;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Configurations.EntityConfigs.Reports;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Counters;
using ProducingAPI.Configurations.EntityConfigs.Customers.CustomerCreditApplication;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounting;
#endregion

namespace ProducingAPI.Infrastructure.Database
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        //Tables
        #region Tables (DbSets)

        public DbSet<User> Users { get; set; }

        #region Accounting
        public DbSet<AccountingNotificationRecipient> AccountingNotificationRecipients { get; set; }
        #endregion

        #region Accounts
        //Accounts
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountDetail> AccountDetails { get; set; }
        #endregion

        #region Assets
        //Assets
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<License> Licenses { get; set; }
        public DbSet<MovementStatus> MovementStatuses { get; set; }
        public DbSet<Tracking> Trackings { get; set; }
        //Asset-Equipment
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<EquipmentAttribute> EquipmentAttributes { get; set; }
        //Asset-Vehicles
        public DbSet<VehicleInfo> VehicleInfos { get; set; }
        public DbSet<VIN> VINs { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<MonetaryValue> MonetaryValues { get; set; }
        #endregion

        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }

        #region Chat
        //Chat
        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatRoomUser> ChatRoomUsers { get; set; }
        public DbSet<UserConnection> UserConnections { get; set; }
        #endregion

        #region ContactInfo
        //ContactInfo
        public DbSet<ContactInfo> ContactInfos { get; set; }
        //public DbSet<ContactOwner> ContactOwners { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Email> Emails { get; set; }
        public DbSet<Phone> Phones { get; set; }
        #endregion

        #region Carrier
        //Carrier
        public DbSet<Carrier> Carriers { get; set; }
        public DbSet<CarrierStatus> CarrierStatuses { get; set; }
        public DbSet<CarrierContact> CarrierContacts { get; set; }
        public DbSet<Authority> CarrierAuthorities { get; set; }
        public DbSet<Mode> CarrierModes { get; set; }
        public DbSet<CarrierService> CarrierServices { get; set; }
        public DbSet<Scac> SCACs { get; set; }
        #endregion

        #region Customer
        //Customer
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerStatus> CustomerStatuses { get; set; }
        public DbSet<CustomerRole> CustomerRoles { get; set; }
        public DbSet<CustomerCustomerRole> CustomerCustomerRoles { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<CommissionUser> CommissionUsers { get; set; }
        public DbSet<CustomerContact> CustomerContacts { get; set; }
        public DbSet<CustomerGroup> CustomerGroups { get; set; }

        //CustomerCredit
        public DbSet<CustomerCreditApplication> CustomerCreditApplications { get; set; }
        public DbSet<CustomerCreditStatus> CustomerCreditStatuses { get; set; }
        public DbSet<CreditSupplierReference> CreditSupplierReferences { get; set; }
        #endregion

        //Counters
        public DbSet<Counter> Counters { get; set; }

        #region Document
        //Documents
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocType> DocTypes { get; set; }
        public DbSet<DocumentInstance> DocumentInstances { get; set; }
        public DbSet<DocumentTemplate> DocumentTemplates { get; set; }
        #endregion

        #region Groups
        //Groups
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        #endregion

        #region Factors
        //Factors
        public DbSet<Factor> Factors { get; set; }
        public DbSet<FactorStatus> FactorStatuses { get; set; }
        #endregion

        //Files
        public DbSet<AppFile> AppFiles { get; set; }

        #region Incident
        //Incidents - a.k.a Exceptions
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<IncidentDocument> IncidentDocuments { get; set; }
        public DbSet<Reason> Reasons { get; set; }
        #endregion

        #region Insurance
        //Insurance
        public DbSet<Insurance> Insurances { get; set; }
        public DbSet<BusinessClaim> BusinessClaims { get; set; }
        #endregion

        //Loads
        public DbSet<Load> Loads { get; set; }

        #region Locations
        //Locations
        public DbSet<Location> Locations { get; set; }
        public DbSet<LocationInfo> LocationInfos { get; set; }
        public DbSet<Gps> GPS { get; set; }
        #endregion

        #region Offer
        //Offers
        public DbSet<Offer> Offers { get; set; }
        public DbSet<OfferContact> OfferContacts { get; set; }
        public DbSet<OfferService> OfferServices { get; set; }
        public DbSet<OwnerRequest> OwnerRequests { get; set; }
        //Offer-Quotes
        public DbSet<Quote> Quotes { get; set; }
        public DbSet<ReceiverQuote> ReceiverQuotes { get; set; }
        //Offer-Rejections
        public DbSet<Rejection> Rejections { get; set; }
        public DbSet<RejectionReason> RejectionReasons { get; set; }
        //Offer-Withdrawals
        public DbSet<Withdrawal> Withdrawals { get; set; }
        public DbSet<WithdrawalReason> WithdrawalReason { get; set; }
        #endregion

        #region Orders
        //Orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderType> OrderTypes { get; set; }
        public DbSet<OrderStatus> OrderStatuses { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<Contributor> Contributors { get; set; }
        public DbSet<Direction> Directions { get; set; }

        public DbSet<OrderShare> OrderShares { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }
        public DbSet<OrderShipment> OrderShipments { get; set; }
        public DbSet<OrderCost> OrderCosts { get; set; }
        public DbSet<OrderRoute> OrderRoutes { get; set; }
        public DbSet<OrderDocument> OrderDocuments { get; set; }
        //Order-Flexes
        public DbSet<FlexAttribute> FlexAttributes { get; set; }
        public DbSet<Field> Fields { get; set; }
        //Order-LtlShipmentServiceWrapper
        public DbSet<LtlShipmentServiceWrapper> LtlShipmentServices { get; set; }
        //Order-Audit
        public DbSet<OrderAuditLog> OrderAuditLogs { get; set; }
        public DbSet<OrderPhytoCertificate> OrderPhytoCertificates { get; set; }
        #endregion

        #region Payments
        //Payment
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentStatus> PaymentStatuses { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<PaymentTerm> PaymentTerms { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<AllowedCurrency> AllowedCurrencies { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Deduction> Deductions { get; set; }
        public DbSet<Fee> Fees { get; set; }
        public DbSet<Margin> Margins { get; set; }
        public DbSet<Value> Values { get; set; }
        //Payment-Cost
        public DbSet<Cost> Costs { get; set; }
        public DbSet<CostLineItem> CostLineItems { get; set; }
        #endregion

        #region Products
        //Products
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductDetail> ProductDetails { get; set; }
        public DbSet<ProductNote> ProductNotes { get; set; }
        public DbSet<ProductStatus> ProductStatuses { get; set; }
        public DbSet<Core.Domain.Entities.BusinessEntity.Products.Attribute> Attributes { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductDocument> ProductDocuments { get; set; }
        public DbSet<SpecialCondition> SpecialConditions { get; set; }
        public DbSet<FreightClass> FreightClasses { get; set; }
        public DbSet<ShelfLife> ShelfLives { get; set; }
        //Product-Inventory
        public DbSet<HoldCode> HoldCodes { get; set; }
        public DbSet<HoldCodeVariant> HoldCodeVariants { get; set; }
        public DbSet<Variant> Variants { get; set; }
        public DbSet<InventoryDate> InventoryDates { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        //Product-Metrics
        public DbSet<Dimension> Dimensions { get; set; }
        public DbSet<QtyUnit> QtyUnits { get; set; }
        public DbSet<Quantity> Quantities { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Volume> Volumes { get; set; }
        public DbSet<Weight> Weights { get; set; }
        //Product-Packages
        public DbSet<Package> Packages { get; set; }
        public DbSet<ProductPackage> ProductPackages { get; set; }
        public DbSet<ProductPickUpLocation> ProductPickUpLocations { get; set; }
        public DbSet<ProductDeliveryLocation> ProductDeliveryLocations { get; set; }
        public DbSet<PackageValue> PackageValues { get; set; }
        public DbSet<PackageVolume> PackageVolumes { get; set; }
        public DbSet<Traceability> Traceabilities { get; set; }
        #endregion

        #region Shipments
        //Shipments
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentStatus> ShipmentStatuses { get; set; }
        public DbSet<ShipmentAttribute> ShipmentAttributes { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<Hold> Holds { get; set; }
        public DbSet<IntegrationMetadata> IntegrationMetadatas { get; set; }

        //Junction
        public DbSet<IntegrationMetadataShipmentDate> IntegrationMetadataShipmentDates { get; set; }

        public DbSet<LastEtaDetail> LastEtaDetails { get; set; }
        public DbSet<LastFreeDay> LastFreeDays { get; set; }
        public DbSet<ModeInfo> ModeInfos { get; set; }
        public DbSet<Origin> Origins { get; set; }
        public DbSet<RunningLate> RunningLates { get; set; }
        public DbSet<SteamShipLine> SteamShipLines { get; set; }
        public DbSet<TotalSegmentValue> TotalSegmentValues { get; set; }
        public DbSet<Transportation> Transportations { get; set; }
        public DbSet<ShipmentLocationTracking> ShipmentLocationTrackings { get; set; }
        //Shipment-Dates
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentAttribute> AppointmentAttribute { get; set; }
        public DbSet<AppointmentService> AppointmentServices { get; set; }
        public DbSet<AppointmentRange> AppointmentRanges { get; set; }
        public DbSet<OriginalAppointmentDate> OriginalAppointmentDates { get; set; }
        public DbSet<PlannedAppointmentDate> PlannedAppointmentDates { get; set; }
        public DbSet<PlannedDate> PlannedDates { get; set; }
        public DbSet<ShipmentStartDate> ShipmentStartDates { get; set; }
        public DbSet<ShipmentEndDate> ShipmentEndDates { get; set; }
        //Shipment-Deliveries
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<DeliveryDate> DeliveryDates { get; set; }
        public DbSet<DeliveryLocation> DeliveryLocations { get; set; }
        //Shipment-Drivers
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Invitation> Invations { get; set; }
        //Shipment-PickUps
        public DbSet<PickUp> PickUps { get; set; }
        public DbSet<PickUpDate> PickUpDates { get; set; }
        public DbSet<PickUpLocation> PickUpLocations { get; set; }
        //Shipment-Routes
        public DbSet<FragmentDistance> FragmentDistances { get; set; }
        public DbSet<GlobalRoute> GlobalRoutes { get; set; }
        public DbSet<Lane> Lanes { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<RouteStep> RouteSteps { get; set; }
        public DbSet<StopLevelFragmentDistance> StopLevelFragmentDistances { get; set; }
        public DbSet<RateRange> RateRanges { get; set; }
        public DbSet<RateRangeType> RateRangesTypes { get; set; }
        public DbSet<RoutingGuide> RoutingGuides { get; set; }
        public DbSet<RoutingSequence> RoutingSequences { get; set; }
        public DbSet<RoutingStatus> RoutingStatus { get; set; }
        //Shipment-Thresholds
        public DbSet<LateThreshold> LateThresholds { get; set; }
        public DbSet<Threshold> Thresholds { get; set; }
        //Shipment-Times
        public DbSet<ExpectedDwellTime> ExpectedDwellTimes { get; set; }
        public DbSet<LayoverTime> LayoverTimes { get; set; }
        #endregion

        public DbSet<Vendor> Vendors { get; set; }

        #region Tasks
        public DbSet<Core.Domain.Entities.BusinessEntity.Tasks.Task> Tasks { get; set; }
        public DbSet<TaskFollower> TaskFollowers { get; set; }
        public DbSet<Link> Links { get; set; }
        public DbSet<Reminder> Reminders { get; set; }
        #endregion

        public DbSet<Tag> Tags { get; set; }

        #region Temperature
        //Temperatures
        public DbSet<Temperature> Temperatures { get; set; }
        public DbSet<TemperatureStatus> TemperatureStatuses { get; set; }
        #endregion

        public DbSet<Note> Notes { get; set; }

        #region Reports
        //Reports
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportFilter> ReportFilters { get; set; }
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<ReportPermission> ReportPermissions { get; set; }
        public DbSet<ReportVersion> ReportVersions { get; set; }
        public DbSet<ReportExecutionLog> ReportExecutionLogs { get; set; }
        #endregion

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());

            //Tables Config
            #region Tables Config

            #region Account
            //Accounts
            modelBuilder.ApplyConfiguration(new AccountConfiguration());
            modelBuilder.ApplyConfiguration(new AccountDetailConfiguration());
            #endregion

            #region Asset
            //Assets
            modelBuilder.ApplyConfiguration(new AssetConfiguration());
            modelBuilder.ApplyConfiguration(new DeviceConfiguration());
            modelBuilder.ApplyConfiguration(new LicenseConfiguration());
            modelBuilder.ApplyConfiguration(new MovementStatusConfiguration());
            modelBuilder.ApplyConfiguration(new TrackingConfiguration());
            //Asset-Equipments
            modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
            modelBuilder.ApplyConfiguration(new EquipmentAttributeConfiguration());
            //Asset-Vehicles
            modelBuilder.ApplyConfiguration(new VehicleInfoConfiguration());
            modelBuilder.ApplyConfiguration(new VINConfiguration());
            #endregion

            //Comment
            modelBuilder.ApplyConfiguration(new CommentConfiguration());

            #region ContactInfo
            //ContactInfo
            modelBuilder.ApplyConfiguration(new ContactInfoConfiguration());
            modelBuilder.ApplyConfiguration(new AddressConfiguration());
            modelBuilder.ApplyConfiguration(new CountryConfiguration());
            modelBuilder.ApplyConfiguration(new EmailConfiguration());
            modelBuilder.ApplyConfiguration(new PhoneConfiguration());
            #endregion

            #region Carrier
            //Carriers
            modelBuilder.ApplyConfiguration(new CarrierConfiguration());
            modelBuilder.ApplyConfiguration(new CarrierStatusConfiguration());
            modelBuilder.ApplyConfiguration(new CarrierContactConfiguration());
            modelBuilder.ApplyConfiguration(new AuthorityConfiguration());
            modelBuilder.ApplyConfiguration(new ModeConfiguration());
            modelBuilder.ApplyConfiguration(new ScacConfiguration());
            modelBuilder.ApplyConfiguration(new CarrierServiceConfiguration());
            #endregion

            #region Customer
            //Customers
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerRoleConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerCustomerRoleConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerStatusConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerContactConfiguration());
            //modelBuilder.ApplyConfiguration(new ContactOwnerConfiguration());
            modelBuilder.ApplyConfiguration(new CommissionConfiguration());
            modelBuilder.ApplyConfiguration(new CommissionUserConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerGroupConfiguration());
            //CustomerCredit
            modelBuilder.ApplyConfiguration(new CustomerCreditApplicationConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerCreditStatusConfiguration());
            modelBuilder.ApplyConfiguration(new CreditSupplierReferenceConfiguration());
            #endregion

            #region Chat
            //Chat
            modelBuilder.ApplyConfiguration(new ChatRoomConfiguration());
            modelBuilder.ApplyConfiguration(new ChatRoomUserConfiguration());
            modelBuilder.ApplyConfiguration(new MessageConfiguration());
            modelBuilder.ApplyConfiguration(new UserConnectionConfiguration());
            #endregion

            #region Document
            //Documents
            modelBuilder.ApplyConfiguration(new DocumentConfiguration());
            modelBuilder.ApplyConfiguration(new DocTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DocumentInstanceConfiguration());
            modelBuilder.ApplyConfiguration(new DocumentTemplateConfiguration());
            #endregion

            #region Factor
            //Factors
            modelBuilder.ApplyConfiguration(new FactorConfiguration());
            modelBuilder.ApplyConfiguration(new FactorStatusConfiguration());
            #endregion

            //Files
            modelBuilder.ApplyConfiguration(new AppFileConfiguration());

            #region Group
            //Groups
            modelBuilder.ApplyConfiguration(new GroupConfiguration());
            modelBuilder.ApplyConfiguration(new UserGroupConfiguration());
            modelBuilder.ApplyConfiguration(new PermissionConfiguration());
            #endregion

            #region Incident
            //Incidents
            modelBuilder.ApplyConfiguration(new IncidentConfiguration());
            modelBuilder.ApplyConfiguration(new IncidentDocumentConfiguration());
            #endregion

            #region Insurance
            //Insurances
            modelBuilder.ApplyConfiguration(new InsuranceConfiguration());
            modelBuilder.ApplyConfiguration(new BusinessClaimConfiguration());
            #endregion

            //Loads
            modelBuilder.ApplyConfiguration(new LoadConfiguration());

            #region Location
            //Locations
            modelBuilder.ApplyConfiguration(new LocationConfiguration());
            modelBuilder.ApplyConfiguration(new LocationInfoConfiguration());
            modelBuilder.ApplyConfiguration(new GpsConfiguration());
            #endregion

            #region Offer
            //Offers
            modelBuilder.ApplyConfiguration(new OfferConfiguration());
            modelBuilder.ApplyConfiguration(new OfferContactConfiguration());
            modelBuilder.ApplyConfiguration(new OfferServiceConfiguration());
            modelBuilder.ApplyConfiguration(new OwnerRequestConfiguration());
            //Offer-Quotes
            modelBuilder.ApplyConfiguration(new QuoteConfiguration());
            modelBuilder.ApplyConfiguration(new ReceiverQuoteConfiguration());
            //Offer-Rejections
            modelBuilder.ApplyConfiguration(new RejectionConfiguration());
            modelBuilder.ApplyConfiguration(new RejectionReasonConfiguration());
            //Offer-Withdrawals
            modelBuilder.ApplyConfiguration(new WithdrawalConfiguration());
            modelBuilder.ApplyConfiguration(new WithdrawalReasonConfiguration());
            #endregion

            #region Order
            //Orders
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new OrderStatusHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new OrderShareConfiguration());
            modelBuilder.ApplyConfiguration(new OrderProductConfiguration());
            modelBuilder.ApplyConfiguration(new OrderCostConfiguration());
            modelBuilder.ApplyConfiguration(new OrderShipmentConfiguration());
            modelBuilder.ApplyConfiguration(new OrderRouteConfiguration());
            modelBuilder.ApplyConfiguration(new OrderDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new ContributorConfiguration());
            //Order-Flexes
            modelBuilder.ApplyConfiguration(new FlexAttributeConfiguration());
            //Order-Audit
            modelBuilder.ApplyConfiguration(new OrderAuditLogConfiguration());
            modelBuilder.ApplyConfiguration(new OrderPhytoCertificateConfiguration());
            #endregion

            #region Payment
            //Payments
            modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentTermConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentMethodConfiguration());
            modelBuilder.ApplyConfiguration(new AllowedCurrencyConfiguration());
            modelBuilder.ApplyConfiguration(new BillingConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
            modelBuilder.ApplyConfiguration(new DeductionConfiguration());
            modelBuilder.ApplyConfiguration(new FeeConfiguration());
            modelBuilder.ApplyConfiguration(new MarginConfiguration());
            modelBuilder.ApplyConfiguration(new ValueConfiguration());
            //Payment-Cost
            modelBuilder.ApplyConfiguration(new CostConfiguration());
            modelBuilder.ApplyConfiguration(new CostLineItemConfiguration());
            #endregion

            #region Product
            //Products
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ProductDetailConfiguration());
            modelBuilder.ApplyConfiguration(new ProductNoteConfiguration());
            modelBuilder.ApplyConfiguration(new ProductStatusConfiguration());
            modelBuilder.ApplyConfiguration(new ProductAttributeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new SpecialConditionConfiguration());
            modelBuilder.ApplyConfiguration(new ShelfLifeConfiguration());
            modelBuilder.ApplyConfiguration(new FreightClassConfiguration());
            //Product-Metrics
            modelBuilder.ApplyConfiguration(new DimensionConfiguration());
            modelBuilder.ApplyConfiguration(new QtyUnitConfiguration());
            modelBuilder.ApplyConfiguration(new QuantityConfiguration());
            modelBuilder.ApplyConfiguration(new UnitConfiguration());
            modelBuilder.ApplyConfiguration(new VolumeConfiguration());
            modelBuilder.ApplyConfiguration(new WeightConfiguration());
            //Product-Inventory
            modelBuilder.ApplyConfiguration(new HoldCodeConfiguration());
            modelBuilder.ApplyConfiguration(new HoldCodeVariantConfiguration());
            modelBuilder.ApplyConfiguration(new VariantConfiguration());
            modelBuilder.ApplyConfiguration(new InventoryDateConfiguration());
            modelBuilder.ApplyConfiguration(new InventoryConfiguration());
            //Product-Packages
            modelBuilder.ApplyConfiguration(new PackageConfiguration());
            modelBuilder.ApplyConfiguration(new ProductPackageConfiguration());
            modelBuilder.ApplyConfiguration(new ProductPickUpLocationConfiguration());
            modelBuilder.ApplyConfiguration(new ProductDeliveryLocationConfiguration());
            modelBuilder.ApplyConfiguration(new PackageValueConfiguration());
            modelBuilder.ApplyConfiguration(new PackageVolumeConfiguration());
            modelBuilder.ApplyConfiguration(new TraceabilityConfiguration());
            #endregion

            #region Shipment
            //Shipments
            modelBuilder.ApplyConfiguration(new ShipmentConfiguration());
            modelBuilder.ApplyConfiguration(new ShipmentAttributeConfiguration());
            modelBuilder.ApplyConfiguration(new DestinationConfiguration());
            modelBuilder.ApplyConfiguration(new HoldConfiguration());
            modelBuilder.ApplyConfiguration(new IntegrationMetadataConfiguration());

            //Junction
            modelBuilder.ApplyConfiguration(new IntegrationMetadataShipmentDateConfiguration());

            modelBuilder.ApplyConfiguration(new LastEtaDetailConfiguration());
            modelBuilder.ApplyConfiguration(new LastFreeDayConfiguration());
            modelBuilder.ApplyConfiguration(new ModeInfoConfiguration());
            modelBuilder.ApplyConfiguration(new OriginConfiguration());
            modelBuilder.ApplyConfiguration(new RunningLateConfiguration());
            modelBuilder.ApplyConfiguration(new SteamShipLineConfiguration());
            modelBuilder.ApplyConfiguration(new TotalSegmentValueConfiguration());
            modelBuilder.ApplyConfiguration(new TransportationConfiguration());
            modelBuilder.ApplyConfiguration(new ShipmentLocationTrackingConfiguration());
            //Shipment-Dates
            modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
            modelBuilder.ApplyConfiguration(new AppointmentAttributeConfiguration());
            modelBuilder.ApplyConfiguration(new AppointmentRangeConfiguration());
            modelBuilder.ApplyConfiguration(new OriginalAppointmentDateConfiguration());
            modelBuilder.ApplyConfiguration(new PlannedAppointmentDateConfiguration());
            modelBuilder.ApplyConfiguration(new PlannedDateConfiguration());
            modelBuilder.ApplyConfiguration(new ShipmentStartDateConfiguration());
            modelBuilder.ApplyConfiguration(new ShipmentEndDateConfiguration());
            //Shipment-Deliveries
            modelBuilder.ApplyConfiguration(new DeliveryConfiguration());
            modelBuilder.ApplyConfiguration(new DeliveryDateConfiguration());
            modelBuilder.ApplyConfiguration(new DeliveryLocationConfiguration());
            //Shipment-Drivers
            modelBuilder.ApplyConfiguration(new DriverConfiguration());
            modelBuilder.ApplyConfiguration(new InvitationConfiguration());
            //Shipment-PickUps
            modelBuilder.ApplyConfiguration(new PickUpConfiguration());
            modelBuilder.ApplyConfiguration(new PickUpDateConfiguration());
            modelBuilder.ApplyConfiguration(new PickUpLocationConfiguration());
            //Shipment-Routes
            modelBuilder.ApplyConfiguration(new FragmentDistanceConfiguration());
            modelBuilder.ApplyConfiguration(new GlobalRouteConfiguration());
            modelBuilder.ApplyConfiguration(new LaneConfiguration());
            modelBuilder.ApplyConfiguration(new RouteConfiguration());
            modelBuilder.ApplyConfiguration(new RouteStepConfiguration());
            modelBuilder.ApplyConfiguration(new StopLevelFragmentDistanceConfiguration());
            modelBuilder.ApplyConfiguration(new RateRangeConfiguration());
            modelBuilder.ApplyConfiguration(new RateRangeTypeConfiguration());
            modelBuilder.ApplyConfiguration(new RoutingSequenceConfiguration());
            modelBuilder.ApplyConfiguration(new RoutingGuideConfiguration());
            //Shipment-Thresholds
            modelBuilder.ApplyConfiguration(new LateThresholdConfiguration());
            modelBuilder.ApplyConfiguration(new ThresholdConfiguration());
            //Shipment-Times
            modelBuilder.ApplyConfiguration(new ExpectedDwellTimeConfiguration());
            modelBuilder.ApplyConfiguration(new LayoverTimeConfiguration());
            #endregion

            //Tag
            modelBuilder.ApplyConfiguration(new TagConfiguration());

            #region Tasks
            //Tasks
            modelBuilder.ApplyConfiguration(new TaskConfiguration());
            modelBuilder.ApplyConfiguration(new TaskFollowerConfiguration());
            #endregion

            #region Temperature
            //Temperatures
            modelBuilder.ApplyConfiguration(new TemperatureConfiguration());
            modelBuilder.ApplyConfiguration(new TemperatureStatusConfiguration());
            #endregion

            //Note
            modelBuilder.ApplyConfiguration(new NoteConfiguration());

            //Vendor
            modelBuilder.Entity<Vendor>()
                .HasOne(v => v.ContactInfo)
                .WithMany()
                .HasForeignKey(v => v.ContactInfoId);

            #region Reports
            //Reports
            modelBuilder.ApplyConfiguration(new ReportConfiguration());
            modelBuilder.ApplyConfiguration(new ReportFilterConfiguration());
            modelBuilder.ApplyConfiguration(new ReportTemplateConfiguration());
            modelBuilder.ApplyConfiguration(new ReportPermissionConfiguration());
            modelBuilder.ApplyConfiguration(new ReportVersionConfiguration());
            modelBuilder.ApplyConfiguration(new ReportExecutionLogConfiguration());
            #endregion

            #endregion

            base.OnModelCreating(modelBuilder);
        }
    }
}