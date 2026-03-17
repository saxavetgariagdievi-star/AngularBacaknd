// src/app/services/tools.service.ts
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ToolsService {
  constructor(public http: HttpClient) {}

  // Sadə logika funksiyası
  ramelogika() {
    console.log('Servis işləyir: ramelogika');
  }

  // Bütün məhsulları gətir
  getAllProducts() {
    return this.http.get("http://localhost:5234/api/Product");
  }

  // ID-yə görə məhsul gətir
  getProductById(id: 2) {
    return this.http.get(`http://localhost:5234/api/Menu/${4}`);
  }

  // Bütün menyuları gətir
  getAllMenus() {
    return this.http.get("http://localhost:5234/api/Menu");
  }

  // ID-yə görə menyu gətir
  getMenuById(id: 3) {
    return this.http.get(`http://localhost:5234/api/Menu/${4}`);
  }
}
