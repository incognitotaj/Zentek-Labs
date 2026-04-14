import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ProductService } from '../../../core/services/product.service';
import { Product, COLOUR_OPTIONS } from '../../../core/models/product.model';
import { CreateProductDialogComponent } from '../create-product-dialog/create-product-dialog.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
  ],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent implements OnInit {
  readonly colours = ['All', ...COLOUR_OPTIONS];
  selectedColour = 'All';
  products = signal<Product[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  get filteredCount(): number { return this.products().length; }

  constructor(
    private productService: ProductService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  setColour(colour: string): void {
    if (this.selectedColour === colour) return;
    this.selectedColour = colour;
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading.set(true);
    this.error.set(null);

    const colour = this.selectedColour === 'All' ? undefined : this.selectedColour;
    this.productService.getAll(colour).subscribe({
      next: (data) => {
        this.products.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load products. Please try again.');
        this.loading.set(false);
      },
    });
  }

  openCreateDialog(): void {
    const ref = this.dialog.open(CreateProductDialogComponent, {
      width: '520px',
      maxWidth: '95vw',
      panelClass: 'product-dialog-panel',
      disableClose: false,
    });

    ref.afterClosed().subscribe((result: Product | undefined) => {
      if (result) {
        this.loadProducts();
      }
    });
  }

  getColourStyle(colour: string): string {
    return colour.toLowerCase();
  }

  trackById(_: number, item: Product): string {
    return item.id;
  }
}
