import { Component, signal, OnInit, Inject, inject } from '@angular/core';
import { WeatherForecast, WeatherService } from './weather.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly weatherService = inject(WeatherService);

  forecasts = signal<WeatherForecast[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.weatherService.getForecast().subscribe({
      next: (data) => {
        this.forecasts.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load weather forecast from Triage.Api.');
        this.loading.set(false);
      },
    });
  }
}