import { Component } from '@angular/core';
import { ToolsService } from '../../services/tools';

@Component({
  selector: 'app-product-detail',
  imports: [],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css',
})
export class ProductDetail
{
  constructor(public tools: ToolsService)
  {
    this.getMyInfo();
    this.AllCards();
  }
  AllCards()
  {
    this.tools.getAllProducts().subscribe((data: any) =>
    {
      console.log(data);
      this.foodList = data;
    })
  }
   public foodList: any;
  getMyInfo()
  {
    this.tools.ramelogika();
  }

  
}
