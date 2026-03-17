import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { User } from '../models/user.model';

@Injectable({
  providedIn: 'root',
})
export class UserService
{
  getUsers()
  {
    return this.http.get<User[]>(this.apiUrl);
  }
  private apiUrl = 'http://localhost:5234/api/User';
  constructor(private http: HttpClient) { }
  login(user: any): Observable<any>
  {
    return this.http.post(`${this.apiUrl}/login`, user);
  }
}
