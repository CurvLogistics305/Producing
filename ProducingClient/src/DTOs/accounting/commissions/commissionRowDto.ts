export interface CommissionRowDto {
    orderId: number;

    documentNumber: number | null;

    shipDate: string;

    salesPersonId: string;
    salesPersonName: string;

    totalSale: number;
    totalCost: number;

    commissionRate: number;
    commissionAmount: number;

    runningTotal: number;

    customerId: number;
    customerName: string;
}

// export interface CommissionRowDto {
//     orderId: number;

//     documentNumber: number | null; // TODO confirm mapping (Order vs OrderProduct)

//     shipDate: string;

//     salesPersonId: string;
//     salesPersonName: string;

//     amountReceived: number;

//     totalSale: number;
//     totalCost: number;

//     commissionRate: number; // 30 means 30%
//     commissionAmount: number;

//     isPaid: boolean;
//     paidDate?: string | null;

//     runningTotal?: number; // computed in UI

//     grossProfit?: number; // optional for now

//     customerId: number;
//     customerName: string;

//     comment?: string | null;
// }