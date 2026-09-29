import { useEffect, useState, type FormEvent } from "react";
import { createVehicle } from "../api/vehicleApi";
import { getManufacturers } from "../api/manufacturerApi";
import type { Manufacturer } from "../types/manufacturer";
import type { Vehicle } from "../types/vehicle";

interface AddVehicleFormProps {
  onCreated: (vehicle: Vehicle) => void;
  onCancel: () => void;
}
/**
 * This component renders a form for adding a new vehicle.
 * It allows the user to input the owner name, select a manufacturer, specify the year of manufacture, and enter the weight of the vehicle.
 * The form validates the input fields and displays error messages for invalid entries.
 * Upon successful submission, it calls the onCreated callback with the newly created vehicle.
 * If the user cancels the operation, it calls the onCancel callback.
 */

export function AddVehicleForm({ onCreated, onCancel }: AddVehicleFormProps) {
  const [ownerName, setOwnerName] = useState("");
  const [manufacturerId, setManufacturerId] = useState("");
  const [yearOfManufacture, setYearOfManufacture] = useState("");
  const [weightKg, setWeightKg] = useState("");

  const [manufacturers, setManufacturers] = useState<Manufacturer[]>([]);

  const [loadingManufacturers, setLoadingManufacturers] =useState(true);

  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadManufacturers() {
      try {
        setLoadingManufacturers(true);

        const data = await getManufacturers();

        setManufacturers(data);
      } catch {
        setError("Unable to load manufacturers.");
      } finally {
        setLoadingManufacturers(false);
      }
    }

    loadManufacturers();
  }, []);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");

    const year = Number(yearOfManufacture);
    const weight = Number(weightKg);

    if (!ownerName.trim()) {
      setError("Owner name is required.");
      return;
    }

    if (!manufacturerId) {
      setError("Manufacturer is required.");
      return;
    }

    if (!yearOfManufacture || !Number.isInteger(year)) {
      setError("Enter a valid year of manufacture.");
      return;
    }

    if (!weightKg || Number.isNaN(weight) || weight <= 0) {
      setError("Weight must be greater than zero.");
      return;
    }

    try {
      setSubmitting(true);

      const vehicle = await createVehicle({
        ownerName: ownerName.trim(),
        manufacturerId: Number(manufacturerId),
        yearOfManufacture: year,
        weightKg: weight,
      });

      onCreated(vehicle);
    } catch {
      setError(
        "Unable to add vehicle. Please check the entered details."
      );
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="form-card">
      <div className="form-header">
        <div>
          <h3>Add Vehicle</h3>
          <p>Enter the vehicle details below.</p>
        </div>
      </div>

      {error && (
        <div className="error-message">{error}</div>
      )}

      <form onSubmit={handleSubmit}>
        <div className="form-grid">
          <label>
            Owner Name
            <input
              type="text"
              value={ownerName}
              onChange={(event) =>
                setOwnerName(event.target.value)
              }
              maxLength={150}
              placeholder="e.g. John Smith"
            />
          </label>

          <label>
            Manufacturer
            <select
              value={manufacturerId}
              onChange={(event) =>
                setManufacturerId(event.target.value)
              }
              disabled={loadingManufacturers}
            >
              <option value="">
                {loadingManufacturers
                  ? "Loading..."
                  : "Select manufacturer"}
              </option>

              {manufacturers.map((manufacturer) => (
                <option
                  key={manufacturer.id}
                  value={manufacturer.id}
                >
                  {manufacturer.name}
                </option>
              ))}
            </select>
          </label>

          <label>
            Year of Manufacture
            <input
              type="number"
              value={yearOfManufacture}
              onChange={(event) =>
                setYearOfManufacture(event.target.value)
              }
              placeholder="e.g. 2022"
            />
          </label>

          <label>
            Weight (kg)
            <input
              type="number"
              value={weightKg}
              onChange={(event) =>
                setWeightKg(event.target.value)
              }
              min="0.01"
              step="0.01"
              placeholder="e.g. 1850.50"
            />
          </label>
        </div>

        <div className="form-actions">
          <button
            type="button"
            className="button-secondary"
            onClick={onCancel}
            disabled={submitting}
          >
            Cancel
          </button>

          <button
            type="submit"
            className="button-primary"
            disabled={
              submitting ||
              loadingManufacturers
            }
          >
            {submitting ? "Adding..." : "Add Vehicle"}
          </button>
        </div>
      </form>
    </div>
  );
}