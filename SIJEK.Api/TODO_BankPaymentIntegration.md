 # TODO - Entegrasyon Peman Bankè (Sogebank, Moncash, NatCash)

## Objektif:
Pèmetti kliyan peye prè kredi yo nan SIJEK travers:
- Sogebank (vireman bankè)
- Moncash (mobile money)
- NatCash (mobile money)

## Etap Enplemantasyon:

### 1. Kreye PaymentMethod Enum
- [x] `Enums/PaymentMethod.cs` - Sogebank, Moncash, NatCash

### 2. Kreye ExternalPayment Entity
- [x] `Entities/ExternalPayment.cs` - Siveye transaksyon ekstèn

### 3. Kreye ExternalPayment DTOs
- [x] `DTOs/ExternalPaymentDtos.cs` - DTO pou kreye, modifye, ak reponn

### 4. Mizajou PaymentDtos
- [x] `DTOs/PaymentDtos.cs` - Ajoute champs pou metòd peman

### 5. Mizajou PaymentsController
- [x] `Controllers/PaymentsController.cs` 
  - Ajoute endpoints pou:
    - Kreye peman ekstèn
    - Webhook pou Moncash/NatCash
    - Verifye estati peman
    - Vireman Sogebank

### 6. Mizajou ApplicationDbContext
- [x] `Data/ApplicationDbContext.cs` - Ajoute DbSet pou ExternalPayments

### 7. Kreye Frontend Page
- [x] `peman.html` - Paj pou kliyan fè peman
