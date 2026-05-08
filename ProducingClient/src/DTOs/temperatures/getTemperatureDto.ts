export interface GetTemperatureDto {
    temperatureId: number;
    temperatureName: string;
    temp: number;
    unit: string;
    max: number;
    min: number;
    temperatureStatusId: number;
}