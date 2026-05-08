export interface TableSchema {
    name: string;
    displayName: string;
    columns: {
        name: string;
        type: string; // e.g. "int", "nvarchar", "datetime"
        displayName?: string; // optional, for friendly labels
    }[];
    joins?: {
        table: string;
        on: string;
        type?: 'INNER' | 'LEFT';
        hint?: string;
    }[];
    computed?: {
        name: string;
        expression: string;
        description?: string;
    }[];
}

//NOTE: Continuously update tables and columns!!!
export const TABLE_SCHEMAS: TableSchema[] = [
    //Users
    {
        name: 'Users',
        displayName: 'Users',
        columns: [
            { name: "UserId", type: "nvarchar" },
            { name: "FirstName", type: "nvarchar" },
            { name: "LastName", type: "nvarchar" },
            { name: "Title", type: "nvarchar" },
            { name: "Email", type: "nvarchar" },
            { name: "Roles", type: "nvarchar" },
            { name: "ContactInfoId", type: "int" }
        ],
        joins: [
            {
                table: 'ContactInfos',
                type: 'LEFT',
                on: 'Users.ContactInfoId = ContactInfos.ContactInfoId',
                hint: 'Attach contact information to the user'
            }
        ],
        computed: [
            {
                name: 'FullName',
                expression: "CONCAT(Users.FirstName, ' ', Users.LastName)",
                description: 'Combined user full name'
            }
        ]
    },
    //Orders
    {
        name: 'Orders',
        displayName: 'Orders',
        columns: [
            { name: "OrderId", type: "int" },
            { name: "CustomId", type: "nvarchar" },
            { name: "IsParentOrder", type: "bit" },
            { name: "ParentOrderId", type: "int" },
            { name: "OrderTypeId", type: "int" },
            { name: "OrderStatusId", type: "int" },
            { name: "Phase", type: "nvarchar" },
            { name: "CreatedById", type: "nvarchar" },
            { name: "CreatedDate", type: "datetime2" },
            { name: "UpdatedById", type: "nvarchar" },
            { name: "LastUpdatedOn", type: "datetime2" },
            { name: "CustomerId", type: "int" },
            { name: "CarrierId", type: "int" },
            { name: "InvoiceDate", type: "datetime2" },
            { name: "PaymentDate", type: "datetime2" },
            { name: "VendorId", type: "int" }
        ],
        joins: [
            {
                table: 'Customers',
                type: 'INNER',
                on: 'Orders.CustomerId = Customers.CustomerId',
                hint: 'Include customer details for each order'
            },
            {
                table: 'Carriers',
                type: 'LEFT',
                on: 'Orders.CarrierId = Carriers.CarrierId',
                hint: 'Attach carrier information for the shipment'
            },
            {
                table: 'Vendors',
                type: 'LEFT',
                on: 'Orders.VendorId = Vendors.VendorId',
                hint: 'Include vendor (supplier) information for each order'
            },
            {
                table: 'OrderTypes',
                type: 'LEFT',
                on: 'Orders.OrderTypeId = OrderTypes.OrderTypeId',
                hint: 'Include order type name'
            },
            {
                table: 'OrderStatuses',
                type: 'LEFT',
                on: 'Orders.OrderStatusId = OrderStatuses.OrderStatusId',
                hint: 'Include order status name'
            },
            {
                table: 'Users',
                type: 'LEFT',
                on: 'Orders.CreatedById = Users.UserId',
                hint: 'Show which user created the order'
            }
            // ,
            // {
            //     target: 'Invoices',
            //     on: 'Orders.OrderId = Invoices.OrderId'
            // },
        ],
        computed: [
            {
                name: 'OrderAgeDays',
                expression: 'DATEDIFF(day, Orders.CreatedDate, GETDATE())',
                description: 'Days since order creation'
            },
            {
                name: 'IsPaid',
                expression: 'CASE WHEN Orders.PaymentDate IS NOT NULL THEN 1 ELSE 0 END',
                description: 'Indicates if order has been paid'
            }
        ]
    },
    //OrderTypes
    {
        name: 'OrderTypes',
        displayName: 'Order Types',
        columns: [
            { name: 'OrderTypeId', type: 'int' },
            { name: 'Name', type: 'nvarchar' }
        ]
    },
    //OrderStatuses
    {
        name: 'OrderStatuses',
        displayName: 'Order Statuses',
        columns: [
            { name: 'OrderStatusId', type: 'int' },
            { name: 'Name', type: 'nvarchar' }
        ]
    },
    //Invoices
    {
        name: 'Invoices',
        displayName: 'Invoices',
        columns: [
            { name: "InvoiceId", type: "int" },
            { name: "Status", type: "nvarchar" },
            { name: "InvoiceNumber", type: "nvarchar" },
            { name: "Amount", type: "decimal" },
            { name: "DeductionAmount", type: "decimal" },
            { name: "OrderId", type: "int" },
            { name: "SalesCostWeight", type: "decimal" },
            { name: "GrossNetPallet", type: "decimal" },
            { name: "MarginProfitCartons", type: "decimal" },
            { name: "InvoiceDate", type: "datetime2" },
            { name: "DueDate", type: "datetime2" },
            { name: "IsFullyPaid", type: "bit" }
        ],
        joins: [
            {
                table: 'Orders',
                type: 'INNER',
                on: 'Invoices.OrderId = Orders.OrderId',
                hint: 'Attach the order that generated the invoice'
            },
            {
                table: 'Customers',
                type: 'LEFT',
                on: 'Orders.CustomerId = Customers.CustomerId',
                hint: 'Include the customer who received this invoice'
            }
        ],
        computed: [
            {
                name: 'NetProfit',
                expression: '(Invoices.Amount - Invoices.DeductionAmount)',
                description: 'Net profit from the invoice'
            },
            {
                name: 'Overdue',
                expression: 'CASE WHEN Invoices.IsFullyPaid = 0 AND Invoices.DueDate < GETDATE() THEN 1 ELSE 0 END',
                description: 'Indicates if invoice is overdue'
            }
        ]
    },
    //Customers
    {
        name: 'Customers',
        displayName: 'Customers',
        columns: [
            { name: "CustomerId", type: "int" },
            { name: "Name", type: "nvarchar" },
            { name: "TaxId", type: "nvarchar" },
            { name: "CustomerStatusId", type: "int" },
            { name: "PaysUnloading", type: "bit" },
            { name: "AutoInvoice", type: "bit" },
            { name: "InvoiceWithoutDocument", type: "bit" },
            { name: "SpecialInstructions", type: "nvarchar" }
        ],
        joins: [
            {
                table: 'CustomerStatuses',
                type: 'LEFT',
                on: 'Customers.CustomerStatusId = CustomerStatuses.CustomerStatusId',
                hint: 'Include the customer’s status name or notes'
            },
            {
                table: 'Orders',
                type: 'LEFT',
                on: 'Customers.CustomerId = Orders.CustomerId',
                hint: 'Show all orders related to this customer'
            }
        ]
    },
    //CustomerStatuses
    {
        name: 'CustomerStatuses',
        displayName: 'Customer Statuses',
        columns: [
            { name: 'CustomerStatusId', type: 'int' },
            { name: 'StatusName', type: 'nvarchar' },
            { name: 'Notes', type: 'nvarchar' }
        ]
    },
    //Commissions
    {
        name: 'Commissions',
        displayName: 'Commissions',
        columns: [
            { name: "CommissionId", type: "int" },
            { name: "CommissionUserId", type: "int" },
            { name: "CustomerId", type: "int" },
            { name: "CommissionValue", type: "decimal" },
            { name: "Deleted", type: "bit" }
        ],
        joins: [
            {
                table: 'CommissionUsers',
                type: 'INNER',
                on: 'Commissions.CommissionUserId = CommissionUsers.CommissionUserId',
                hint: 'Attach salesperson or commission user details'
            },
            {
                table: 'Customers',
                type: 'LEFT',
                on: 'Commissions.CustomerId = Customers.CustomerId',
                hint: 'Include customer related to the commission'
            }
        ]
    },
    //CommissionUsers
    {
        name: 'CommissionUsers',
        displayName: 'Commission Users',
        columns: [
            { name: 'CommissionUserId', type: 'int' },
            { name: 'Name', type: 'nvarchar' }
        ]
    },
    //Carriers
    {
        name: 'Carriers',
        displayName: 'Carriers',
        columns: [
            { name: "CarrierId", type: "int" },
            { name: "Name", type: "nvarchar" },
            { name: "CarrierStatusId", type: "int" },
            { name: "FederalEIN", type: "nvarchar" },
            { name: "Arb", type: "nvarchar" },
            { name: "Type", type: "nvarchar" },
            { name: "McNumber", type: "nvarchar" },
            { name: "DotNumber", type: "nvarchar" },
            { name: "VatNumber", type: "nvarchar" },
            { name: "ClaimId", type: "int" },
            { name: "CreatedById", type: "nvarchar" },
            { name: "CreatedDate", type: "datetime2" },
            { name: "LastUpdatedOn", type: "datetime2" },
            { name: "UpdatedById", type: "nvarchar" }
        ],
        joins: [
            {
                table: 'CarrierStatuses',
                type: 'LEFT',
                on: 'Carriers.CarrierStatusId = CarrierStatuses.CarrierStatusId',
                hint: 'Include carrier status name or notes'
            },
            {
                table: 'BusinessClaims',
                type: 'LEFT',
                on: 'Carriers.ClaimId = BusinessClaims.ClaimId',
                hint: 'Include carrier business claim details'
            },
            {
                table: 'Orders',
                type: 'INNER',
                on: 'Orders.CarrierId = Carriers.CarrierId',
                hint: 'Link orders handled by this carrier'
            }
        ],
        computed: [
            {
                name: 'CarrierAgeDays',
                expression: 'DATEDIFF(day, Carriers.CreatedDate, GETDATE())',
                description: 'Days since carrier record was created'
            },
            {
                name: 'IsActive',
                expression: 'CASE WHEN CarrierStatuses.StatusName = \'Active\' THEN 1 ELSE 0 END',
                description: 'Indicates if carrier is active'
            }
        ]
    },
    //CarrierStatuses
    {
        name: 'CarrierStatuses',
        displayName: 'Carrier Statuses',
        columns: [
            { name: "CarrierStatusId", type: "int" },
            { name: "StatusName", type: "nvarchar" },
            { name: "Notes", type: "nvarchar" }
        ]
    },
    //BusinessClaims
    {
        name: 'BusinessClaims',
        displayName: 'Business Claims',
        columns: [
            { name: "ClaimId", type: "int" },
            { name: "ClaimName", type: "nvarchar" },
            { name: "Description", type: "nvarchar" },
            { name: "FaxNumber", type: "nvarchar" }
        ]
    },
    //Vendors
    {
        name: 'Vendors',
        displayName: 'Vendors',
        columns: [
            { name: "VendorId", type: "int" },
            { name: "Name", type: "nvarchar" },
            { name: "ContactInfoId", type: "int" }
        ],
        joins: [
            {
                table: 'ContactInfos',
                type: 'LEFT',
                on: 'Vendors.ContactInfoId = ContactInfos.ContactInfoId',
                hint: 'Include vendor contact information (name, title, etc.)'
            },
            {
                table: 'Orders',
                type: 'INNER',
                on: 'Orders.VendorId = Vendors.VendorId',
                hint: 'Attach orders related to this vendor'
            }
        ]
    },
    //Shipments
    {
        name: 'Shipments',
        displayName: 'Shipments',
        columns: [
            { name: "ShipmentId", type: "int" },
            { name: "CustomId", type: "nvarchar" },
            { name: "Type", type: "nvarchar" },
            { name: "OrderId", type: "int" },
            { name: "ShipmentStatusId", type: "int" },
            { name: "ShipmentStartDateId", type: "int" },
            { name: "ShipmentEndDateId", type: "int" },
            { name: "LtlShipment", type: "bit" },
            { name: "Phase", type: "nvarchar" },
            { name: "Details", type: "nvarchar" },
            { name: "MarginId", type: "int" },
            { name: "Origin", type: "nvarchar" },
            { name: "Destination", type: "nvarchar" },
            { name: "TransportationId", type: "int" },
            { name: "TrackingId", type: "int" },
            { name: "LaneId", type: "int" }
        ],
        joins: [
            {
                table: 'Orders',
                type: 'INNER',
                on: 'Shipments.OrderId = Orders.OrderId',
                hint: 'Attach the related order for this shipment'
            },
            {
                table: 'ShipmentStatuses',
                type: 'LEFT',
                on: 'Shipments.ShipmentStatusId = ShipmentStatuses.ShipmentStatusId',
                hint: 'Include shipment status code and category'
            },
            {
                table: 'ShipmentStartDates',
                type: 'LEFT',
                on: 'Shipments.ShipmentStartDateId = ShipmentStartDates.ShipmentStartDateId',
                hint: 'Include start date/time details'
            },
            {
                table: 'ShipmentEndDates',
                type: 'LEFT',
                on: 'Shipments.ShipmentEndDateId = ShipmentEndDates.ShipmentEndDateId',
                hint: 'Include end date/time details'
            },
            {
                table: 'Margins',
                type: 'LEFT',
                on: 'Shipments.MarginId = Margins.MarginId',
                hint: 'Include profit and margin information'
            },
            {
                table: 'Transportations',
                type: 'LEFT',
                on: 'Shipments.TransportationId = Transportations.TransportationId',
                hint: 'Attach transportation mode/service type'
            },
            {
                table: 'Trackings',
                type: 'LEFT',
                on: 'Shipments.TrackingId = Trackings.TrackingId',
                hint: 'Include tracking details for shipment progress'
            },
            {
                table: 'Lanes',
                type: 'LEFT',
                on: 'Shipments.LaneId = Lanes.LaneId',
                hint: 'Include lane start and end info'
            }
        ]
    },
    //ShipmentStatuses
    {
        name: 'ShipmentStatuses',
        displayName: 'Shipment Statuses',
        columns: [
            { name: "ShipmentStatusId", type: "int" },
            { name: "StatusCode", type: "nvarchar" },
            { name: "Notes", type: "nvarchar" },
            { name: "Description", type: "nvarchar" },
            { name: "Category", type: "nvarchar" }
        ]
    },
    //ShipmentStartDates
    {
        name: 'ShipmentStartDates',
        displayName: 'Shipment Start Dates',
        columns: [
            { name: "ShipmentStartDateId", type: "int" },
            { name: "Type", type: "nvarchar" },
            { name: "Date", type: "datetime2" },
            { name: "TimeZone", type: "nvarchar" },
            { name: "ShipmentStatusId", type: "int" }
        ]
    },
    //ShipmentEndDates
    {
        name: 'ShipmentEndDates',
        displayName: 'Shipment End Dates',
        columns: [
            { name: "ShipmentEndDateId", type: "int" },
            { name: "Flex", type: "int" },
            { name: "Date", type: "datetime2" },
            { name: "TimeZone", type: "nvarchar" }
        ]
    },
    //Margins
    {
        name: 'Margins',
        displayName: 'Margins',
        columns: [
            { name: "MarginId", type: "int" },
            { name: "TotalReceivableAmount", type: "decimal" },
            { name: "TotalPayableAmount", type: "decimal" },
            { name: "Amount", type: "decimal" },
            { name: "Value", type: "decimal" }
        ],
        computed: [
            {
                name: 'Profit',
                expression: '(Margins.TotalReceivableAmount - Margins.TotalPayableAmount)',
                description: 'Calculated profit for the shipment'
            }
        ]
    },
    //Transportations
    {
        name: 'Transportations',
        displayName: 'Transportations',
        columns: [
            { name: "TransportationId", type: "int" },
            { name: "Mode", type: "nvarchar" },
            { name: "ServiceType", type: "nvarchar" }
        ]
    },
    //Trackings
    {
        name: 'Trackings',
        displayName: 'Trackings',
        columns: [
            { name: "TrackingId", type: "int" },
            { name: "Description", type: "nvarchar" },
            { name: "Source", type: "nvarchar" },
            { name: "Frequency", type: "int" },
            { name: "IsTracking", type: "bit" },
            { name: "IsTrackable", type: "bit" },
            { name: "DeltaDistance", type: "float" },
            { name: "DeltaTime", type: "float" },
            { name: "CreatedOn", type: "datetime2" },
            { name: "DeviceCreatedOn", type: "datetime2" },
            { name: "AddressId", type: "int" }
        ],
        joins: [
            {
                table: 'Addresses',
                type: 'LEFT',
                on: 'Trackings.AddressId = Addresses.AddressId',
                hint: 'Attach location details for tracking events'
            }
        ]
    },
    //Lanes
    {
        name: 'Lanes',
        displayName: 'Lanes',
        columns: [
            { name: "LaneId", type: "int" },
            { name: "Start", type: "nvarchar" },
            { name: "End", type: "nvarchar" }
        ]
    },
    //ContactInfos
    {
        name: 'ContactInfos',
        displayName: 'Contact Information',
        columns: [
            { name: "ContactInfoId", type: "int" },
            { name: "Name", type: "nvarchar" },
            { name: "Title", type: "nvarchar" },
            { name: "NickName", type: "nvarchar" },
            { name: "DateOfBirth", type: "date" },
            { name: "CreatedById", type: "nvarchar" },
            { name: "CreatedDate", type: "datetime2" },
            { name: "LastUpdatedOn", type: "datetime2" },
            { name: "UpdatedById", type: "nvarchar" }
        ],
        joins: [
            {
                table: 'Emails',
                type: 'LEFT',
                on: 'ContactInfos.ContactInfoId = Emails.ContactInfoId',
                hint: 'Include email addresses associated with this contact'
            },
            {
                table: 'Phones',
                type: 'LEFT',
                on: 'ContactInfos.ContactInfoId = Phones.ContactInfoId',
                hint: 'Include phone numbers associated with this contact'
            },
            {
                table: 'Addresses',
                type: 'LEFT',
                on: 'ContactInfos.ContactInfoId = Addresses.ContactInfoId',
                hint: 'Include mailing address associated with this contact'
            }
        ]
    },
    //Addresses
    {
        name: 'Addresses',
        displayName: 'Addresses',
        columns: [
            { name: "AddressId", type: "int" },
            { name: "Line1", type: "nvarchar" },
            { name: "Line2", type: "nvarchar" },
            { name: "City", type: "nvarchar" },
            { name: "State", type: "nvarchar" },
            { name: "Zip", type: "nvarchar" },
            { name: "Type", type: "nvarchar" },
            { name: "IsPrimary", type: "bit" },
            { name: "Deleted", type: "bit" },
            { name: "CountryId", type: "int" },
            { name: "ContactInfoId", type: "int" }
        ],
        joins: [
            {
                table: 'Countries',
                type: 'LEFT',
                on: 'Addresses.CountryId = Countries.CountryId',
                hint: 'Include country details for this address'
            }
        ]
    },
    //Countries
    {
        name: 'Countries',
        displayName: 'Countries',
        columns: [
            { name: "CountryId", type: "int" },
            { name: "CountryName", type: "nvarchar" },
            { name: "CountryCode", type: "nvarchar" },
            { name: "PhoneCode", type: "nvarchar" }
        ]
    },
    //Emails
    {
        name: 'Emails',
        displayName: 'Emails',
        columns: [
            { name: "EmailId", type: "int" },
            { name: "EmailAddress", type: "nvarchar" },
            { name: "Type", type: "nvarchar" },
            { name: "IsPrimary", type: "bit" },
            { name: "ContactInfoId", type: "int" },
            { name: "CreatedDate", type: "datetime2" }
        ],
        computed: [
            {
                name: 'IsPrimaryEmail',
                expression: 'CASE WHEN Emails.IsPrimary = 1 THEN 1 ELSE 0 END',
                description: 'Marks the main email address for the contact'
            }
        ]
    },
    //Phones
    {
        name: 'Phones',
        displayName: 'Phones',
        columns: [
            { name: "PhoneId", type: "int" },
            { name: "Number", type: "nvarchar" },
            { name: "Extension", type: "nvarchar" },
            { name: "Type", type: "nvarchar" },
            { name: "IsPrimary", type: "bit" },
            { name: "Deleted", type: "bit" },
            { name: "CountryId", type: "int" },
            { name: "ContactInfoId", type: "int" },
            { name: "CreatedDate", type: "datetime2" }
        ],
        joins: [
            {
                table: 'Countries',
                type: 'LEFT',
                on: 'Phones.CountryId = Countries.CountryId',
                hint: 'Include country code for the phone number'
            }
        ],
        computed: [
            {
                name: 'IsPrimaryPhone',
                expression: 'CASE WHEN Phones.IsPrimary = 1 THEN 1 ELSE 0 END',
                description: 'Marks the main phone number for the contact'
            }
        ]
    }
];