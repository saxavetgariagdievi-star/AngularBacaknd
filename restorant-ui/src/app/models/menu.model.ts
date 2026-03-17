import { Product } from './product.model';
export interface Menu
{
     menus: any;
    id?: number,
    name: string,
    description: string,
    isActive: boolean,
    price?: number;
   menuId?: number;
    products: Product[];
    
}