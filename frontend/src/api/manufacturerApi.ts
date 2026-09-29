import { apiRequest } from "./httpClient";
import type { Manufacturer } from "../types/manufacturer";

/** 
  * This module provides functions for interacting with the manufacturer-related endpoints of the API.
 */
export function getManufacturers(): Promise<Manufacturer[]> {
  return apiRequest<Manufacturer[]>("/api/manufacturers");
}