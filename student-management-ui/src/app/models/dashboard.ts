
export interface DashboardSummary {
  totalProducts: number;
  totalStockUnits: number;
  lowStockProducts: number;
  outOfStockProducts: number;
  totalOrders: number;
  pendingOrders: number;
  confirmedOrders: number;
  totalRevenue: number;
}

export interface CategoryInventorySummary {
  categoryId: number;
  categoryName: string;
  productCount: number;
  totalStockUnits: number;
}

export interface DashboardResponse {
  summary: DashboardSummary;
  categoryInventory: CategoryInventorySummary[];
}
