import { CommonModule, NgClass } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-weather-widget',
  standalone: true,
  imports: [CommonModule, NgClass],
  templateUrl: './weather-widget.component.html',
  styleUrl: './weather-widget.component.css',
})
export class WeatherWidgetComponent {
  city: string = 'Miami, FL, US';
  date: string = new Date().toLocaleDateString();
  currentTemp: number = 21;
  high: number = 2;
  low: number = 7;
  backgroundImage: string = '';

  ngOnInit(): void {
    this.setWeatherBackground();
  }

  weatherIcon(): string {
    if (this.currentTemp > 20) return 'fa-sun-o';
    if (this.currentTemp > 10) return 'fa-cloud';
    return 'fa-snowflake-o';
  }

  setWeatherBackground() {
    if (this.currentTemp > 20) {
      this.backgroundImage = 'url("assets/weather-bg/sunny.jpg")';
    } else if (this.currentTemp > 10) {
      this.backgroundImage = 'url("assets/weather-bg/cloudy.jpg")';
    } else if (this.currentTemp <= 10 && this.currentTemp > 0) {
      this.backgroundImage = 'url("assets/weather-bg/cold.jpg")';
    } else {
      this.backgroundImage = 'url("assets/weather-bg/snow.jpg")';
    }

    // Optional: Later  API, "weather.main" value (Clear, Clouds, Rain, Snow)
  }
}
