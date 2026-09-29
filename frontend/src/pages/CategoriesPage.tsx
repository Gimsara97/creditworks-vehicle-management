import { useEffect, useState } from "react";
import {
  getCategories,
  updateCategoryConfiguration,
} from "../api/categoryApi";
import { Loading } from "../components/Loading";
import type {
  Category,
  CategoryConfigurationItem,
} from "../types/category";

export function CategoriesPage() {
  const [categories, setCategories] = useState<
    CategoryConfigurationItem[]
  >([]);

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  const [error, setError] = useState("");
  const [successMessage, setSuccessMessage] = useState("");

  useEffect(() => {
    async function loadCategories() {
      try {
        setLoading(true);
        setError("");

        const data = await getCategories();

        setCategories(
          data.map((category: Category) => ({
            id: category.id,
            name: category.name,
            minWeightKg: category.minWeightKg,
            maxWeightKg: category.maxWeightKg,
            iconKey: category.iconKey,
          }))
        );
      } catch {
        setError("Unable to load category configuration.");
      } finally {
        setLoading(false);
      }
    }

    loadCategories();
  }, []);

  /**
   * Updates a specific field of a category at the given index.
   * @param index - The index of the category to update.
   * @param field - The field of the category to update.
   * @param value - The new value for the specified field.
   * the function also clears any success message when a category is updated.
   */
  function updateCategory( index: number, field: keyof CategoryConfigurationItem, value: string | number | null) {
    setCategories((current) =>
      current.map((category, categoryIndex) =>
        categoryIndex === index
          ? {
              ...category,
              [field]: value,
            }
          : category
      )
    );

    setSuccessMessage("");
  }

  /**
   * Adds a new category to the list of categories.
   * The new category is initialized with default values and is inserted before the last category.
   * If there are no existing categories, a new category with default values is created.
   * The function also clears any success message when a new category is added.
   */
  function addCategory() {
    setCategories((current) => {
      if (current.length === 0) {
        return [
          {
            name: "",
            minWeightKg: 0,
            maxWeightKg: null,
            iconKey: "directions_car",
          },
        ];
      }

      const lastCategory = current[current.length - 1];
      const newMinimum = lastCategory.minWeightKg;

      const newCategory: CategoryConfigurationItem = {
        name: "",
        minWeightKg: newMinimum,
        maxWeightKg: lastCategory.maxWeightKg,
        iconKey: "directions_car",
      };

      return [
        ...current.slice(0, -1),
        newCategory,
        lastCategory,
      ];
    });

    setSuccessMessage("");
  }

  /**
   * Removes a category at the specified index from the list of categories.
   * @param index - The index of the category to remove.
   * The function also clears any success message when a category is removed.
   */
  function removeCategory(index: number) {
    setCategories((current) =>
      current.filter(
        (_, categoryIndex) => categoryIndex !== index
      )
    );

    setSuccessMessage("");
  }

  /**
   * Validates the current list of categories to ensure they meet the required criteria.
   * @returns A string containing an error message if validation fails, or null if validation passes.
   */
  function validate(): string | null {
    if (categories.length === 0) {
      return "At least one category is required.";
    }

    for (const category of categories) {
      if (!category.name.trim()) {
        return "Every category must have a name.";
      }

      if (category.minWeightKg < 0) {
        return "Minimum weight cannot be negative.";
      }

      if (
        category.maxWeightKg !== null &&
        category.maxWeightKg <= category.minWeightKg
      ) {
        return "Maximum weight must be greater than minimum weight.";
      }
    }

    for (let index = 0; index < categories.length - 1;index++) {
      const current = categories[index];
      const next = categories[index + 1];

      if (current.maxWeightKg === null) {
        return `${current.name} cannot be open-ended because another category follows it.`;
      }

      if (current.maxWeightKg !== next.minWeightKg) {
        return `There must be no gap or overlap between ${current.name} and ${next.name}.`;
      }
    }

    const lastCategory = categories[categories.length - 1];

    if (lastCategory.maxWeightKg !== null) {
      return "The final category must have no upper weight limit.";
    }

    return null;
  }
  /**   
  * Handles the save operation for the category configuration.
   * Validates the categories and sends an update request to the API.
   * Displays success or error messages based on the outcome of the operation.
   *  
   */
  async function handleSave() {
    setError("");
    setSuccessMessage("");

    const validationError = validate();

    if (validationError) {
      setError(validationError);
      return;
    }

    try {
      setSaving(true);

      const updated = await updateCategoryConfiguration(
        categories.map((category) => ({
          ...category,
          name: category.name.trim(),
          iconKey:
            category.iconKey.trim() || "directions_car",
        }))
      );

      setCategories(
        updated.map((category) => ({
          id: category.id,
          name: category.name,
          minWeightKg: category.minWeightKg,
          maxWeightKg: category.maxWeightKg,
          iconKey: category.iconKey,
        }))
      );

      setSuccessMessage(
        "Category configuration saved successfully."
      );
    } catch (error) {
      setError(
        error instanceof Error
          ? error.message
          : "Unable to save category configuration."
      );
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <Loading />;
  }

  return (
    <section>
      <div className="page-header">
        <div>
          <h2>Categories</h2>

          <p>
            Configure the weight ranges used to categorise
            vehicles.
          </p>
        </div>
      </div>

      {error && (
        <div className="error-message">{error}</div>
      )}

      {successMessage && (
        <div className="success-message">
          {successMessage}
        </div>
      )}

      <div className="category-editor">
        <div className="category-editor-header">
          <span>Name</span>
          <span>Minimum kg</span>
          <span>Maximum kg</span>
          <span>Icon</span>
          <span></span>
        </div>

        {categories.map((category, index) => (
          <div
            className="category-editor-row"
            key={category.id ?? `new-${index}`}
          >
            <input
              type="text"
              value={category.name}
              placeholder="Category name"
              onChange={(event) =>
                updateCategory(
                  index,
                  "name",
                  event.target.value
                )
              }
            />

            <input
              type="number"
              min="0"
              step="0.01"
              value={category.minWeightKg}
              onChange={(event) =>
                updateCategory(
                  index,
                  "minWeightKg",
                  Number(event.target.value)
                )
              }
            />

            {index === categories.length - 1 ? (
              <div className="no-upper-limit">
                No upper limit
              </div>
            ) : (
              <input
                type="number"
                min="0"
                step="0.01"
                value={category.maxWeightKg ?? ""}
                onChange={(event) =>
                  updateCategory(
                    index,
                    "maxWeightKg",
                    event.target.value === ""
                      ? null
                      : Number(event.target.value)
                  )
                }
              />
            )}

            <input
              type="text"
              value={category.iconKey}
              placeholder="Icon key"
              onChange={(event) =>
                updateCategory(
                  index,
                  "iconKey",
                  event.target.value
                )
              }
            />

            <button
              type="button"
              className="button-danger"
              onClick={() => removeCategory(index)}
              disabled={categories.length === 1}
            >
              Remove
            </button>
          </div>
        ))}

        <div className="category-editor-actions">
          <button
            type="button"
            className="button-secondary"
            onClick={addCategory}
            disabled={saving}
          >
            + Add Category
          </button>

          <button
            type="button"
            className="button-primary"
            onClick={handleSave}
            disabled={saving}
          >
            {saving ? "Saving..." : "Save Changes"}
          </button>
        </div>
      </div>
    </section>
  );
}