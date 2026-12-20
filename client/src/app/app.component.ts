import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

type Asset = { id:number; assetTag:string; name:string; category:string; status:string };
type Employee = { id:number; name:string; email:string };
@Component({
  selector: 'app-root', standalone: true, imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html', styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  assets: Asset[] = []; employees: Employee[] = [];
  page = 1; pageSize = 20; total = 0; loading = false; message = '';
  newAsset = { assetTag:'', name:'', category:'Laptop' };
  selectedAsset = 0; selectedEmployee = 0;
  constructor(private http: HttpClient) {}
  ngOnInit(): void { this.loadAssets(); this.loadEmployees(); }
  loadAssets(): void {
    this.loading = true;
    this.http.get<any>(`http://localhost:5000/api/assets?page=${this.page}&pageSize=${this.pageSize}`)
      .subscribe({ next: result => { this.assets = result.items; this.total = result.total; this.loading = false; },
        error: () => { this.message = 'Could not load assets. Check that the API is running.'; this.loading = false; } });
  }
  loadEmployees(): void {
    this.http.get<Employee[]>('http://localhost:5000/api/employees').subscribe(rows => this.employees = rows);
  }
  addAsset(): void {
    this.http.post('http://localhost:5000/api/assets', this.newAsset).subscribe({
      next: () => { this.newAsset = { assetTag:'', name:'', category:'Laptop' }; this.message = 'Asset added.'; this.loadAssets(); },
      error: () => this.message = 'Could not save the asset. Check the asset tag.'
    });
  }
  assign(): void {
    this.http.post('http://localhost:5000/api/assignments', { assetId:this.selectedAsset, employeeId:this.selectedEmployee }).subscribe({
      next: () => { this.message = 'Asset assigned.'; this.loadAssets(); },
      error: () => this.message = 'Assignment could not be completed.'
    });
  }
  returnAsset(id:number): void {
    this.http.post(`http://localhost:5000/api/assignments/${id}/return`, {}).subscribe({
      next: () => { this.message = 'Asset returned.'; this.loadAssets(); },
      error: () => this.message = 'Return could not be completed.'
    });
  }
  get pageCount(): number { return Math.max(1, Math.ceil(this.total / this.pageSize)); }
  changePage(value:number): void { this.page = Math.min(this.pageCount, Math.max(1, value)); this.loadAssets(); }
}
