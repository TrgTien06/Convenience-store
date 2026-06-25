// ===== AUTH =====
export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponseDto {
  userId: number;
  fullName: string;
  phone: string;
  email: string;
  address?: string;
  role: string;
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export interface LoginResponse {
  success: boolean;
  message: string;
  data: AuthResponseDto;
  errors: string[] | null;
}

// ===== CATEGORY =====
export interface Category {
  categoryId: number;
  name: string;
  parentId: number | null;
  isPerishable: string;
  allowReturn: string;
  children?: Category[];
  productCount: number;
}

// ===== PRODUCT =====
export interface Product {
  productId: number;
  sku: string;
  name: string;
  categoryId: number;
  categoryName?: string;
  unitPrice: number;
  costPrice: number;
  unit: string;
  description: string;
  imageUrl: string;
  isActive: string;
  inStock?: boolean;
  isOnSale?: boolean;
  discountPct?: number;
  salePrice?: number;
}

export interface CreateProductRequest {
  sku: string;
  name: string;
  categoryId: number;
  unitPrice: number;
  costPrice: number;
  unit: string;
  description: string;
  imageUrl: string;
}

// ===== INVENTORY =====
export interface Inventory {
  inventoryId: number;
  productId: number;
  productName?: string;
  storeId: number;
  storeName?: string;
  quantity: number;
  lowStockThreshold: number;
  lastUpdated: string;
}

// ===== ORDER =====
export interface Order {
  orderId: number;
  customerId: number;
  customerName?: string;
  storeId: number;
  orderType: string;
  status: string;
  subtotal: number;
  shippingFee: number;
  discountAmount: number;
  totalAmount: number;
  paymentMethod: string;
  paymentStatus: string;
  createdAt: string;
  completedAt: string | null;
  items: OrderItem[];
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName?: string;
  quantity: number;
  unitPrice: number;
  itemDiscount: number;
  lineTotal: number;
}

// ===== FLASH SALE =====
export interface FlashSale {
  flashSaleId: number;
  productId: number;
  productName?: string;
  storeId: number;
  discountPct: number;
  startTime: string;
  endTime: string;
  triggeredBy: string;
  isActive: string;
}

// ===== STORE =====
export interface Store {
  storeId: number;
  name: string;
  address: string;
  phone: string;
  isActive: string;
}

// ===== API RESPONSE =====
export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
