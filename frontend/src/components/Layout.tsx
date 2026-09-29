import type { ReactNode } from "react";

interface LayoutProps {
  children: ReactNode;
  currentPage: "vehicles" | "categories";
  onNavigate: (page: "vehicles" | "categories") => void;
}
/**
 * This component provides a layout for the application, including a header with navigation buttons and a main content area.
 */

export function Layout({ children, currentPage, onNavigate }: LayoutProps) {
  return (
    <>
      <header className="header">
        <div className="container header-content">
          <h1>Vehicle Management</h1>

          <nav>
            <button
              className={
                currentPage === "vehicles" ? "nav-active" : ""
              }
              onClick={() => onNavigate("vehicles")}
            >
              Vehicles
            </button>

            <button
              className={
                currentPage === "categories" ? "nav-active" : ""
              }
              onClick={() => onNavigate("categories")}
            >
              Categories
            </button>
          </nav>
        </div>
      </header>

      <main className="container">{children}</main>
    </>
  );
}