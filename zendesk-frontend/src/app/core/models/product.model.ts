export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  colour: string;
  createdAt: string;
}

export interface CreateProductRequest {
  name: string;
  description: string;
  price: number;
  colour: string;
}

export const COLOUR_OPTIONS = [
  'Red', 'Green', 'Blue', 'Yellow', 'Orange',
  'Purple', 'Pink', 'Black', 'White', 'Grey',
  'Brown', 'Cyan', 'Magenta', 'Lime', 'Indigo',
] as const;
