# TODO - Transfòmasyon Platfòm Bankè SIJEK

## Objektif:
Fè platfòm nan yon sistèm bankè konplè, menm jan ak yon estrikti bank entènasyonal

## nouvo Estrikti Bankè:

### 1. Nouvo Entities (Banking Features)
- [ ] BankAccount - Kont bankè (epay, chèk, depo)
- [ ] Transaction - Transaksyon bankè
- [ ] BankCard - Kat bankè (ATM/Debit)
- [ ] Transfer - Vireman (domestik/entènasyonal)
- [ ] Branch - Branch bank
- [ ] KYCRecord - Dosye KYC (Know Your Customer)
- [ ] AMLRecord - Dosye AML (Anti-Money Laundering)

### 2. Nouvo Enums
- [ ] AccountType (Epay, Chèk, Depo)
- [ ] AccountStatus (Aktif, Fèmen, Bloke)
- [ ] TransactionType (Depo, Retirman, Vireman, Peman)
- [ ] TransactionStatus (Pandan, Fèmen, R、失敗)
- [ ] CardType (ATM, Debit, Kre)
- [ ] CardStatus (Aktif, Bloke, Ekspire)
- [ ] TransferType (Domestik, Entènasyonal)
- [ ] TransferStatus (Pandan, Fèmen, R失敗, Retounen)

### 3. Nouvo DTOs
- [ ] BankAccountDtos
- [ ] TransactionDtos
- [ ] BankCardDtos
- [ ] TransferDtos
- [ ] BranchDtos

### 4. Nouvo Controllers
- [ ] AccountsController - Jesyon kont
- [ ] TransactionsController - Transaksyon
- [ ] CardsController - Jesyon kat
- [ ] TransfersController - Vireman
- [ ] BranchesController - Branch

### 5. SQL Scripts
- [ ] bank_accounts table
- [ ] transactions table
- [ ] bank_cards table
- [ ] transfers table
- [ ] branches table
- [ ] kyc_records table
- [ ] aml_records table

### 6. Frontend Pages
- [ ] accounts.html - Kont bankè
- [ ] transactions.html - Transaksyon
- [ ] cards.html - Kat bankè
- [ ] transfers.html - Vireman
- [ ] branches.html - Branch

## Pwojè:
Pa kòmanse
