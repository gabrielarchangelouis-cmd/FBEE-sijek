import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_BASE_URL } from '../core/api.config';
import { CreateClientDto } from './types';

export interface CreateCreditRequestDto {
  clientId?: number;
  amount: number;
  clientFileNumber?: string | null;
  loanNumber?: string | null;
  previousLoanCount?: number | null;
  interestRate?: number | null;
  interestRateType?: string | null;
  isGoodClient?: boolean | null;
  lateCount?: number | null;
  loanAmount?: number | null;
  loanStartDate?: string | null;
  firstPaymentDate?: string | null;
  loanEndDate?: string | null;
  durationMonths?: number | null;
  durationFortnights?: number | null;
  purpose?: string | null;
  status?: string | null;
  requestedAmount?: number | null;
  requestedMonths?: number | null;
  requestedFortnights?: number | null;
  requestedInstallment?: number | null;
  decisionStatus?: string | null;
  recommendedAmount?: number | null;
  recommendedMonths?: number | null;
  recommendedInstallment?: number | null;
  disbursementDate?: string | null;
  paymentSchedule?: string | null;
  decisionNotes?: string | null;
  clientDeclarationAccepted?: boolean | null;
  clientDeclarationDate?: string | null;
  decisionLocation?: string | null;
  decisionSignatureName?: string | null;
  decisionSignatureDate?: string | null;
  contractSigned?: boolean | null;
  contractDate?: string | null;
  contractNotes?: string | null;
  garanties: { description: string; estimatedValue?: number | null }[];
  avaliseurs: { fullName: string; phone?: string | null }[];
  proofResidences: { documentPath?: string | null }[];
}

export interface CreditEvaluationDto {
  dailySales?: number | null;
  weeklySales?: number | null;
  monthlySales?: number | null;
  totalInventory?: number | null;
  otherIncome?: number | null;
  cashOnHand?: number | null;
  familyExpenses?: number | null;
  accountsReceivable?: number | null;
  otherDebts?: number | null;
  maxSales?: number | null;
  avgSales?: number | null;
  minSales?: number | null;
  inventoryItems: {
    productName: string;
    sellPrice?: number | null;
    buyPrice?: number | null;
    quantity?: number | null;
  }[];
  salesCycleEntries: {
    month: number;
    amount?: number | null;
  }[];
}

export interface CreateRegistrationDto {
  client: CreateClientDto;
  creditRequest: CreateCreditRequestDto;
  evaluation: CreditEvaluationDto;
}

@Injectable({ providedIn: 'root' })
export class RegistrationsService {
  constructor(private readonly http: HttpClient) {}

  createRegistration(payload: CreateRegistrationDto) {
    return this.http.post(`${API_BASE_URL}/registrations`, payload);
  }
}
