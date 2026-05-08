#region Usings
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BillOfLading.Services;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.BuyerConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CanadianConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.Services;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.Services;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.DeliveryConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.FileJacket.Services;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Invoice.Services;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.Passing.Services;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.ShipperConfirmation.Services;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Builders;
using ProducingAPI.AppFiles.DocumentTemplates.TruckManifest.Services;
using ProducingAPI.AppFiles.Services;
using ProducingAPI.Core.Services.Auth;
using ProducingAPI.Core.Services.Caches.ReportDataSetCache;
using ProducingAPI.Core.Services.Entities.Implementations;
using ProducingAPI.Core.Services.Entities.Implementations.Accounts;
using ProducingAPI.Core.Services.Entities.Implementations.Asset;
using ProducingAPI.Core.Services.Entities.Implementations.Asset.Equipment;
using ProducingAPI.Core.Services.Entities.Implementations.Asset.Vehicles;
using ProducingAPI.Core.Services.Entities.Implementations.Carrier;
using ProducingAPI.Core.Services.Entities.Implementations.ContactInfo;
using ProducingAPI.Core.Services.Entities.Implementations.Customers;
using ProducingAPI.Core.Services.Entities.Implementations.Factors;
using ProducingAPI.Core.Services.Entities.Implementations.Groups;
using ProducingAPI.Core.Services.Entities.Implementations.Incidents;
using ProducingAPI.Core.Services.Entities.Implementations.Insurances;
using ProducingAPI.Core.Services.Entities.Implementations.Locations;
using ProducingAPI.Core.Services.Entities.Implementations.Offers;
using ProducingAPI.Core.Services.Entities.Implementations.Offers.Quotes;
using ProducingAPI.Core.Services.Entities.Implementations.Offers.Rejections;
using ProducingAPI.Core.Services.Entities.Implementations.Offers.Withdrawals;
using ProducingAPI.Core.Services.Entities.Implementations.Orders;
using ProducingAPI.Core.Services.Entities.Implementations.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.Implementations.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Services.Entities.Implementations.Payments;
using ProducingAPI.Core.Services.Entities.Implementations.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Implementations.Products;
using ProducingAPI.Core.Services.Entities.Implementations.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Implementations.Products.Packages;
using ProducingAPI.Core.Services.Entities.Implementations.Reports;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Thresholds;
using ProducingAPI.Core.Services.Entities.Implementations.Shipments.Times;
using ProducingAPI.Core.Services.Entities.Implementations.Tasks;
using ProducingAPI.Core.Services.Entities.Implementations.Temperatures;
using ProducingAPI.Core.Services.Entities.Interfaces;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Interfaces.Factors;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Quotes;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;
using ProducingAPI.Core.Services.Entities.LookUps.Customers;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Core.Services.Entities.ReportsSQLBuilder;
using ProducingAPI.Core.Services.Entities.Services.Implementations;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Carrier;
using ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Counters;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Customers;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Documents;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Locations;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Orders;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Products;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Core.Services.Identity;
using ProducingAPI.Core.Services.QuickBooks;
using ProducingAPI.Core.Services.Mail;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Helpers;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Accounts;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets.Equipment;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets.Vehicles;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Carriers;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Factors;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Incidents;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Insurances;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Locations;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Quotes;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Rejections;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders.Flexes;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments.Costs;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Inventory;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Metrics;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Reports;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Dates;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Drivers;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.IntegrationMetadata;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.PickUps;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Routes;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Times;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Tasks;
using ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Temperatures;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Accounts;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Equipment;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Factors;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Insurances;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Quotes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Rejections;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.Flexes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Drivers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Times;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Accounting;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Accounting;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Accounting;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Carriers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Accounting;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Counters;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Documents;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Locations;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Payments.Costs;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.Dates;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.PickUps;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Counters;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ProducingAPI.Core.Services.GlobalSearch;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Services.Implementations.Payments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Payments;
#endregion

namespace ProducingAPI.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("ProducingAPI"));
            });

            services.AddHttpContextAccessor();
            //services.AddAuthService();
            //services.AddUserService();
            services.AddFileService(configuration);
            services.AddRepositories();
            //services.AddStorageManager(configuration);
            services.AddServices();

            return services;
        }

        public static IServiceCollection AddHttpClientServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<ICurvIdentityService, CurvIdentityService>(client =>
            {
                client.BaseAddress = new Uri(configuration["CurvIdentityApi:BaseUrl"]);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            services.AddHttpClient("QuickBooksClient", client =>
            {
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };

            services.AddSingleton(tokenValidationParameters);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = tokenValidationParameters;
            });

            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            #region Repositories declaration

            #region Accounting
            services.AddScoped<IAccountingNotificationRecipientRepository, AccountingNotificationRecipientRepository>();
            #endregion

            #region Accounts
            //Accounts
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IAccountDetailRepository, AccountDetailRepository>();
            #endregion

            //services.AddScoped<ICarrierRepository, CarrierRepository>();

            #region Assets
            //Assets
            services.AddScoped<IAssetRepository, AssetRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<ILicenseRepository, LicenseRepository>();
            services.AddScoped<IMovementStatusRepository, MovementStatusRepository>();
            services.AddScoped<ITrackingRepository, TrackingRepository>();
            //Asset-Equipment
            services.AddScoped<IEquipmentRepository, EquipmentRepository>();
            services.AddScoped<IEquipmentAttributeRepository, EquipmentAttributeRepository>();
            //Asset-Vehicles
            services.AddScoped<IVehicleInfoRepository, VehicleInfoRepository>();
            services.AddScoped<IVINRepository, VINRepository>();
            services.AddScoped<IMeasurementRepository, MeasurementRepository>();
            services.AddScoped<IMonetaryValueRepository, MonetaryValueRepository>();
            #endregion

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();

            #region Carrier
            //Carrier
            services.AddScoped<ICarrierRepository, CarrierRepository>();
            services.AddScoped<ICarrierStatusRepository, CarrierStatusRepository>();
            services.AddScoped<ICarrierContactRepository, CarrierContactRepository>();
            services.AddScoped<IAuthorityRepository, AuthorityRepository>();
            services.AddScoped<IModeRepository, ModeRepository>();
            services.AddScoped<ICarrierServiceRepository, CarrierServiceRepository>();
            services.AddScoped<ISCACRepository, SCACRepository>();
            #endregion

            #region ContactInfo
            //ContactInfo
            services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            services.AddScoped<IContactOwnerRepository, ContactOwnerRepository>();
            services.AddScoped<IEmailRepository, EmailRepository>();
            services.AddScoped<IPhoneRepository, PhoneRepository>();
            services.AddScoped<IAddressRepository, AddressRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            #endregion

            #region Customer
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerRoleRepository, CustomerRoleRepository>();
            services.AddScoped<ICustomerCustomerRoleRepository, CustomerCustomerRoleRepository>();
            services.AddScoped<ICustomerStatusRepository, CustomerStatusRepository>();
            services.AddScoped<ICommissionRepository, CommissionRepository>();
            services.AddScoped<ICommissionUserRepository, CommissionUserRepository>();
            services.AddScoped<ICustomerContactRepository, CustomerContactRepository>();
            services.AddScoped<ICustomerGroupRepository, CustomerGroupRepository>();

            //Credit
            services.AddScoped<ICustomerCreditApplicationRepository, CustomerCreditApplicationRepository>();
            services.AddScoped<ICustomerCreditStatusRepository, CustomerCreditStatusRepository>();
            services.AddScoped<ICreditSupplierReferenceRepository, CreditSupplierReferenceRepository>();
            #endregion

            //Counter
            services.AddScoped<ICounterRepository, CounterRepository>();

            #region Documents
            //Documents
            services.AddScoped<IDocTypeRepository, DocTypeRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IDocumentInstanceRepository, DocumentInstanceRepository>();
            services.AddScoped<IDocumentTemplateRepository, DocumentTemplateRepository>();
            #endregion

            #region Groups
            //Groups
            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IUserGroupRepository, UserGroupRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            #endregion

            #region Factors
            //Factors
            services.AddScoped<IFactorRepository, FactorRepository>();
            services.AddScoped<IFactorStatusRepository, FactorStatusRepository>();
            #endregion

            //Note
            services.AddScoped<INoteRepository, NoteRepository>();

            #region Incidents
            services.AddScoped<IIncidentRepository, IncidentRepository>();
            services.AddScoped<IIncidentDocumentRepository, IncidentDocumentRepository>();
            services.AddScoped<IReasonRepository, ReasonRepository>();
            #endregion

            #region Insurances
            //Insurances
            services.AddScoped<IInsuranceRepository, InsuranceRepository>();
            services.AddScoped<IBusinessClaimRepository, BusinessClaimRepository>();
            #endregion

            services.AddScoped<ILoadRepository, LoadRepository>();

            #region Locations
            //Locations
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<ILocationInfoRepository, LocationInfoRepository>();
            services.AddScoped<IGPSRepository, GPSRepository>();
            #endregion

            #region Offers
            //Offers
            services.AddScoped<IOfferRepository, OfferRepository>();
            services.AddScoped<IOfferContactRepository, OfferContactRepository>();
            services.AddScoped<IOfferServiceRepository, OfferServiceRepository>();
            services.AddScoped<IOwnerRequestRepository, OwnerRequestRepository>();
            services.AddScoped<IQuoteRepository, QuoteRepository>();
            services.AddScoped<IReceiverQuoteRepository, ReceiverQuoteRepository>();
            services.AddScoped<IRejectionRepository, RejectionRepository>();
            services.AddScoped<IRejectionReasonRepository, RejectionReasonRepository>();
            services.AddScoped<IWithdrawalRepository, WithdrawalRepository>();
            services.AddScoped<IWithdrawalReasonRepository, WithdrawalReasonRepository>();
            #endregion

            #region Orders
            //Order
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
            services.AddScoped<IOrderProductRepository, OrderProductRepository>();
            services.AddScoped<IOrderShareRepository, OrderShareRepository>();
            services.AddScoped<IOrderCostRepository, OrderCostRepository>();
            services.AddScoped<IOrderRouteRepository, OrderRouteRepository>();
            services.AddScoped<IOrderDocumentRepository, OrderDocumentRepository>();
            services.AddScoped<IOrderShipmentRepository, OrderShipmentRepository>();
            services.AddScoped<IOrderTypeRepository, OrderTypeRepository>();
            services.AddScoped<IOrderStatusRepository, OrderStatusRepository>();
            services.AddScoped<IContributorRepository, ContributorRepository>();
            services.AddScoped<IDirectionRepository, DirectionRepository>();
            //Order-Flexes
            services.AddScoped<IFlexAttributeRepository, FlexAttributeRepository>();
            services.AddScoped<IFieldRepository, FieldRepository>();
            //Order-LtlShipmentServiceWrapper
            services.AddScoped<ILtlShipmentServiceWrapperRepository, LtlShipmentServiceWrapperRepository>();
            //Order-Audit
            services.AddScoped<IOrderAuditLogRepository, OrderAuditLogRepository>();
            services.AddScoped<IOrderPhytoCertificateRepository, OrderPhytoCertificateRepository>();
            #endregion

            #region Payments
            //Payment
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IPaymentStatusRepository, PaymentStatusRepository>();
            services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
            services.AddScoped<IPaymentTermRepository, PaymentTermRepository>();
            services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            services.AddScoped<IAllowedCurrencyRepository, AllowedCurrencyRepository>();
            services.AddScoped<IBillingRepository, BillingRepository>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<IDeductionRepository, DeductionRepository>();
            services.AddScoped<IFeeRepository, FeeRepository>();
            services.AddScoped<IMarginRepository, MarginRepository>();
            services.AddScoped<IValueRepository, ValueRepository>();
            //Payment-Cost
            services.AddScoped<ICostRepository, CostRepository>();
            services.AddScoped<ICostLineItemRepository, CostLineItemRepository>();
            #endregion

            #region Products
            //Products
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IAttributeRepository, AttributeRepository>();
            services.AddScoped<IFreightClassRepository, FreightClassRepository>();
            services.AddScoped<IProductAttributeRepository, ProductAttributeRepository>();
            services.AddScoped<IProductDocumentRepository, ProductDocumentRepository>();
            services.AddScoped<IProductDetailRepository, ProductDetailRepository>();
            services.AddScoped<IProductNoteRepository, ProductNoteRepository>();
            services.AddScoped<IProductStatusRepository, ProductStatusRepository>();
            services.AddScoped<IShelfLifeRepository, ShelfLifeRepository>();
            services.AddScoped<ISpecialConditionRepository, SpecialConditionRepository>();

            //Product-Inventory
            services.AddScoped<IInventoryRepository, InventoryRepository>();
            services.AddScoped<IInventoryDateRepository, InventoryDateRepository>();
            services.AddScoped<IHoldCodeRepository, HoldCodeRepository>();
            services.AddScoped<IHoldCodeVariantRepository, HoldCodeVariantRepository>();
            services.AddScoped<IVariantRepository, VariantRepository>();

            //Product-Packages
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IProductPackageRepository, ProductPackageRepository>();
            services.AddScoped<IPackageValueRepository, PackageValueRepository>();
            services.AddScoped<IPackageVolumeRepository, PackageVolumeRepository>();
            services.AddScoped<ITraceabilityRepository, TraceabilityRepository>();
            services.AddScoped<IProductPickUpLocationRepository, ProductPickUpLocationRepository>();
            services.AddScoped<IProductDeliveryLocationRepository, ProductDeliveryLocationRepository>();

            //Products-Metrics
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IWeightRepository, WeightRepository>();
            services.AddScoped<IQuantityRepository, QuantityRepository>();
            services.AddScoped<IQtyUnitRepository, QtyUnitRepository>();
            services.AddScoped<IDimensionRepository, DimensionRepository>();
            services.AddScoped<IVolumeRepository, VolumeRepository>();
            #endregion

            #region Shipments
            //Shipments
            services.AddScoped<IShipmentRepository, ShipmentRepository>();
            services.AddScoped<IShipmentStatusRepository, ShipmentStatusRepository>();

            services.AddScoped<ISteamShipLineRepository, SteamShipLineRepository>();
            services.AddScoped<ITotalSegmentValueRepository, TotalSegmentValueRepository>();

            services.AddScoped<IDestinationRepository, DestinationRepository>();
            services.AddScoped<IHoldRepository, HoldRepository>();

            services.AddScoped<IShipmentLocationTrackingRepository, ShipmentLocationTrackingRepository>();
            services.AddScoped<ITransportationRepository, TransportationRepository>();

            //IntegrationMetadataShipmentDate Junction
            services.AddScoped<IIntegrationMetadataRepository, IntegrationMetadataRepository>();
            services.AddScoped<IIntegrationMetadataShipmentDateRepository, IntegrationMetadataShipmentDateRepository>();

            services.AddScoped<ILastEtaDetailRepository, LastEtaDetailRepository>();
            services.AddScoped<ILastFreeDayRepository, LastFreeDayRepository>();
            services.AddScoped<IModeInfoRepository, ModeInfoRepository>();

            services.AddScoped<IOriginRepository, OriginRepository>();
            services.AddScoped<IRunningLateRepository, RunningLateRepository>();

            //Shipment-Dates
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IAppointmentAttributeRepository, AppointmentAttributeRepository>();
            services.AddScoped<IAppointmentRangeRepository, AppointmentRangeRepository>();
            services.AddScoped<IAppointmentServiceRepository, AppointmentServiceRepository>();
            services.AddScoped<IOriginalAppointmentDateRepository, OriginalAppointmentDateRepository>();
            services.AddScoped<IPlannedAppointmentDateRepository, PlannedAppointmentDateRepository>();
            services.AddScoped<IPlannedDateRepository, PlannedDateRepository>();
            services.AddScoped<IShipmentStartDateRepository, ShipmentStartDateRepository>();
            services.AddScoped<IShipmentEndDateRepository, ShipmentEndDateRepository>();

            //Shipment-Deliveries
            services.AddScoped<IDeliveryRepository, DeliveryRepository>();
            services.AddScoped<IDeliveryDateRepository, DeliveryDateRepository>();
            services.AddScoped<IDeliveryLocationRepository, DeliveryLocationRepository>();

            //Shipment-Drivers
            services.AddScoped<IDriverRepository, DriverRepository>();
            services.AddScoped<IInvitationRepository, InvitationRepository>();

            //Shipment-PickUps
            services.AddScoped<IPickUpRepository, PickUpRepository>();
            services.AddScoped<IPickUpDateRepository, PickUpDateRepository>();
            services.AddScoped<IPickUpLocationRepository, PickUpLocationRepository>();

            //Shipment-Routes
            services.AddScoped<IFragmentDistanceRepository, FragmentDistanceRepository>();
            services.AddScoped<IGlobalRouteRepository, GlobalRouteRepository>();
            services.AddScoped<ILaneRepository, LaneRepository>();
            services.AddScoped<IRouteRepository, RouteRepository>();
            services.AddScoped<IRouteStepRepository, RouteStepRepository>();
            services.AddScoped<IStopLevelFragmentDistanceRepository, StopLevelFragmentDistanceRepository>();
            services.AddScoped<IRateRangeRepository, RateRangeRepository>();
            services.AddScoped<IRateRangeTypeRepository, RateRangeTypeRepository>();
            services.AddScoped<IRoutingGuideRepository, RoutingGuideRepository>();
            services.AddScoped<IRoutingSequenceRepository, RoutingSequenceRepository>();
            services.AddScoped<IRoutingStatusRepository, RoutingStatusRepository>();

            //Shipment-Thresholds
            services.AddScoped<IThresholdRepository, ThresholdRepository>();
            services.AddScoped<ILateThresholdRepository, LateThresholdRepository>();

            //Shipment-Times
            services.AddScoped<IExpectedDwellTimeRepository, ExpectedDwellTimeRepository>();
            services.AddScoped<ILayoverTimeRepository, LayoverTimeRepository>();
            #endregion

            services.AddScoped<ITagRepository, TagRepository>();

            #region Tasks
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<ITaskFollowerRepository, TaskFollowerRepository>();
            services.AddScoped<ILinkRepository, LinkRepository>();
            services.AddScoped<IReminderRepository, ReminderRepository>();
            #endregion

            #region Temperatures
            //Temperatures
            services.AddScoped<ITemperatureRepository, TemperatureRepository>();
            services.AddScoped<ITemperatureStatusRepository, TemperatureStatusRepository>();
            #endregion

            services.AddScoped<IVendorRepository, VendorRepository>();

            services.AddScoped<IUserRepository, UserRepository>();

            #region Reports
            //Reports
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IReportFilterRepository, ReportFilterRepository>();
            services.AddScoped<IReportPermissionRepository, ReportPermissionRepository>();
            services.AddScoped<IReportTemplateRepository, ReportTemplateRepository>();
            services.AddScoped<IReportVersionRepository, ReportVersionRepository>();
            #endregion

            #endregion

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            //Helpers
            services.AddScoped<CostHelper>();
            services.AddScoped<PaymentHelper>();
            services.AddScoped<InvoiceHelper>();

            //LookUps
            services.AddScoped<ICustomerRoleLookUpService, CustomerRoleLookUpService>();
            services.AddScoped<IOrderLookupService, OrderLookupService>();

            //System
            services.AddScoped<IAuthManager, AuthManager>();
            services.AddScoped<IGlobalSearchService, GlobalSearchService>();
            services.AddScoped<IMailService, MailService>();
            //services.AddScoped<IAuthService, AuthService>();
            //services.AddScoped<IEmailService, EmailService>();
            //services.AddSingleton<JwtSecurityTokenHandler>(); //Was Singleton previous form.

            services.AddSingleton<JwtSecurityTokenHandler>();
            services.AddScoped<ICurvIdentityService, CurvIdentityService>();

            //Reports Cache Service (Singleton)
            services.AddSingleton<IReportDataSetCache, ReportDataSetCache>();

            //QuickBooks
            services.AddScoped<IQuickBooksService, QuickBooksService>();

            //Report Execution Service
            services.AddScoped<IReportExecutionService, ReportExecutionService>();

            //Helper
            services.AddScoped<IQuestPdfService, QuestPdfService>();

            //Validators
            services.AddScoped<IEntityOwnershipValidator, EntityOwnershipValidator>();

            //Accounting
            services.AddScoped<IAccountingService, AccountingService>();
            services.AddScoped<IAccountingNotificationRecipientService, AccountingNotificationRecipientService>();
            services.AddScoped<IFileJacketNotificationService, FileJacketNotificationService>();

            #region Document Generation Services
            //Document Generation Services
            services.AddScoped<IInvoiceDocumentService, InvoiceDocumentService>();
            services.AddScoped<IBillOfLadingDocumentService, BillOfLadingDocumentService>();
            services.AddScoped<IPassingDocumentService, PassingDocumentService>();
            services.AddScoped<IShipperConfirmationDocumentService, ShipperConfirmationDocumentService>();
            services.AddScoped<ITruckManifestDocumentService, TruckManifestDocumentService>();
            services.AddScoped<IBuyerConfirmationDocumentService, BuyerConfirmationDocumentService>();
            services.AddScoped<IDeliveryConfirmationDocumentService, DeliveryConfirmationDocumentService>();
            services.AddScoped<ICanadianConfirmationDocumentService, CanadianConfirmationDocumentService>();
            services.AddScoped<IFileJacketDocumentService, FileJacketDocumentService>();

            //CustomerCredit
            services.AddScoped<ICustomerCreditApplicationDocumentService, CustomerCreditApplicationDocumentService>();
            services.AddScoped<ICustomerCreditAchDocumentService, CustomerCreditAchDocumentService>();
            #endregion

            #region Document Generation Builders
            //Document Generation Builders
            services.AddScoped<IInvoiceDataBuilder, InvoiceDataBuilder>();
            services.AddScoped<IBillOfLadingDataBuilder, BillOfLadingDataBuilder>();
            services.AddScoped<IPassingDocumentDataBuilder, PassingDocumentDataBuilder>();
            services.AddScoped<IShipperConfirmationDataBuilder, ShipperConfirmationDataBuilder>();
            services.AddScoped<ITruckManifestDataBuilder, TruckManifestDataBuilder>();
            services.AddScoped<IBuyerConfirmationDataBuilder, BuyerConfirmationDataBuilder>();
            services.AddScoped<IDeliveryConfirmationDataBuilder, DeliveryConfirmationDataBuilder>();
            services.AddScoped<ICanadianConfirmationDataBuilder, CanadianConfirmationDataBuilder>();
            services.AddScoped<IFileJacketDataBuilder, FileJacketDataBuilder>();

            //CustomerCredit
            services.AddScoped<ICustomerCreditApplicationBuilder, CustomerCreditApplicationBuilder>();
            services.AddScoped<ICustomerCreditAchBuilder, CustomerCreditAchBuilder>();
            #endregion

            #region Services declaration
            //Entity Services
            #region Accounts
            //Accounts
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IAccountDetailService, AccountDetailService>();
            #endregion

            #region Assets
            //Assets
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<ILicenseService, LicenseService>();
            services.AddScoped<IMovementStatusService, MovementStatusService>();
            services.AddScoped<ITrackingService, TrackingService>();
            //Asset-Equipment
            services.AddScoped<IEquipmentService, EquipmentService>();
            services.AddScoped<IEquipmentAttributeService, EquipmentAttributeService>();
            //Asset-Vehicles
            services.AddScoped<IVehicleInfoService, VehicleInfoService>();
            services.AddScoped<IVINService, VINService>();
            services.AddScoped<IMeasurementService, MeasurementService>();
            services.AddScoped<IMonetaryValueService, MonetaryValueService>();
            #endregion

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICommentService, CommentService>();

            #region Carrier
            //Carrier
            services.AddScoped<ICarrierService, CarrierService>();
            services.AddScoped<ICarrierStatusService, CarrierStatusService>();
            services.AddScoped<ICarrierContactService, CarrierContactService>();
            services.AddScoped<IAuthorityService, AuthorityService>();
            services.AddScoped<IModeService, ModeService>();
            services.AddScoped<ICarrierServiceService, CarrierServiceService>();
            services.AddScoped<ISCACService, SCACService>();
            #endregion

            #region ContactInfo
            //ContactInfo
            services.AddScoped<IContactInfoService, ContactInfoService>();
            services.AddScoped<IContactOwnerService, ContactOwnerService>();
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPhoneService, PhoneService>();
            services.AddScoped<ICountryService, CountryService>();
            #endregion

            #region Customer
            //Customer
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICustomerRoleService, CustomerRoleService>();
            services.AddScoped<ICustomerCustomerRoleService, CustomerCustomerRoleService>();
            services.AddScoped<ICustomerStatusService, CustomerStatusService>();
            services.AddScoped<ICommissionService, CommissionService>();
            services.AddScoped<ICommissionUserService, CommissionUserService>();
            services.AddScoped<ICustomerContactService, CustomerContactService>();
            services.AddScoped<ICustomerGroupService, CustomerGroupService>();

            //Credit
            services.AddScoped<ICustomerCreditApplicationService, CustomerCreditApplicationService>();
            services.AddScoped<ICustomerCreditStatusService, CustomerCreditStatusService>();
            services.AddScoped<ICreditSupplierReferenceService, CreditSupplierReferenceService>();
            #endregion

            //Counter
            services.AddScoped<ICounterService, CounterService>();

            #region Documents
            //Document
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IDocTypeService, DocTypeService>();
            services.AddScoped<IDocumentInstanceService, DocumentInstanceService>();
            services.AddScoped<IDocumentTemplateService, DocumentTemplateService>();
            #endregion

            #region Groups
            //Groups
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IUserGroupService, UserGroupService>();
            services.AddScoped<IPermissionService, PermissionService>();
            #endregion

            #region Factors
            //Factors
            services.AddScoped<IFactorService, FactorService>();
            services.AddScoped<IFactorStatusService, FactorStatusService>();
            #endregion

            #region Incidents
            services.AddScoped<IIncidentService, IncidentService>();
            services.AddScoped<IIncidentDocumentService, IncidentDocumentService>();
            services.AddScoped<IReasonService, ReasonService>();
            #endregion

            #region Insurances
            //Insurances
            services.AddScoped<IInsuranceService, InsuranceService>();
            services.AddScoped<IBusinessClaimService, BusinessClaimService>();
            #endregion

            //Load
            services.AddScoped<ILoadService, LoadService>();

            #region Locations
            //Locations
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<ILocationInfoService, LocationInfoService>();
            services.AddScoped<IGPSService, GPSService>();
            #endregion

            #region Products
            //Products
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IAttributeService, AttributeService>();
            services.AddScoped<IFreightClassService, FreightClassService>();
            services.AddScoped<IProductAttributeService, ProductAttributeService>();
            services.AddScoped<IProductDocumentService, ProductDocumentService>();
            services.AddScoped<IProductDetailService, ProductDetailService>();
            services.AddScoped<IProductNoteService, ProductNoteService>();
            services.AddScoped<IProductStatusService, ProductStatusService>();
            services.AddScoped<IShelfLifeService, ShelfLifeService>();
            services.AddScoped<ISpecialConditionService, SpecialConditionService>();

            //Product-Inventory
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IInventoryDateService, InventoryDateService>();
            services.AddScoped<IHoldCodeService, HoldCodeService>();
            services.AddScoped<IHoldCodeVariantService, HoldCodeVariantService>();
            services.AddScoped<IVariantService, VariantService>();

            //Product-Packages
            services.AddScoped<IPackageService, PackageService>();
            services.AddScoped<IProductPackageService, ProductPackageService>();
            services.AddScoped<IPackageValueService, PackageValueService>();
            services.AddScoped<IPackageVolumeService, PackageVolumeService>();
            services.AddScoped<ITraceabilityService, TraceabilityService>();
            services.AddScoped<IProductPickUpLocationService, ProductPickUpLocationService>();
            services.AddScoped<IProductDeliveryLocationService, ProductDeliveryLocationService>();

            //Product-Metrics
            services.AddScoped<IUnitService, UnitService>();
            services.AddScoped<IWeightService, WeightService>();
            services.AddScoped<IQuantityService, QuantityService>();
            services.AddScoped<IQtyUnitService, QtyUnitService>();
            services.AddScoped<IDimensionService, DimensionService>();
            services.AddScoped<IVolumeService, VolumeService>();
            #endregion

            #region Payments
            //Payment
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IPaymentStatusService, PaymentStatusService>();
            services.AddScoped<IPaymentMethodService, PaymentMethodService>();
            services.AddScoped<IPaymentTermService, PaymentTermService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IAllowedCurrencyService, AllowedCurrencyService>();
            services.AddScoped<IBillingService, BillingService>();
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<IDeductionService, DeductionService>();
            services.AddScoped<IFeeService, FeeService>();
            services.AddScoped<IMarginService, MarginService>();
            services.AddScoped<IValueService, ValueService>();
            //Payment-Cost
            services.AddScoped<ICostService, CostService>();
            services.AddScoped<ICostLineItemService, CostLineItemService>();
            #endregion

            #region Shipments
            //Shipments
            services.AddScoped<IShipmentService, ShipmentService>();
            services.AddScoped<IShipmentStatusService, ShipmentStatusService>();

            services.AddScoped<ISteamShipLineService, SteamShipLineService>();
            services.AddScoped<ITotalSegmentValueService, TotalSegmentValueService>();

            services.AddScoped<IDestinationService, DestinationService>();
            services.AddScoped<IHoldService, HoldService>();

            services.AddScoped<IShipmentLocationTrackingService, ShipmentLocationTrackingService>();
            services.AddScoped<ITransportationService, TransportationService>();

            services.AddScoped<ILastEtaDetailService, LastEtaDetailService>();
            services.AddScoped<ILastFreeDayService, LastFreeDayService>();
            services.AddScoped<IModeInfoService, ModeInfoService>();

            //IntegrationMetadataShipmentDate Junction
            services.AddScoped<IIntegrationMetadataService, IntegrationMetadataService>();
            services.AddScoped<IIntegrationMetadataShipmentDateService, IntegrationMetadataShipmentDateService>();

            services.AddScoped<IOriginService, OriginService>();
            services.AddScoped<IRunningLateService, RunningLateService>();

            //Shipment-Dates
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IAppointmentAttributeService, AppointmentAttributeService>();
            services.AddScoped<IAppointmentRangeService, AppointmentRangeService>();
            services.AddScoped<IAppointmentServiceService, AppointmentServiceService>();
            services.AddScoped<IOriginalAppointmentDateService, OriginalAppointmentDateService>();
            services.AddScoped<IPlannedAppointmentDateService, PlannedAppointmentDateService>();
            services.AddScoped<IPlannedDateService, PlannedDateService>();
            services.AddScoped<IShipmentStartDateService, ShipmentStartDateService>();
            services.AddScoped<IShipmentEndDateService, ShipmentEndDateService>();

            //Shipment-Deliveries
            services.AddScoped<IDeliveryService, DeliveryService>();
            services.AddScoped<IDeliveryDateService, DeliveryDateService>();
            services.AddScoped<IDeliveryLocationService, DeliveryLocationService>();

            //Shipment-Drivers
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<IInvitationService, InvitationService>();

            //Shipment-PickUps
            services.AddScoped<IPickUpService, PickUpService>();
            services.AddScoped<IPickUpDateService, PickUpDateService>();
            services.AddScoped<IPickUpLocationService, PickUpLocationService>();

            //Shipment-Routes
            services.AddScoped<IFragmentDistanceService, FragmentDistanceService>();
            services.AddScoped<IGlobalRouteService, GlobalRouteService>();
            services.AddScoped<ILaneService, LaneService>();
            services.AddScoped<IRouteService, RouteService>();
            services.AddScoped<IRouteStepService, RouteStepService>();
            services.AddScoped<IStopLevelFragmentDistanceService, StopLevelFragmentDistanceService>();
            services.AddScoped<IRateRangeService, RateRangeService>();
            services.AddScoped<IRateRangeTypeService, RateRangeTypeService>();
            services.AddScoped<IRoutingGuideService, RoutingGuideService>();
            services.AddScoped<IRoutingSequenceService, RoutingSequenceService>();
            services.AddScoped<IRoutingStatusService, RoutingStatusService>();

            //Shipment-Thresholds
            services.AddScoped<IThresholdService, ThresholdService>();
            services.AddScoped<ILateThresholdService, LateThresholdService>();

            //Shipment-Times
            services.AddScoped<IExpectedDwellTimeService, ExpectedDwellTimeService>();
            services.AddScoped<ILayoverTimeService, LayoverTimeService>();
            #endregion

            #region Offers
            //Offers
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IOfferContactService, OfferContactService>();
            services.AddScoped<IOfferServiceService, OfferServiceService>();
            services.AddScoped<IOwnerRequestService, OwnerRequestService>();
            services.AddScoped<IQuoteService, QuoteService>();
            services.AddScoped<IReceiverQuoteService, ReceiverQuoteService>();
            services.AddScoped<IRejectionService, RejectionService>();
            services.AddScoped<IRejectionReasonService, RejectionReasonService>();
            services.AddScoped<IWithdrawalService, WithdrawalService>();
            services.AddScoped<IWithdrawalReasonService, WithdrawalReasonService>();
            #endregion

            #region Orders
            //Order
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderShareService, OrderShareService>();
            services.AddScoped<IOrderStatusHistoryService, OrderStatusHistoryService>();
            services.AddScoped<IOrderProductService, OrderProductService>();
            services.AddScoped<IOrderCostService, OrderCostService>();
            services.AddScoped<IOrderRouteService, OrderRouteService>();
            services.AddScoped<IOrderDocumentService, OrderDocumentService>();
            services.AddScoped<IOrderShipmentService, OrderShipmentService>();
            services.AddScoped<IOrderTypeService, OrderTypeService>();
            services.AddScoped<IOrderStatusService, OrderStatusService>();
            services.AddScoped<IContributorService, ContributorService>();
            services.AddScoped<IDirectionService, DirectionService>();
            //Order-Flexes
            services.AddScoped<IFlexAttributeService, FlexAttributeService>();
            services.AddScoped<IFieldService, FieldService>();
            //Order-LtlShipmentServiceWrapper
            services.AddScoped<ILtlShipmentServiceWrapperService, LtlShipmentServiceWrapperService>();
            //Order-Audit
            services.AddScoped<IOrderAuditLogService, OrderAuditLogService>();
            services.AddScoped<IOrderPhytoCertificateService, OrderPhytoCertificateService>();
            #endregion

            services.AddScoped<ITagService, TagService>();

            #region Tasks
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<ITaskFollowerService, TaskFollowerService>();
            services.AddScoped<ILinkService, LinkService>();
            services.AddScoped<IReminderService, ReminderService>();
            #endregion

            #region Temperatures
            //Temperatures
            services.AddScoped<ITemperatureService, TemperatureService>();
            services.AddScoped<ITemperatureStatusService, TemperatureStatusService>();
            #endregion

            services.AddScoped<INoteService, NoteService>();

            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IVendorService, VendorService>();

            #region Reports
            //Reports
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IReportFilterService, ReportFilterService>();
            services.AddScoped<IReportPermissionService, ReportPermissionService>();
            services.AddScoped<IReportTemplateService, ReportTemplateService>();
            services.AddScoped<IReportVersionService, ReportVersionService>();
            #endregion

            #endregion

            return services;
        }

        public static IServiceCollection AddFileService(this IServiceCollection services, IConfiguration configuration)
        {
            var basePath = configuration["FileStorage:StoragePath"];

            if (string.IsNullOrEmpty(basePath))
                throw new ArgumentException("The base storage path is not configured in FileStorage:StoragePath.");

            if (!Directory.Exists(basePath))
                try
                {
                    Directory.CreateDirectory(basePath);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to create the base storage directory at '{basePath}'. Ensure the application has the necessary permissions.", ex);
                }

            services.AddScoped<IFileService>(provider =>
            {
                var dbContext = provider.GetRequiredService<ApplicationDbContext>();
                return new FileService(basePath, dbContext);
            });

            return services;
        }

        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }

        public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins = configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", builder =>
                {
                    builder.WithOrigins(allowedOrigins)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });

            return services;
        }
    }
}