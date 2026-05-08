export interface LegacyPoAvailabilityDto {
  legacyPo: number;
  isAvailable: boolean;
  existingOrderId?: number | null;
  existingCustomId?: string | null;
  existingPoNumber?: number | null;
}
