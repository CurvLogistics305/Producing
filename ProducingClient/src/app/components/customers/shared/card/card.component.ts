import { Component, Input } from '@angular/core';

//NOTE: TO BE DELETED AS A COMPONENT
@Component({
  selector: 'app-card',
  standalone: true,
  imports: [],
  templateUrl: './card.component.html',
  styleUrl: './card.component.css',
})
export class CardComponent {
  @Input() title: string = '';
}
