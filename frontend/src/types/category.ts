/**
 * This interface defines the structure for category-related data structures used in the application.
 */
export interface Category {
  id: number;
  name: string;
  minWeightKg: number;
  maxWeightKg: number | null;
  iconKey: string;
}

/**
 * This interface defines the structure for category configuration items used when updating category configurations.
 */
export interface CategoryConfigurationItem {
  id?: number;
  name: string;
  minWeightKg: number;
  maxWeightKg: number | null;
  iconKey: string;
}