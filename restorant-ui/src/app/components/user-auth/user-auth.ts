import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router'; // DÜZƏLDİLDİ
import { User } from '../../models/user.model';
import { UserService } from '../../services/user';

@Component({
  selector: 'app-user-auth',
  standalone: true, // Standalone olduğundan əmin oluruq
  imports: [CommonModule, RouterOutlet],
  templateUrl: './user-auth.html',
  styleUrl: './user-auth.css',
})
export class UserAuth implements OnInit {
  users: User[] = [];

  constructor(private userService: UserService) { }
  
  ngOnInit(): void {
    this.userService.getUsers().subscribe({
      next: (data) => {
        this.users = data;
        console.log("İstifadəçilər gəldi:", data);
      },
      error: (err) => {
        console.error("İstifadəçi gətirilərkən xəta:", err);
      }
    });
  }
}
