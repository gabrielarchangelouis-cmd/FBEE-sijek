import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ReportsService } from '../../services/reports.service';
import { AuthStore } from '../../core/auth.store';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.page.html',
  styleUrl: './home.page.css'
})
export class HomePage {
  downloadingWorkbook = false;

  constructor(
    private readonly reportsService: ReportsService,
    private readonly authStore: AuthStore
  ) {}

  async downloadWorkbook(): Promise<void> {
    if (!this.authStore.isLoggedIn()) {
      alert('Tanpri konekte avan pou telechaje workbook la.');
      return;
    }

    if (this.downloadingWorkbook) return;
    this.downloadingWorkbook = true;

    try {
      const response = await firstValueFrom(this.reportsService.downloadWorkbookComplete());
      ReportsService.downloadResponseToFile(response, 'fbee_workbook_konple.xlsx');
    } catch {
      alert('Nou pa rive telechaje workbook la. Verifye dwa aksè ou ak sesyon ou.');
    } finally {
      this.downloadingWorkbook = false;
    }
  }
}
