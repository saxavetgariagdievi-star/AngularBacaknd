import { Menu } from './menu.model';
export interface ApiResponse<T>
{
  status: boolean;
  message: string;
  data: T;
  errors: any[];
}
export interface Product
{
  id: number;
  name: string;
  description: string;
  price: number; // decimal -> number
  menuId: number;
  isActive: boolean;
  menu?: Menu; // Naviqasiya xassəsi
}