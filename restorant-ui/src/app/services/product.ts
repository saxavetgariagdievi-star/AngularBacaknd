import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Product } from '../models/product.model';

@Injectable({
  providedIn: 'root',
})
export class ProductService
{
  private apiUrl = 'http://localhost:5234/api/Product';
  constructor(private http: HttpClient) { }
  getProducts(): Observable<Product[]>
  {
    return this.http.get<Product[]>(this.apiUrl);
  }
  addProduct(product: Product): Observable<Product>
  {
    return this.http.post<Product>(this.apiUrl, product);
  }
}
