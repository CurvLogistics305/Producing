import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { BehaviorSubject, forkJoin, map, Observable, of, Subject, switchMap, takeUntil, tap, throwError } from 'rxjs';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { UserProfileService } from 'src/services/components/users/user-profile.service';
import { UserService } from 'src/services/shared/user.service';

import { UpdateUserDto } from 'src/DTOs/user/updateUserDto';

import { GetUserDto } from 'src/DTOs/user/getUserDto';

import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

import { ProfileApiService, ProfilePayload } from 'src/services/shared/profile-api.service';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { CreateEmailDto } from 'src/DTOs/contacts/email/createEmailDto';
import { CreatePhoneDto } from 'src/DTOs/contacts/phone/createPhoneDto';
import { UpdateAddressDto } from 'src/DTOs/contacts/address/updateAddressDto';
import { UpdateEmailDto } from 'src/DTOs/contacts/email/updateEmailDto';
import { UpdatePhoneDto } from 'src/DTOs/contacts/phone/updatePhoneDto';
import { ContactInfoSelectorComponent } from 'src/app/components/shared/contact-info-selector/contact-info-selector.component';

@Component({
  selector: 'app-profile-details',
  standalone: true,
  imports: [
    CommonModule,
    ContactInfoSelectorComponent
    //ContactInfoManagerComponent
  ],
  templateUrl: './profile-details.component.html',
  styleUrl: './profile-details.component.css'
})
export class ProfileDetailsComponent implements OnInit, OnDestroy {
  private contactInfoSubject = new BehaviorSubject<GetContactInfoDto | null>(null);
  contactInfo$ = this.contactInfoSubject.asObservable(); // ✅ Observable for reactive updates

  //contactInfo: GetContactInfoDto = this.getDefaultContactInfo();

  user: GetUserDto | null = null; // Store user profile
  private destroy$ = new Subject<void>(); // Manage subscriptions
  isLoading = true;

  stagedProfilePayload: ProfilePayload | null = null; // ✅ Store staged changes

  constructor(private userService: UserService,
    private userProfileService: UserProfileService,
    private profileApiService: ProfileApiService,
    private contactInfoService: ContactInfoService,
    private addressService: AddressService,
    private emailService: EmailService,
    private phoneService: PhoneService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadUserProfile(); // Fetch user profile and contact info on init
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  getDefaultContactInfo(): void {//GetContactInfoDto {
    // return {
    //   contactInfoId: 0,
    //   name: '',
    //   title: '',
    //   nickName: '',
    //   dateOfBirth: null,
    //   addressIds: [],
    //   emailIds: [],
    //   phoneIds: [],
    //   authorId: '',
    //   createdDate: new Date(),
    //   updateAuthorId: '',
    //   lastUpdatedOn: new Date(),
    // };
  }

  private loadUserProfile(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe((currentUser) => {
        if (!currentUser?.userId) {
          this.toastr.error('User ID is not available.');
          this.isLoading = false;
          return;
        }

        this.userProfileService.getUserProfile(currentUser.userId)
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (userProfile) => {
              this.user = userProfile;
              if (userProfile.contactInfoId) {
                this.fetchContactInfo(userProfile.contactInfoId);
              } else {
                this.contactInfoSubject.next(null);
                this.isLoading = false;
              }
            },
            error: () => {
              this.toastr.error('Failed to load user profile.');
              this.isLoading = false;
            },
          });
      });
  }

  private fetchContactInfo(contactInfoId: number): void {
    this.contactInfoService.getContactInfo(contactInfoId)
      .subscribe({
        next: (contactInfo) => {
          console.log("✅ Fetched Contact Info:", contactInfo);  // 🛠 DEBUGGING
          this.contactInfoSubject.next(contactInfo);
          this.isLoading = false;
        },
        error: () => {
          this.toastr.error('Failed to fetch contact information.');
          this.isLoading = false;
        },
      });
  }

  updateUserWithContactInfo(contactInfoId: number): Observable<void> {
    const userId = this.userService.currentUserValue?.userId;

    if (!userId) {
      this.toastr.error('User ID is not available.');
      return throwError(() => new Error('User ID is missing'));
    }

    const updatedUserProfile: UpdateUserDto = {
      firstName: this.userService.currentUserValue?.firstName || '',
      lastName: this.userService.currentUserValue?.lastName || '',
      email: this.userService.currentUserValue?.email || '',
      avatarUrl: this.userService.currentUserValue?.avatarUrl,
      contactInfoId: contactInfoId,
    };

    return this.userService.updateUserProfile(userId, updatedUserProfile).pipe(
      tap(() => {
        this.toastr.success("User profile updated with Contact Info ID.");
        this.contactInfoService.getContactInfo(contactInfoId).subscribe(info => {
          //this.contactInfo = info;
        });
      })
    );
  }

  /** ✅ Step 1: Stage Profile Changes */
  // In ProfileDetailsComponent
  stageProfileChanges(profilePayload: ProfilePayload): void {
    console.log("🚀 Profile Payload Received:", profilePayload);
    this.stagedProfilePayload = profilePayload;

    // Update the ContactInfoSelector with the new contact info
    this.contactInfoSubject.next(profilePayload.contactInfo);
  }

  applyProfileChanges(): void {
    if (!this.stagedProfilePayload) {
      this.toastr.error("No staged changes to submit.");
      return;
    }

    console.log("🚀 Before Fix - Staged Profile Payload:", this.stagedProfilePayload);

    if (this.stagedProfilePayload.contactInfo.contactInfoId === 0) {
      // ✅ Step 1: Create ContactInfo first
      this.profileApiService.createContactInfo(this.stagedProfilePayload.contactInfo).subscribe({
        next: (createdContactInfoId: number) => {
          console.log("✅ Newly Created Contact Info ID:", createdContactInfoId);

          // ✅ Step 2: Update the stagedProfilePayload with the new contactInfoId
          this.stagedProfilePayload!.contactInfo.contactInfoId = createdContactInfoId;

          // ✅ Step 3: Update the user with the new ContactInfoId
          this.updateUserWithContactInfo(createdContactInfoId).subscribe({
            next: () => {
              // ✅ Step 4: Assign the new contactInfoId to related records
              this.assignContactInfoId(createdContactInfoId);

              // ✅ Step 5: Process updates (delete and create/update related records)
              this.deleteAndProcessUpdates();
            },
            error: () => this.toastr.error("Failed to update user profile."),
          });
        },
        error: () => {
          this.toastr.error("Failed to create Contact Info.");
        }
      });

    } else {
      // ✅ ContactInfo already exists, proceed with updates
      const contactInfoId = this.stagedProfilePayload.contactInfo.contactInfoId;

      console.log("🚀 Using Existing ContactInfo ID:", contactInfoId);

      // ✅ Step 1: Assign the existing contactInfoId to related records
      this.assignContactInfoId(contactInfoId);

      // ✅ Step 2: Process updates (delete and create/update related records)
      this.deleteAndProcessUpdates();
    }
  }

  applyProfileChangesOLD(): void {
    if (!this.stagedProfilePayload) {
      this.toastr.error("No staged changes to submit.");
      return;
    }

    console.log("🚀 Before Fix - Staged Profile Payload:", this.stagedProfilePayload);

    if (this.stagedProfilePayload.contactInfo.contactInfoId === 0) {
      // ✅ Step 1: Create ContactInfo first
      this.profileApiService.createContactInfo(this.stagedProfilePayload.contactInfo).subscribe({
        next: (createdContactInfoId: number) => {
          console.log("✅ Newly Created Contact Info ID:", createdContactInfoId);

          // ✅ Step 2: Update the user with new ContactInfoId
          this.updateUserWithContactInfo(createdContactInfoId).subscribe({
            next: () => {
              this.assignContactInfoId(createdContactInfoId);
              this.deleteAndProcessUpdates();
            },
            error: () => this.toastr.error("Failed to update user profile."),
          });
        },
        error: () => {
          this.toastr.error("Failed to create Contact Info.");
        }
      });

    } else {
      // ✅ ContactInfo already exists, proceed with updates
      const contactInfoId = this.stagedProfilePayload.contactInfo.contactInfoId;

      console.log("🚀 Using Existing ContactInfo ID:", contactInfoId);

      this.assignContactInfoId(contactInfoId);

      this.deleteAndProcessUpdates();
    }
  }

  private deleteAndProcessUpdatesOLD(): void {
    if (!this.stagedProfilePayload) return;

    const deletedAddressIds = this.stagedProfilePayload.addresses
      .filter(a => (a as GetAddressDto).isDeleted && !(a as GetAddressDto).isNew)
      .map(a => (a as GetAddressDto).addressId);

    const deletedEmailIds = this.stagedProfilePayload.emails
      .filter(e => (e as GetEmailDto).isDeleted && !(e as GetEmailDto).isNew)
      .map(e => (e as GetEmailDto).emailId);

    const deletedPhoneIds = this.stagedProfilePayload.phones
      .filter(p => (p as GetPhoneDto).isDeleted && !(p as GetPhoneDto).isNew)
      .map(p => (p as GetPhoneDto).phoneId);

    const deleteRequests = [
      ...deletedAddressIds.map(id => this.addressService.deleteAddress(id)),
      ...deletedEmailIds.map(id => this.emailService.deleteEmail(id)),
      ...deletedPhoneIds.map(id => this.phoneService.deletePhone(id))
    ];

    if (deleteRequests.length > 0) {
      console.log("🔥 Deleting records...");
      forkJoin(deleteRequests).subscribe({
        next: () => {
          this.toastr.success("Deleted records successfully.");
          this.processProfileUpdates(); // ✅ Run update only if deletion succeeds
        },
        error: () => this.toastr.error("Failed to delete records before submission.")
      });
    } else {
      console.log("🔥 No deletions, proceeding with updates...");
      this.processProfileUpdates(); // ✅ Skip deletion if nothing needs to be deleted
    }
  }

  private deleteAndProcessUpdates(): void {
    if (!this.stagedProfilePayload) return;

    const deleteRequests = [
      ...this.stagedProfilePayload.addresses
        .filter(a => (a as GetAddressDto).isDeleted && !(a as GetAddressDto).isNew)
        .map(a => this.addressService.deleteAddress((a as GetAddressDto).addressId)),
      ...this.stagedProfilePayload.emails
        .filter(e => (e as GetEmailDto).isDeleted && !(e as GetEmailDto).isNew)
        .map(e => this.emailService.deleteEmail((e as GetEmailDto).emailId)),
      ...this.stagedProfilePayload.phones
        .filter(p => (p as GetPhoneDto).isDeleted && !(p as GetPhoneDto).isNew)
        .map(p => this.phoneService.deletePhone((p as GetPhoneDto).phoneId))
    ];

    if (deleteRequests.length > 0) {
      forkJoin(deleteRequests).subscribe({
        next: () => {
          this.toastr.success("Deleted records successfully.");
          this.processProfileUpdates();
        },
        error: () => this.toastr.error("Failed to delete records before submission.")
      });
    } else {
      this.processProfileUpdates();
    }
  }

  private processProfileUpdatesOLD(): void {
    if (!this.stagedProfilePayload) return;

    const createAddresses = this.stagedProfilePayload.addresses
      .filter(a => (a as GetAddressDto).isNew && !(a as GetAddressDto).isDeleted)
      .map(a => this.addressService.createAddress(this.convertToCreateAddressDto(a as GetAddressDto)));

    const createEmails = this.stagedProfilePayload.emails
      .filter(e => (e as GetEmailDto).isNew && !(e as GetEmailDto).isDeleted)
      .map(e => this.emailService.createEmail(this.convertToCreateEmailDto(e as GetEmailDto)));

    const createPhones = this.stagedProfilePayload.phones
      .filter(p => (p as GetPhoneDto).isNew && !(p as GetPhoneDto).isDeleted)
      .map(p => this.phoneService.createPhone(this.convertToCreatePhoneDto(p as GetPhoneDto)));

    const updateAddresses = this.stagedProfilePayload.addresses
      .filter(a => !(a as GetAddressDto).isDeleted && !(a as GetAddressDto).isNew)
      .map(a => this.addressService.updateAddress((a as GetAddressDto).addressId, this.convertToUpdateAddressDto(a as GetAddressDto)));

    const updateEmails = this.stagedProfilePayload.emails
      .filter(e => !(e as GetEmailDto).isDeleted && !(e as GetEmailDto).isNew)
      .map(e => this.emailService.updateEmail((e as GetEmailDto).emailId, this.convertToUpdateEmailDto(e as GetEmailDto)));

    const updatePhones = this.stagedProfilePayload.phones
      .filter(p => !(p as GetPhoneDto).isDeleted && !(p as GetPhoneDto).isNew)
      .map(p => this.phoneService.updatePhone((p as GetPhoneDto).phoneId, this.convertToUpdatePhoneDto(p as GetPhoneDto)));

    forkJoin([...createAddresses, ...createEmails, ...createPhones, ...updateAddresses, ...updateEmails, ...updatePhones])
      .subscribe({
        next: () => {
          this.toastr.success("Profile updated successfully!");
          this.stagedProfilePayload = null;
        },
        error: () => this.toastr.error("Failed to update profile."),
      });
  }

  private processProfileUpdates(): void {
    if (!this.stagedProfilePayload) return;

    const updateRequests = [
      ...this.stagedProfilePayload.addresses
        .filter(a => !(a as GetAddressDto).isDeleted && !(a as GetAddressDto).isNew)
        .map(a => this.addressService.updateAddress((a as GetAddressDto).addressId, this.convertToUpdateAddressDto(a as GetAddressDto))),
      ...this.stagedProfilePayload.emails
        .filter(e => !(e as GetEmailDto).isDeleted && !(e as GetEmailDto).isNew)
        .map(e => this.emailService.updateEmail((e as GetEmailDto).emailId, this.convertToUpdateEmailDto(e as GetEmailDto))),
      ...this.stagedProfilePayload.phones
        .filter(p => !(p as GetPhoneDto).isDeleted && !(p as GetPhoneDto).isNew)
        .map(p => this.phoneService.updatePhone((p as GetPhoneDto).phoneId, this.convertToUpdatePhoneDto(p as GetPhoneDto)))
    ];

    forkJoin(updateRequests).subscribe({
      next: () => {
        this.toastr.success("Profile updated successfully!");
        this.stagedProfilePayload = null;
      },
      error: () => this.toastr.error("Failed to update profile."),
    });
  }

  //NOTE: Might put them to the contact info store service
  private convertToCreateAddressDto(address: GetAddressDto): CreateAddressDto {
    return {
      line1: address.line1,
      line2: address.line2,
      city: address.city,
      state: address.state,
      zip: address.zip,
      lon: address.lon,
      lat: address.lat,
      type: address.type,
      isPrimary: address.isPrimary,
      countryId: address.countryId,
      contactInfoId: address.contactInfoId,
      customerId: null,
      carrierId: null
    };
  }

  private convertToUpdateAddressDto(address: GetAddressDto): UpdateAddressDto {
    return { ...this.convertToCreateAddressDto(address) };
  }

  private convertToCreateEmailDto(email: GetEmailDto): CreateEmailDto {
    return {
      emailAddress: email.emailAddress,
      type: email.type,
      isPrimary: email.isPrimary,
      contactInfoId: email.contactInfoId,
      customerId: null,
      carrierId: null
    };
  }

  private convertToUpdateEmailDto(email: GetEmailDto): UpdateEmailDto {
    return { ...this.convertToCreateEmailDto(email) };
  }

  private convertToCreatePhoneDto(phone: GetPhoneDto): CreatePhoneDto {
    return {
      number: phone.number,
      extension: phone.extension,
      type: phone.type,
      isPrimary: phone.isPrimary,
      countryId: phone.countryId,
      contactInfoId: phone.contactInfoId,
      customerId: null,
      carrierId: null
    };
  }

  private convertToUpdatePhoneDto(phone: GetPhoneDto): UpdatePhoneDto {
    return { ...this.convertToCreatePhoneDto(phone) };
  }

  handleProfilePrepared(profilePayload: ProfilePayload): void {
    console.log("🚀 Profile Payload Received in ProfileDetailsComponent:", profilePayload);
    this.stagedProfilePayload = profilePayload;
  }

  submitProfile(): void {
    if (!this.stagedProfilePayload) {
      this.toastr.error("No contact info prepared for submission.");
      return;
    }

    console.log("🚀 Before Fix - Staged Profile Payload:", this.stagedProfilePayload);

    if (this.stagedProfilePayload.contactInfo.contactInfoId === 0) {
      // ✅ Step 1: Create ContactInfo first
      this.profileApiService.createContactInfo(this.stagedProfilePayload.contactInfo).subscribe({
        next: (createdContactInfoId: number) => {
          console.log("✅ Newly Created Contact Info ID:", createdContactInfoId);

          // ✅ Step 2: Assign the new `contactInfoId` to all related records
          this.assignContactInfoId(createdContactInfoId);

          // ✅ Step 3: Now submit the profile (ensuring `contactInfoId` is set)
          console.log("✅ Updated Data Before Submission:", this.stagedProfilePayload);

          this.profileApiService.submitProfile(this.stagedProfilePayload!).subscribe({
            next: () => {
              this.toastr.success("Profile updated successfully!");
            },
            error: () => {
              this.toastr.error("Failed to update profile.");
            }
          });

        },
        error: () => {
          this.toastr.error("Failed to create Contact Info.");
        }
      });

    } else {
      // ✅ ContactInfo already exists, ensure the correct `contactInfoId` is assigned
      const contactInfoId = this.stagedProfilePayload.contactInfo.contactInfoId;

      console.log("🚀 Using Existing ContactInfo ID:", contactInfoId);

      this.assignContactInfoId(contactInfoId);

      console.log("✅ Updated Existing ContactInfo Data Before Submission:", this.stagedProfilePayload);

      this.profileApiService.submitProfile(this.stagedProfilePayload).subscribe({
        next: () => {
          this.toastr.success("Profile updated successfully!");
        },
        error: () => {
          this.toastr.error("Failed to update profile.");
        }
      });
    }
  }

  /** ✅ Handle Contact Info Selection */
  handleContactInfoSelected(contactInfo: GetContactInfoDto | null): void {
    if (contactInfo) {
      // Store the selected/created contact info
      this.stagedProfilePayload = {
        contactInfo: contactInfo,
        addresses: [], // Populate these if needed
        emails: [],    // Populate these if needed
        phones: []     // Populate these if needed
      };

      // Update the user's contactInfoId
      this.updateUserWithContactInfo(contactInfo.contactInfoId).subscribe({
        next: () => {
          this.toastr.success("Contact Info ID updated in user profile.");
        },
        error: () => {
          this.toastr.error("Failed to update user profile with Contact Info ID.");
        }
      });
    } else {
      // Reset the staged contact info if null is emitted
      this.stagedProfilePayload = null;
    }
  }

  private assignContactInfoId(contactInfoId: number): void {
    console.log("✅ Assigning ContactInfoId:", contactInfoId);

    this.stagedProfilePayload!.contactInfo.contactInfoId = contactInfoId;

    this.stagedProfilePayload!.addresses.forEach(a => {
      a.contactInfoId = contactInfoId;
      console.log("✅ Updated Address ContactInfoId:", a);
    });

    this.stagedProfilePayload!.emails.forEach(e => {
      e.contactInfoId = contactInfoId;
      console.log("✅ Updated Email ContactInfoId:", e);
    });

    this.stagedProfilePayload!.phones.forEach(p => {
      p.contactInfoId = contactInfoId;
      console.log("✅ Updated Phone ContactInfoId:", p);
    });
  }
}  