
export interface ApiResponse<T> {
  success?: boolean;
  message?: string;
  data?: T;
}

export interface Category {
  id: number;
  name: string;
  sortOrder: number;
  isVisible: boolean;
}

export interface Product {
  id: number;
  categoryId: number;
  name: string;
  description?: string;
  imageUrl?: string;
  price: number;
  isAvailable: boolean;
}

// Modelo normalizado que consume Angular.
// No representa directamente el JSON del backend.
export interface MenuData {
  categories: Category[];
  products: Product[];
}

export interface CartItem {
  product: Product;
  quantity: number;
}

export interface CreateOrderRequest {
  establishmentId: number;
  sessionToken: string;
  clientRequestId: string;
  notes: string;
  items: {
    productId: number;
    quantity: number;
    optionIds: number[];
  }[];
}

  export interface TabDto {
  id: number;
  key: string;
  name: string;
  sortOrder: number;
  isVisible: boolean;
}[]

