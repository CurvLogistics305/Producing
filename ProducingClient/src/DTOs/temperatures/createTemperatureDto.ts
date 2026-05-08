export interface CreateTemperatureDto {
    temperatureName: string;
    temp: number;
    unit: string;
    max: number;
    min: number;
    temperatureStatusId: number;
}