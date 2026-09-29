import { useEffect, useState } from "react";
import { getVehicles } from "../api/vehicleApi";
import { AddVehicleForm } from "../components/AddVehicleForm";
import { Loading } from "../components/Loading";
import type {
  SortDirection,
  Vehicle,
  VehicleSortField,
} from "../types/vehicle";

export function VehiclesPage() {
  const [vehicles, setVehicles] = useState<Vehicle[]>([]);

  const [sortBy, setSortBy] =
    useState<VehicleSortField>("ownerName");

  const [sortDirection, setSortDirection] =
    useState<SortDirection>("asc");

  const [showAddForm, setShowAddForm] = useState(false);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    let cancelled = false;

    async function fetchVehicles() {
      try {
        const data = await getVehicles(sortBy, sortDirection);

        if (!cancelled) {
          setVehicles(data);
          setError("");
        }
      } catch {
        if (!cancelled) {
          setError("Unable to load vehicles.");
        }
      } finally {
        if (!cancelled) {
          setLoading(false);
        }
      }
    }

    fetchVehicles();

    return () => {
      cancelled = true;
    };
  }, [sortBy, sortDirection]);

  async function handleVehicleCreated() {
    setShowAddForm(false);

    try {
      setLoading(true);
      setError("");

      const data = await getVehicles(sortBy, sortDirection);

      setVehicles(data);
    } catch {
      setError("Unable to load vehicles.");
    } finally {
      setLoading(false);
    }
  }
  /**
   * Handles the change event for the "Sort by" select element.
   * Updates the sortBy state and triggers a re-fetch of vehicles.
   * @param event - The change event from the select element.
   */
  function handleSortByChange(
    event: React.ChangeEvent<HTMLSelectElement>
  ) {
    setLoading(true);
    setSortBy(event.target.value as VehicleSortField);
  }
  /**
   * Handles the change event for the "Direction" select element.
   * Updates the sortDirection state and triggers a re-fetch of vehicles.
   * @param event - The change event from the select element.
   */
  function handleSortDirectionChange(
    event: React.ChangeEvent<HTMLSelectElement>
  ) {
    setLoading(true);
    setSortDirection(event.target.value as SortDirection);
  }

  return (
    <section>
      <div className="page-header">
        <div>
          <h2>Vehicles</h2>
          <p>
            Registered vehicles and their current categories.
          </p>
        </div>

        {!showAddForm && (
          <button
            type="button"
            className="button-primary"
            onClick={() => setShowAddForm(true)}
          >
            + Add Vehicle
          </button>
        )}
      </div>

      {showAddForm && (
        <AddVehicleForm
          onCreated={handleVehicleCreated}
          onCancel={() => setShowAddForm(false)}
        />
      )}

      <div className="toolbar">
        <label>
          Sort by
          <select
            value={sortBy}
            onChange={handleSortByChange}
          >
            <option value="ownerName">Owner</option>
            <option value="manufacturer">
              Manufacturer
            </option>
            <option value="year">Year</option>
            <option value="weight">Weight</option>
          </select>
        </label>

        <label>
          Direction
          <select
            value={sortDirection}
            onChange={handleSortDirectionChange}
          >
            <option value="asc">Ascending</option>
            <option value="desc">Descending</option>
          </select>
        </label>
      </div>

      {loading && <Loading />}

      {error && (
        <div className="error-message">{error}</div>
      )}

      {!loading && !error && vehicles.length === 0 && (
        <p className="message">No vehicles found.</p>
      )}

      {!loading && !error && vehicles.length > 0 && (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>Owner</th>
                <th>Manufacturer</th>
                <th>Year</th>
                <th>Weight</th>
                <th>Category</th>
              </tr>
            </thead>

            <tbody>
              {vehicles.map((vehicle) => (
                <tr key={vehicle.id}>
                  <td>{vehicle.ownerName}</td>
                  <td>{vehicle.manufacturer.name}</td>
                  <td>{vehicle.yearOfManufacture}</td>
                  <td>
                    {vehicle.weightKg.toLocaleString()} kg
                  </td>
                  <td>
                    <span className="category-badge">
                      {vehicle.category.name}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}