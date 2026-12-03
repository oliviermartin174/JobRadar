import { Component, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

interface Job { title: string; company: string; location: string; description: string; skills: string[]; }
interface SearchResult { provider: string; isDemo: boolean; jobs: Job[]; }
interface TrendReport { topSkills: { skill: string; mentions: number }[]; jobsAnalysed: number; }

@Component({
  imports: [FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private readonly http = inject(HttpClient);
  protected query = '.NET Angular Developer';
  protected location = 'Paris, France';
  protected readonly result = signal<SearchResult | null>(null);
  protected readonly trends = signal<TrendReport | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal('');

  protected search(): void {
    this.loading.set(true);
    this.error.set('');
    this.trends.set(null);
    const request = { query: this.query, location: this.location, country: 'fr', language: 'fr' };
    this.http.post<SearchResult>('http://localhost:5055/api/jobs/search', request).subscribe({
      next: result => { this.result.set(result); this.loading.set(false); },
      error: () => { this.error.set('Le service local est indisponible. Lancez l’API .NET sur le port 5055.'); this.loading.set(false); },
    });
  }

  protected analyseTrends(): void {
    const request = { query: this.query, location: this.location, country: 'fr', language: 'fr' };
    this.http.post<TrendReport>('http://localhost:5055/api/jobs/trends', request).subscribe({
      next: report => this.trends.set(report),
      error: () => this.error.set('Impossible d’analyser les tendances tant que l’API locale est arrêtée.'),
    });
  }
}
