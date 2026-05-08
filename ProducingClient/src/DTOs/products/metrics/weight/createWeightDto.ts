// export interface CreateWeightDto {
//     weightType: string;
//     net: number;
//     gross: number;
//     unit: string;
//     amount: number;
// }
export interface CreateWeightDto {
    weightType: string;
    net: number | null;
    gross: number | null;
    unit: string;
    amount: number | null;
}