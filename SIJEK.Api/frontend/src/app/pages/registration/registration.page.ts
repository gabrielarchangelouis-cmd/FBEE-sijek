import { Component, signal } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { RouterLink } from '@angular/router';
import { RegistrationsService } from '../../services/registrations.service';

@Component({
  selector: 'app-registration-page',
  standalone: true,
  imports: [ReactiveFormsModule, NgIf, NgFor, RouterLink],
  templateUrl: './registration.page.html',
  styleUrl: './registration.page.css'
})
export class RegistrationPage {
  protected readonly step = signal(0);
  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal(false);
  protected readonly totalSteps = 9;

  protected readonly form: FormGroup;

  constructor(private readonly fb: FormBuilder, private readonly registrations: RegistrationsService) {
    this.form = this.fb.group({
      loan: this.fb.group({
        clientFileNumber: [''],
        loanNumber: [''],
        previousLoanCount: [null],
        interestRate: [null],
        interestRateType: [''],
        isGoodClient: [null],
        lateCount: [null],
        amount: [null, [Validators.required, Validators.min(1)]],
        loanAmount: [null],
        loanStartDate: [''],
        firstPaymentDate: [''],
        loanEndDate: [''],
        durationMonths: [null],
        durationFortnights: [null],
        purpose: ['']
      }),
      creditExtras: this.fb.group({
        garanties: this.fb.array([this.createGarantie()]),
        avaliseurs: this.fb.array([this.createAvaliseur()]),
        proofResidences: this.fb.array([this.createProofResidence()]),
        contractSigned: [false],
        contractDate: [''],
        contractNotes: ['']
      }),
      client: this.fb.group({
        fullName: ['', Validators.required],
        phone: [''],
        address: [''],
        cinNif: ['', Validators.required],
        sex: [''],
        birthDate: [''],
        birthPlace: [''],
        educationLevel: [''],
        nickname: [''],
        maritalStatus: [''],
        profession: [''],
        homeOwnership: [''],
        section: [''],
        locality: [''],
        zone: [''],
        motherName: [''],
        motherAlive: [null],
        childrenCount: [null],
        dependentsCount: [null],
        businessActivity: [''],
        businessSector: [''],
        businessAddress: [''],
        referenceName: [''],
        referenceAddress: [''],
        referencePhone: ['']
      }),
      media: this.fb.group({
        profilePhotoDataUrl: [''],
        idPhotoDataUrl: [''],
        gpsLatitude: [null],
        gpsLongitude: [null]
      }),
      spouse: this.fb.group({
        spouseFullName: [''],
        spouseBirthDate: [''],
        spouseIdNumber: [''],
        spouseBirthPlace: [''],
        spouseProfession: [''],
        spouseActivity: [''],
        spouseAddress: [''],
        spouseSex: [''],
        spouseSince: [''],
        spousePhone: [''],
        clientDeclarationAccepted: [false, Validators.requiredTrue],
        clientDeclarationDate: ['']
      }),
      evaluation: this.fb.group({
        inventoryItems: this.fb.array([this.createInventoryItem()]),
        dailySales: [null],
        weeklySales: [null],
        monthlySales: [null],
        totalInventory: [null],
        otherIncome: [null],
        cashOnHand: [null],
        familyExpenses: [null],
        accountsReceivable: [null],
        otherDebts: [null],
        maxSales: [null],
        avgSales: [null],
        minSales: [null],
        salesCycleEntries: this.fb.array(this.buildSalesCycle())
      }),
      decision: this.fb.group({
        requestedAmount: [null],
        requestedMonths: [null],
        requestedFortnights: [null],
        requestedInstallment: [null],
        decisionStatus: [''],
        recommendedAmount: [null],
        recommendedMonths: [null],
        recommendedInstallment: [null],
        disbursementDate: [''],
        paymentSchedule: [''],
        decisionNotes: [''],
        decisionLocation: [''],
        decisionSignatureName: [''],
        decisionSignatureDate: ['']
      })
    });
  }

  get inventoryItems(): FormArray {
    return this.form.get('evaluation.inventoryItems') as FormArray;
  }

  get salesCycleEntries(): FormArray {
    return this.form.get('evaluation.salesCycleEntries') as FormArray;
  }

  get garanties(): FormArray {
    return this.form.get('creditExtras.garanties') as FormArray;
  }

  get avaliseurs(): FormArray {
    return this.form.get('creditExtras.avaliseurs') as FormArray;
  }

  get proofResidences(): FormArray {
    return this.form.get('creditExtras.proofResidences') as FormArray;
  }

  next(): void {
    if (this.step() < this.totalSteps - 1) {
      this.step.set(this.step() + 1);
    }
  }

  back(): void {
    if (this.step() > 0) {
      this.step.set(this.step() - 1);
    }
  }

  addInventoryItem(): void {
    this.inventoryItems.push(this.createInventoryItem());
  }

  removeInventoryItem(index: number): void {
    if (this.inventoryItems.length > 1) {
      this.inventoryItems.removeAt(index);
    }
  }

  addGarantie(): void {
    this.garanties.push(this.createGarantie());
  }

  removeGarantie(index: number): void {
    if (this.garanties.length > 1) {
      this.garanties.removeAt(index);
    }
  }

  addAvaliseur(): void {
    this.avaliseurs.push(this.createAvaliseur());
  }

  removeAvaliseur(index: number): void {
    if (this.avaliseurs.length > 1) {
      this.avaliseurs.removeAt(index);
    }
  }

  addProofResidence(): void {
    this.proofResidences.push(this.createProofResidence());
  }

  removeProofResidence(index: number): void {
    if (this.proofResidences.length > 1) {
      this.proofResidences.removeAt(index);
    }
  }

  private createInventoryItem(): FormGroup {
    return this.fb.group({
      productName: ['', Validators.required],
      sellPrice: [null],
      buyPrice: [null],
      quantity: [null]
    });
  }

  private createGarantie(): FormGroup {
    return this.fb.group({
      description: ['', Validators.required],
      estimatedValue: [null]
    });
  }

  private createAvaliseur(): FormGroup {
    return this.fb.group({
      fullName: ['', Validators.required],
      phone: ['']
    });
  }

  private createProofResidence(): FormGroup {
    return this.fb.group({
      documentPath: ['']
    });
  }

  private buildSalesCycle(): FormGroup[] {
    const months = [
      'Janv', 'Fev', 'Mas', 'Avril', 'Me', 'Jen',
      'Jiyè', 'Aout', 'Sept', 'Oktob', 'Nov', 'Dec'
    ];
    return months.map((_, index) =>
      this.fb.group({
        month: [index + 1],
        amount: [null]
      })
    );
  }

  submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);
    this.success.set(false);

    const payload = this.toPayload();
    this.registrations.createRegistration(payload).subscribe({
      next: () => {
        this.submitting.set(false);
        this.success.set(true);
        this.step.set(0);
        this.form.reset();
        this.inventoryItems.clear();
        this.inventoryItems.push(this.createInventoryItem());
        this.salesCycleEntries.clear();
        this.buildSalesCycle().forEach(group => this.salesCycleEntries.push(group));
        this.garanties.clear();
        this.garanties.push(this.createGarantie());
        this.avaliseurs.clear();
        this.avaliseurs.push(this.createAvaliseur());
        this.proofResidences.clear();
        this.proofResidences.push(this.createProofResidence());
      },
      error: (err) => {
        const message = err?.error ?? 'Pa kapab voye fòm nan kounye a.';
        this.error.set(typeof message === 'string' ? message : 'Pa kapab voye fòm nan kounye a.');
        this.submitting.set(false);
      }
    });
  }

  async onFileSelected(event: Event, controlName: 'profilePhotoDataUrl' | 'idPhotoDataUrl'): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }
    if (file.size > 4 * 1024 * 1024) {
      this.error.set('Foto a two gwo. Limite: 4MB.');
      input.value = '';
      return;
    }
    try {
      const dataUrl = await this.readFileAsDataUrl(file);
      this.form.get(`media.${controlName}`)?.setValue(dataUrl);
    } catch {
      this.error.set('Pa kapab li foto a kounye a.');
    }
  }

  captureGps(): void {
    if (!navigator.geolocation) {
      this.error.set('Aparey sa pa sipote GPS.');
      return;
    }
    this.error.set(null);
    navigator.geolocation.getCurrentPosition(
      (position) => {
        this.form.get('media.gpsLatitude')?.setValue(position.coords.latitude);
        this.form.get('media.gpsLongitude')?.setValue(position.coords.longitude);
      },
      (err) => {
        this.error.set(err.message || 'Pa kapab pran GPS kounye a.');
      },
      { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
    );
  }

  private readFileAsDataUrl(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => {
        if (typeof reader.result === 'string') {
          resolve(reader.result);
        } else {
          reject(new Error('Invalid file result'));
        }
      };
      reader.onerror = () => reject(reader.error ?? new Error('File read error'));
      reader.readAsDataURL(file);
    });
  }

  private toPayload() {
    const loan = this.form.get('loan')?.value ?? {};
    const creditExtras = this.form.get('creditExtras')?.value ?? {};
    const client = this.form.get('client')?.value ?? {};
    const spouse = this.form.get('spouse')?.value ?? {};
    const evaluation = this.form.get('evaluation')?.value ?? {};
    const decision = this.form.get('decision')?.value ?? {};
    const media = this.form.get('media')?.value ?? {};

    return {
      client: {
        ...client,
        ...spouse,
        profilePhotoDataUrl: media.profilePhotoDataUrl || null,
        idPhotoDataUrl: media.idPhotoDataUrl || null,
        gpsLatitude: media.gpsLatitude ?? null,
        gpsLongitude: media.gpsLongitude ?? null
      },
      creditRequest: {
        ...loan,
        ...decision,
        contractSigned: creditExtras.contractSigned,
        contractDate: creditExtras.contractDate,
        contractNotes: creditExtras.contractNotes,
        clientDeclarationAccepted: spouse.clientDeclarationAccepted,
        clientDeclarationDate: spouse.clientDeclarationDate,
        garanties: creditExtras.garanties ?? [],
        avaliseurs: creditExtras.avaliseurs ?? [],
        proofResidences: creditExtras.proofResidences ?? []
      },
      evaluation: {
        ...evaluation,
        inventoryItems: evaluation.inventoryItems ?? [],
        salesCycleEntries: evaluation.salesCycleEntries ?? []
      }
    };
  }
}
