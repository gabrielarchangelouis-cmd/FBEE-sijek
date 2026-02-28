import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NgIf, NgFor } from '@angular/common';
import { ClientsService, ClientDto } from '../../services/clients.service';
import { AuthStore } from '../../core/auth.store';

@Component({
  selector: 'app-clients-page',
  standalone: true,
  imports: [RouterLink, NgIf, NgFor],
  templateUrl: './clients.page.html',
  styleUrl: './clients.page.css'
})
export class ClientsPage implements OnInit {
  protected readonly clients = signal<ClientDto[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor(
    private readonly clientsService: ClientsService,
    protected readonly authStore: AuthStore
  ) {}

  ngOnInit(): void {
    if (this.authStore.isLoggedIn()) {
      this.loadClients();
    }
  }

  loadClients(): void {
    this.loading.set(true);
    this.error.set(null);

    this.clientsService.getAll().subscribe({
      next: (clients) => {
        this.clients.set(clients);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Nou pa ka jwenn lis kliyan yo kounye a.');
        this.loading.set(false);
      }
    });
  }

  logout(): void {
    this.authStore.clear();
    this.clients.set([]);
  }

  downloadExcelReport(): void {
    this.clientsService.downloadReportExcel().subscribe({
      next: (blob) => {
        this.triggerDownload(blob, 'rapo_kliyan.xlsx');
      },
      error: () => {
        this.error.set('Nou pa ka telechaje rapò a kounye a.');
      }
    });
  }

  downloadClientPdf(client: ClientDto): void {
    this.clientsService.downloadClientPdf(client.id).subscribe({
      next: (blob) => {
        const name = client.clientCode ? `${client.clientCode}.pdf` : `kliyan_${client.id}.pdf`;
        this.triggerDownload(blob, name);
      },
      error: () => {
        this.error.set('Nou pa ka telechaje fichye kliyan an kounye a.');
      }
    });
  }

  private triggerDownload(blob: Blob, filename: string): void {
    const url = window.URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = filename;
    anchor.click();
    window.URL.revokeObjectURL(url);
  }
}
