import { Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CreateCostDto } from 'src/DTOs/payments/costs/createCostDto';
import { GetCostDto } from 'src/DTOs/payments/costs/getCostDto';
import { CostsService } from 'src/services/components/costs/costs.service';
import { CostLineItemSelectorComponent } from './cost-line-item-selector/cost-line-item-selector.component';
import { FormsModule } from '@angular/forms';
import { CommonModule, NgFor } from '@angular/common';
import { Toast, ToastrService } from 'ngx-toastr';
import { GetCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/getCostLineItemDto';
import { CostLineItemsService } from 'src/services/components/costs/cost-line-items.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-cost-selector',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgFor,
    CostLineItemSelectorComponent
  ],
  templateUrl: './cost-selector.component.html',
  styleUrl: './cost-selector.component.css'
})
export class CostSelectorComponent implements OnInit {
  costs: GetCostDto[] = [];
  selectedCostIds: number[] = [];
  costLineItemsMap: Record<number, GetCostLineItemDto[]> = {};

  @ViewChild(CostLineItemSelectorComponent)
  costLineItemSelector!: CostLineItemSelectorComponent;

  isCreatingCost = false;

  isLineItemFormActive = false;

  newCost: CreateCostDto = {
    type: '',
    notes: '',
    subTotal: 0,
    // totalTax: 0,
    amount: 0,
    totalAmount: 0,
    billable: false,
    description: '',
    costLineItemIds: [],
  };

  @Output() costSelected = new EventEmitter<number>();
  @Output() newCostCreated = new EventEmitter<GetCostDto>();

  constructor(
    private costService: CostsService,
    private costLineItemService: CostLineItemsService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadCosts();
  }

  loadCosts(): void {
    this.costService.getCosts().subscribe({
      next: (costs) => (this.costs = costs),
      error: () => this.toastr.error('Failed to load costs!'),
    });
  }

  // toggleCostCreation(): void {
  //   this.isCreatingCost = !this.isCreatingCost;
  //   if (this.isCreatingCost) {
  //     this.resetNewCost();
  //   }
  // }
  toggleCreateCost(): void {
    this.isCreatingCost = !this.isCreatingCost;
  }

  toggleCostSelection(costId: number): void {
    if (this.selectedCostIds.includes(costId)) {
      this.selectedCostIds = this.selectedCostIds.filter(id => id !== costId);
    } else {
      this.selectedCostIds.push(costId);
      this.costSelected.emit(costId);
      this.loadLineItemsForCost(costId);
    }
  }

  loadLineItemsForCost(costId: number): void {
    if (!costId || costId <= 0) return;

    this.costLineItemService.getCostLineItemsByCostId(costId).subscribe({
      next: (lineItems) => this.costLineItemsMap[costId] = lineItems,
      error: () => this.toastr.warning(`No line items found for Cost #${costId}`),
    });
  }

  updateSelectedLineItems(lineItemIds: number[]): void {
    this.newCost.costLineItemIds = lineItemIds;
  }

  isFormValid(): boolean {
    return (
      this.newCost.type.trim() !== '' &&
      this.newCost.amount > 0 &&
      this.newCost.description.trim() !== ''
    );
  }

  submitNewCost(): void {
    if (this.isFormValid()) {
      this.costService.createCost(this.newCost).subscribe({
        next: (createdCost) => {
          const createdCostId = createdCost.costId;
          this.costs.push(createdCost);
          this.costSelected.emit(createdCostId);
          this.newCostCreated.emit(createdCost);
          this.selectedCostIds.push(createdCostId); // ✅ Auto-select

          const stagedLineItems = this.costLineItemSelector?.getStagedItems() ?? [];

          if (stagedLineItems.length > 0) {
            const saveAll = stagedLineItems.map(item => {
              item.costId = createdCostId;
              return this.costLineItemService.createCostLineItem(item);
            });

            forkJoin(saveAll).subscribe({
              next: () => {
                this.toastr.success('Cost and line items saved!');
                this.costLineItemSelector?.clearStagedItems();
                this.loadLineItemsForCost(createdCostId);
                this.resetNewCost();
                this.isCreatingCost = false; // ✅ Dismiss form
              },
              error: () => this.toastr.error('Failed to save line items!')
            });
          } else {
            this.toastr.success('Cost submitted successfully!');
            this.loadLineItemsForCost(createdCostId);
            this.resetNewCost();
            this.isCreatingCost = false; // ✅ Dismiss form
          }
        },
        error: () => this.toastr.error('Failed to create cost.')
      });
    }
  }

  private resetNewCost(): void {
    this.newCost = {
      type: '',
      notes: '',
      subTotal: 0,
      // totalTax: 0,
      amount: 0,
      totalAmount: 0,
      billable: false,
      description: '',
      costLineItemIds: [],
    };
  }
}