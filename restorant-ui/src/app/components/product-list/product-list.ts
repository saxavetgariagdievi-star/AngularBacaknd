import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core'; // OnInit import edilməlidir
import { RouterOutlet } from '@angular/router'; // DÜZƏLDİLDİ: node_modules yolu silindi
import { Product } from '../../models/product.model';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterOutlet],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList implements OnInit { // implements OnInit əlavə edildi
  products: Product[] = [];

  constructor(private productService: ProductService) { }

  ngOnInit(): void {
    this.productService.getProducts().subscribe({
      next: (data) => {
        console.log("Backend-dən gələn məlumat:", data);
        this.products = data;
      },
      error: (err) => {
        console.error('Bağlantı xətası (CORS ola bilər):', err);
      }
    });
  }
}
