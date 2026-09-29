import type { Category } from "./category";
import type { Manufacturer } from "./manufacturer";

/**
 * This module defines the Vehicle interface, which represents a vehicle entity in the application.
 */

export interface Vehicle {
  id: number;
  ownerName: string;
  manufacturer: Manufacturer;
  yearOfManufacture: number;
  weightKg: number;
  category: Category;
}

export interface CreateVehicleRequest {
  ownerName: string;
  manufacturerId: number;
  yearOfManufacture: number;
  weightKg: number;
}

export type VehicleSortField =
  | "ownerName"
  | "manufacturer"
  | "year"
  | "weight";

export type SortDirection = "asc" | "desc";