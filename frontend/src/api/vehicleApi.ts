import { apiRequest } from "./httpClient";
import type {
  CreateVehicleRequest,
  SortDirection,
  Vehicle,
  VehicleSortField,
} from "../types/vehicle";

/**
 * This function retrieves a list of vehicles from the API, with optional sorting.
 * @param sortBy - The field to sort by.
 * @param sortDirection - The direction of the sort.
 * @returns A promise that resolves to an array of Vehicle objects.
 */
export function getVehicles( sortBy: VehicleSortField = "ownerName", sortDirection: SortDirection = "asc"): Promise<Vehicle[]> {
  const params = new URLSearchParams({
    sortBy,
    sortDirection,
  });

  return apiRequest<Vehicle[]>(
    `/api/vehicles?${params.toString()}`
  );
}
/**
 * This function creates a new vehicle by sending a POST request to the API.
 * @param request - The request object containing the vehicle data to be created.
 * @returns A promise that resolves to the created Vehicle object.
 */
export function createVehicle( request: CreateVehicleRequest): Promise<Vehicle> {
  return apiRequest<Vehicle>("/api/vehicles", {
    method: "POST",
    body: JSON.stringify(request),
  });
}