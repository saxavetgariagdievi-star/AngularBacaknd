import { Routes } from '@angular/router';
import { ProductDetail } from './components/product-detail/product-detail';
import { ProductList } from './components/product-list/product-list';
import { MenuList } from './components/menu-list/menu-list';
import { UserAuth } from './components/user-auth/user-auth';

export const routes: Routes = [
    { path: "", component: ProductList },
    { path: "product-detail", component: ProductDetail },
    { path: "menu-list", component: MenuList },
    {path: "login", component: UserAuth}
];
