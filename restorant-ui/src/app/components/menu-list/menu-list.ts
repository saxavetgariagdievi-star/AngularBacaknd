import { Component, OnInit } from '@angular/core';
import { MenuService } from '../../services/menu';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { ApiResponse } from '../../models/api-response.model';
import { Menu } from '../../models/menu.model';

@Component({
  selector: 'app-menu-list',
  standalone: true,
  imports: [CommonModule, CurrencyPipe],
  templateUrl: './menu-list.html',
  styleUrls: ['./menu-list.css']
})
export class MenuList implements OnInit
{
  menus: Menu[] = [];

  constructor(private menuService: MenuService) { }

  ngOnInit(): void
  {
    this.menuService.getMenus().subscribe({
    next: (res: ApiResponse<Menu[]>) => {
      this.menus = res.data;  // artıq array-dir
    },
    error: (err) => console.error("Xəta baş verdi", err)
  });
  }
}
