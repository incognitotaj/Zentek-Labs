import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpErrorResponse } from '@angular/common/http';
import { ProductService } from '../../../core/services/product.service';
import { Product, COLOUR_OPTIONS } from '../../../core/models/product.model';

@Component({
  selector: 'app-create-product-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
  ],
  templateUrl: './create-product-dialog.component.html',
  styleUrl: './create-product-dialog.component.scss',
})
export class CreateProductDialogComponent {
  private fb = inject(FormBuilder);
  private productService = inject(ProductService);
  private dialogRef = inject<MatDialogRef<CreateProductDialogComponent, Product>>(MatDialogRef);
  private snackBar = inject(MatSnackBar);

  loading = signal(false);
  readonly colours = COLOUR_OPTIONS;

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
    price: [null as unknown as number, [Validators.required, Validators.min(0.01)]],
    colour: ['', [Validators.required]],
  });

  selectColour(colour: string): void {
    this.form.controls.colour.setValue(colour);
    this.form.controls.colour.markAsTouched();
  }

  onSubmit(): void {
    if (this.form.invalid || this.loading()) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.productService.create(this.form.getRawValue()).subscribe({
      next: (product) => {
        this.loading.set(false);
        this.snackBar.open('Product created successfully!', 'Close', {
          duration: 3000,
          panelClass: 'snack-success',
        });
        this.dialogRef.close(product);
      },
      error: (err: HttpErrorResponse) => {
        this.loading.set(false);
        const errors: string[] = err.error?.errors ?? [];
        const message = errors.length
          ? errors.join(' ')
          : err.error?.message ?? 'Failed to create product.';
        this.snackBar.open(message, 'Dismiss', {
          duration: 5000,
          panelClass: 'snack-error',
        });
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
