import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { QuickBooksTokenService } from 'src/services/quickbooks/quickbooks-token.service';
// templateUrl: './quickbooks-callback.component.html',
// styleUrl: './quickbooks-callback.component.css'
@Component({
  selector: 'app-quickbooks-callback',
  template: '<p>Loading...</p>'

})
export class QuickbooksCallbackComponent implements OnInit {
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private quickBooksTokenService: QuickBooksTokenService
  ) { }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const accessToken = params['accessToken'];
      const refreshToken = params['refreshToken'];
      const realmId = params['realmId'];

      console.log('Callback Params:', params); // Log the received params

      if (accessToken && refreshToken && realmId) {
        this.quickBooksTokenService.setToken(accessToken);
        this.quickBooksTokenService.setRefreshToken(refreshToken);
        this.quickBooksTokenService.setRealmId(realmId);

        console.log('Tokens set, redirecting to QuickBooks component'); // Log token storage

        // Redirect to QuickBooks component
        this.router.navigate(['/quickbooks']);
      } else {
        // Handle error
        console.error('Error: Missing tokens or realmId');
      }
    });
  }
}
