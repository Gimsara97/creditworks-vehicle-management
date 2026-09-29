import { apiRequest } from "./httpClient";
import type {
  Category,
  CategoryConfigurationItem,
} from "../types/category";

/** 
  * This module provides functions for interacting with the category-related endpoints of the API.
 */
export function getCategories(): Promise<Category[]> {
  return apiRequest<Category[]>("/api/categories");
}

/**
 * This function updates the configuration of categories by sending a PUT request to the API.
 * @param categories - An array of CategoryConfigurationItem objects representing the new configuration for categories.
 * @returns A promise that resolves to an array of updated Category objects.
 */

export function updateCategoryConfiguration(categories: CategoryConfigurationItem[]): Promise<Category[]> {
  return apiRequest<Category[]>(
    "/api/categories/configuration",
    {
      method: "PUT",
      body: JSON.stringify(categories),
    }
  );
}