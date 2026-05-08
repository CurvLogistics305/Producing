import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/createBusinessClaimDto';
import { GetBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/getBusinessClaimDto';
import { BusinessClaimsService } from 'src/services/components/insurances/business-claims.service';

@Component({
  selector: 'app-business-claim-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './business-claim-selector.component.html',
  styleUrl: './business-claim-selector.component.css'
})
export class BusinessClaimSelectorComponent implements OnInit {
  businessClaims: GetBusinessClaimDto[] = [];
  selectedClaimId: number | null = null;
  isCreatingClaim = false; // Toggle between selection & creation

  // New Claim Data
  newClaim: CreateBusinessClaimDto = {
    claimName: '',
    description: '',
    faxNumber: '',
    contactInfoId: 0 // This will be assigned properly
  };

  @Output() claimSelected = new EventEmitter<GetBusinessClaimDto | CreateBusinessClaimDto>();

  constructor(
    private businessClaimsService: BusinessClaimsService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadBusinessClaims();
  }

  loadBusinessClaims() {
    this.businessClaimsService.getAllBusinessClaims().subscribe({
      next: (claims) => (this.businessClaims = claims),
      error: () => this.toastr.error('Failed to load business claims.'),
    });
  }

  onClaimChange() {
    const claimId = Number(this.selectedClaimId);
    const selectedClaim = this.businessClaims.find(c => c.claimId === claimId);

    if (selectedClaim) {
      this.claimSelected.emit(selectedClaim);
    } else {
      this.toastr.error('Selected business claim could not be found.');
    }
  }

  toggleCreateClaim() {
    this.isCreatingClaim = !this.isCreatingClaim;
  }

  saveNewClaim() {
    if (!this.newClaim.claimName || !this.newClaim.description) {
      this.toastr.error('Claim Name and Description are required.');
      return;
    }

    // ✅ Create a temporary claim object (without an ID)
    const tempClaim: GetBusinessClaimDto = {
      claimId: 0, // No ID yet (will be handled by backend when carrier is submitted)
      claimName: this.newClaim.claimName,
      description: this.newClaim.description,
      faxNumber: this.newClaim.faxNumber,
      contactInfoId: this.newClaim.contactInfoId
    };

    // ✅ Add it to the dropdown list dynamically
    this.businessClaims.push(tempClaim);

    // ✅ Set it as the selected claim
    this.selectedClaimId = tempClaim.claimId;
    this.claimSelected.emit(tempClaim);

    // ✅ Notify user
    this.toastr.success('New Business Claim added for submission.');

    // ✅ Reset form visibility
    this.isCreatingClaim = false;

    // ✅ Clear input fields for next time
    this.newClaim = {
      claimName: '',
      description: '',
      faxNumber: '',
      contactInfoId: 0
    };
  }
}