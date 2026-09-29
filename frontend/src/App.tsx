import { useState } from "react";
import { Layout } from "./components/Layout";
import { VehiclesPage } from "./pages/VehiclesPage";
import { CategoriesPage } from "./pages/CategoriesPage";

type Page = "vehicles" | "categories";

function App() {
  const [currentPage, setCurrentPage] =
    useState<Page>("vehicles");

  return (
    <Layout
      currentPage={currentPage}
      onNavigate={setCurrentPage}
    >
      {currentPage === "vehicles" ? (
        <VehiclesPage />
      ) : (
        <CategoriesPage />
      )}
    </Layout>
  );
}

export default App;