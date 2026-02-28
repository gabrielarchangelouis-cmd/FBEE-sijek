import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:geolocator/geolocator.dart';
import 'package:image_picker/image_picker.dart';

import 'api_service.dart';
import 'offline_queue_service.dart';
import 'session.dart';

class RegistrationScreen extends StatefulWidget {
  const RegistrationScreen({super.key});

  @override
  State<RegistrationScreen> createState() => _RegistrationScreenState();
}

class _RegistrationScreenState extends State<RegistrationScreen> {
  final _api = ApiService();
  final _offlineQueue = OfflineQueueService();
  final _imagePicker = ImagePicker();

  int _step = 0;
  bool _submitting = false;
  bool _syncing = false;
  int _offlineCount = 0;
  String? _status;

  String? _profilePhotoDataUrl;
  String? _idPhotoDataUrl;
  double? _gpsLatitude;
  double? _gpsLongitude;

  final _lastName = TextEditingController();
  final _firstName = TextEditingController();
  final _birthDate = TextEditingController();
  final _birthPlace = TextEditingController();
  final _address = TextEditingController();
  final _businessAddress = TextEditingController();
  final _clientFileNumber = TextEditingController();
  final _amount = TextEditingController();

  final _loanNumber = TextEditingController();
  final _previousLoanCount = TextEditingController();
  final _interestRate = TextEditingController();
  final _interestRateType = TextEditingController();
  final _loanStartDate = TextEditingController();
  final _firstPaymentDate = TextEditingController();
  final _loanEndDate = TextEditingController();
  final _durationMonths = TextEditingController();
  final _purpose = TextEditingController();
  final _guaranteeDescription = TextEditingController();
  final _guaranteeEstimatedValue = TextEditingController();
  final _coSignerName = TextEditingController();
  final _coSignerPhone = TextEditingController();
  final _proofResidencePath = TextEditingController();

  final _coSigner2Name = TextEditingController();
  final _coSigner2Phone = TextEditingController();
  final _coSignerAddress = TextEditingController();
  final _coSignerIdNumber = TextEditingController();

  final _dailySales = TextEditingController();
  final _weeklySales = TextEditingController();
  final _monthlySales = TextEditingController();
  final _otherIncome = TextEditingController();
  final _familyExpenses = TextEditingController();
  final _totalInventory = TextEditingController();
  final _cashOnHand = TextEditingController();
  final _accountsReceivable = TextEditingController();
  final _otherDebts = TextEditingController();

  final _proofResidencePath2 = TextEditingController();
  final _proofResidenceNotes = TextEditingController();

  final _decisionLocation = TextEditingController();
  final _decisionSignatureName = TextEditingController();
  final _decisionSignatureDate = TextEditingController();
  final _contractDate = TextEditingController();
  final _paymentSchedule = TextEditingController();
  final _contractNotes = TextEditingController();
  bool _clientDeclarationAccepted = false;
  bool _contractSigned = false;

  static const _stepTitles = [
    'Enfòmasyon Debaz Kliyan',
    'Kontinite Fòmil ak Garanti Kredi a',
    'Fòmil Angajman Avalizè Kredi - A',
    'Fòmil Enfòmasyon sou Kliyan an ak Kredi li (Evalyasyon)',
    'Fòmil Prèv Kote Kliyan an Rete',
    'Kontra Rekonesans Dèt',
  ];

  @override
  void initState() {
    super.initState();
    _refreshOfflineCount();
  }

  @override
  void dispose() {
    for (final controller in [
      _lastName,
      _firstName,
      _birthDate,
      _birthPlace,
      _address,
      _businessAddress,
      _clientFileNumber,
      _amount,
      _loanNumber,
      _previousLoanCount,
      _interestRate,
      _interestRateType,
      _loanStartDate,
      _firstPaymentDate,
      _loanEndDate,
      _durationMonths,
      _purpose,
      _guaranteeDescription,
      _guaranteeEstimatedValue,
      _coSignerName,
      _coSignerPhone,
      _proofResidencePath,
      _coSigner2Name,
      _coSigner2Phone,
      _coSignerAddress,
      _coSignerIdNumber,
      _dailySales,
      _weeklySales,
      _monthlySales,
      _otherIncome,
      _familyExpenses,
      _totalInventory,
      _cashOnHand,
      _accountsReceivable,
      _otherDebts,
      _proofResidencePath2,
      _proofResidenceNotes,
      _decisionLocation,
      _decisionSignatureName,
      _decisionSignatureDate,
      _contractDate,
      _paymentSchedule,
      _contractNotes,
    ]) {
      controller.dispose();
    }
    super.dispose();
  }

  Future<void> _refreshOfflineCount() async {
    final count = await _offlineQueue.count();
    if (!mounted) return;
    setState(() => _offlineCount = count);
  }

  Future<void> _syncOffline() async {
    if (_syncing || _submitting) return;
    if (!Session.isAgent) {
      setState(() => _status = 'Se sèlman ajan ki ka senkwonize done yo.');
      return;
    }

    setState(() {
      _syncing = true;
      _status = null;
    });

    final result = await _offlineQueue.sync(_api);
    await _refreshOfflineCount();

    if (!mounted) return;
    setState(() {
      _syncing = false;
      _status = 'Senkronizasyon fini: ${result['sent'] ?? 0} voye, ${result['remaining'] ?? 0} rete offline.';
    });
  }

  Future<void> _capturePhoto({required bool idCard}) async {
    try {
      final picked = await _imagePicker.pickImage(
        source: ImageSource.camera,
        imageQuality: 75,
        maxWidth: 1280,
      );
      if (picked == null) return;

      final bytes = await picked.readAsBytes();
      if (bytes.length > 4 * 1024 * 1024) {
        setState(() {
          _status = idCard
              ? 'Foto pyes la two gwo. Limite: 4MB.'
              : 'Foto kliyan an two gwo. Limite: 4MB.';
        });
        return;
      }

      final ext = picked.name.toLowerCase().endsWith('.png') ? 'png' : 'jpeg';
      final dataUrl = 'data:image/$ext;base64,${base64Encode(bytes)}';

      if (!mounted) return;
      setState(() {
        if (idCard) {
          _idPhotoDataUrl = dataUrl;
        } else {
          _profilePhotoDataUrl = dataUrl;
        }
      });
    } catch (_) {
      if (!mounted) return;
      setState(() => _status = 'Gen yon pwoblèm ak foto a.');
    }
  }

  Future<void> _captureGps() async {
    try {
      final serviceEnabled = await Geolocator.isLocationServiceEnabled();
      if (!serviceEnabled) {
        setState(() => _status = 'GPS pa aktive sou aparey la.');
        return;
      }

      var permission = await Geolocator.checkPermission();
      if (permission == LocationPermission.denied) {
        permission = await Geolocator.requestPermission();
      }
      if (permission == LocationPermission.denied || permission == LocationPermission.deniedForever) {
        setState(() => _status = 'GPS pa disponib.');
        return;
      }

      final pos = await Geolocator.getCurrentPosition(desiredAccuracy: LocationAccuracy.high);
      if (!mounted) return;
      setState(() {
        _gpsLatitude = pos.latitude;
        _gpsLongitude = pos.longitude;
        _status = 'GPS pran: ${pos.latitude.toStringAsFixed(6)}, ${pos.longitude.toStringAsFixed(6)}';
      });
    } catch (_) {
      if (!mounted) return;
      setState(() => _status = 'GPS pa disponib.');
    }
  }

  int? _parseInt(String value) => value.trim().isEmpty ? null : int.tryParse(value.trim());
  double? _parseDouble(String value) => value.trim().isEmpty ? null : double.tryParse(value.trim());
  String? _parseDate(String value) => value.trim().isEmpty ? null : value.trim();

  Future<void> _pickDate(TextEditingController controller) async {
    final now = DateTime.now();
    DateTime initialDate = now;
    final parsed = DateTime.tryParse(controller.text.trim());
    if (parsed != null) {
      initialDate = parsed;
    }

    final picked = await showDatePicker(
      context: context,
      initialDate: initialDate,
      firstDate: DateTime(1950),
      lastDate: DateTime(now.year + 10),
    );
    if (picked == null) return;
    controller.text = picked.toIso8601String().split('T').first;
  }

  Future<void> _submit() async {
    final fullName = '${_lastName.text.trim()} ${_firstName.text.trim()}'.trim();
    final birthDate = _birthDate.text.trim();
    final amount = _parseDouble(_amount.text) ?? 0;

    if (fullName.isEmpty || birthDate.isEmpty || amount <= 0) {
      setState(() => _status = 'Verifye non, dat nesans, ak montan pre a.');
      return;
    }

    if (!Session.isAgent) {
      setState(() => _status = 'Se sèlman ajan ki gen dwa ranpli fòmil la.');
      return;
    }

    final guaranteeDescription = _guaranteeDescription.text.trim();
    final coSignerName = _coSignerName.text.trim();
    final coSigner2Name = _coSigner2Name.text.trim();
    final proofResidencePath = _proofResidencePath.text.trim();
    final proofResidencePath2 = _proofResidencePath2.text.trim();
    final proofResidenceNotes = _proofResidenceNotes.text.trim();
    final coSignerMeta = [_coSignerAddress.text.trim(), _coSignerIdNumber.text.trim()]
        .where((e) => e.isNotEmpty)
        .join(' | ');

    final contractNotes = [
      _contractNotes.text.trim().isEmpty ? null : _contractNotes.text.trim(),
      coSignerMeta.isEmpty ? null : 'Detay avalize: $coSignerMeta',
    ].whereType<String>().join(' | ');

    final payload = {
      'client': {
        'fullName': fullName,
        'birthDate': birthDate,
        'birthPlace': _birthPlace.text.trim().isEmpty ? null : _birthPlace.text.trim(),
        'address': _address.text.trim().isEmpty ? null : _address.text.trim(),
        'businessAddress': _businessAddress.text.trim().isEmpty ? null : _businessAddress.text.trim(),
        'profilePhotoDataUrl': _profilePhotoDataUrl,
        'idPhotoDataUrl': _idPhotoDataUrl,
        'gpsLatitude': _gpsLatitude,
        'gpsLongitude': _gpsLongitude,
      },
      'creditRequest': {
        'amount': amount,
        'clientFileNumber': _clientFileNumber.text.trim().isEmpty ? null : _clientFileNumber.text.trim(),
        'loanNumber': _loanNumber.text.trim().isEmpty ? null : _loanNumber.text.trim(),
        'previousLoanCount': _parseInt(_previousLoanCount.text),
        'interestRate': _parseDouble(_interestRate.text),
        'interestRateType': _interestRateType.text.trim().isEmpty ? null : _interestRateType.text.trim(),
        'loanStartDate': _parseDate(_loanStartDate.text),
        'firstPaymentDate': _parseDate(_firstPaymentDate.text),
        'loanEndDate': _parseDate(_loanEndDate.text),
        'durationMonths': _parseInt(_durationMonths.text),
        'purpose': _purpose.text.trim().isEmpty ? null : _purpose.text.trim(),
        'paymentSchedule': _paymentSchedule.text.trim().isEmpty ? null : _paymentSchedule.text.trim(),
        'decisionLocation': _decisionLocation.text.trim().isEmpty ? null : _decisionLocation.text.trim(),
        'decisionSignatureName':
            _decisionSignatureName.text.trim().isEmpty ? null : _decisionSignatureName.text.trim(),
        'decisionSignatureDate': _parseDate(_decisionSignatureDate.text),
        'clientDeclarationAccepted': _clientDeclarationAccepted,
        'clientDeclarationDate': _clientDeclarationAccepted ? DateTime.now().toIso8601String() : null,
        'contractSigned': _contractSigned,
        'contractDate': _parseDate(_contractDate.text),
        'contractNotes': contractNotes.isEmpty ? null : contractNotes,
        'status': 'An etid',
        'garanties': guaranteeDescription.isEmpty
            ? <Map<String, dynamic>>[]
            : [
                {
                  'description': guaranteeDescription,
                  'estimatedValue': _parseDouble(_guaranteeEstimatedValue.text),
                }
              ],
        'avaliseurs': [
          if (coSignerName.isNotEmpty)
            {
              'fullName': coSignerName,
              'phone': _coSignerPhone.text.trim().isEmpty ? null : _coSignerPhone.text.trim(),
            },
          if (coSigner2Name.isNotEmpty)
            {
              'fullName': coSigner2Name,
              'phone': _coSigner2Phone.text.trim().isEmpty ? null : _coSigner2Phone.text.trim(),
            }
        ],
        'proofResidences': [
          if (proofResidencePath.isNotEmpty) {'documentPath': proofResidencePath},
          if (proofResidencePath2.isNotEmpty) {'documentPath': proofResidencePath2},
          if (proofResidenceNotes.isNotEmpty) {'documentPath': proofResidenceNotes},
        ],
      },
      'evaluation': {
        'dailySales': _parseDouble(_dailySales.text),
        'weeklySales': _parseDouble(_weeklySales.text),
        'monthlySales': _parseDouble(_monthlySales.text),
        'totalInventory': _parseDouble(_totalInventory.text),
        'otherIncome': _parseDouble(_otherIncome.text),
        'cashOnHand': _parseDouble(_cashOnHand.text),
        'familyExpenses': _parseDouble(_familyExpenses.text),
        'accountsReceivable': _parseDouble(_accountsReceivable.text),
        'otherDebts': _parseDouble(_otherDebts.text),
        'inventoryItems': <Map<String, dynamic>>[],
        'salesCycleEntries': <Map<String, dynamic>>[],
      }
    };

    setState(() {
      _submitting = true;
      _status = 'Ap voye...';
    });

    final result = await _api.createRegistration(payload);
    if (!mounted) return;

    if (result['ok'] == true) {
      setState(() {
        _submitting = false;
        _status = 'Kliyan anrejistre ak siksè.';
      });
      _resetForm();
      return;
    }

    if (result['offline'] == true) {
      await _offlineQueue.enqueue(payload);
      await _refreshOfflineCount();
      setState(() {
        _submitting = false;
        _status = 'Pa gen rezo, fom nan sove offline.';
      });
      _resetForm();
      return;
    }

    setState(() {
      _submitting = false;
      _status = result['message']?.toString() ?? 'Anrejistreman an pa pase.';
    });
  }

  void _resetForm() {
    for (final controller in [
      _lastName,
      _firstName,
      _birthDate,
      _birthPlace,
      _address,
      _businessAddress,
      _clientFileNumber,
      _amount,
      _loanNumber,
      _previousLoanCount,
      _interestRate,
      _interestRateType,
      _loanStartDate,
      _firstPaymentDate,
      _loanEndDate,
      _durationMonths,
      _purpose,
      _guaranteeDescription,
      _guaranteeEstimatedValue,
      _coSignerName,
      _coSignerPhone,
      _proofResidencePath,
      _coSigner2Name,
      _coSigner2Phone,
      _coSignerAddress,
      _coSignerIdNumber,
      _dailySales,
      _weeklySales,
      _monthlySales,
      _otherIncome,
      _familyExpenses,
      _totalInventory,
      _cashOnHand,
      _accountsReceivable,
      _otherDebts,
      _proofResidencePath2,
      _proofResidenceNotes,
      _decisionLocation,
      _decisionSignatureName,
      _decisionSignatureDate,
      _contractDate,
      _paymentSchedule,
      _contractNotes,
    ]) {
      controller.clear();
    }
    _clientDeclarationAccepted = false;
    _contractSigned = false;
    _profilePhotoDataUrl = null;
    _idPhotoDataUrl = null;
    _gpsLatitude = null;
    _gpsLongitude = null;
    _step = 0;
  }

  Widget _field(
    TextEditingController controller,
    String label, {
    TextInputType? type,
    String? hint,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: TextField(
        controller: controller,
        keyboardType: type,
        decoration: InputDecoration(labelText: label, hintText: hint),
      ),
    );
  }

  Widget _dateField(TextEditingController controller, String label) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 12),
      child: TextField(
        controller: controller,
        readOnly: true,
        onTap: () => _pickDate(controller),
        decoration: InputDecoration(
          labelText: label,
          hintText: 'YYYY-MM-DD',
          suffixIcon: const Icon(Icons.calendar_month),
        ),
      ),
    );
  }

  Widget _navButtons({required bool last}) {
    return Padding(
      padding: const EdgeInsets.only(top: 8),
      child: Row(
        children: [
          if (_step > 0)
            OutlinedButton(
              onPressed: _submitting ? null : () => setState(() => _step -= 1),
              child: const Text('Retounen'),
            ),
          if (_step > 0) const SizedBox(width: 10),
          Expanded(
            child: ElevatedButton(
              onPressed: _submitting
                  ? null
                  : (last ? _submit : () => setState(() => _step += 1)),
              child: Text(last ? 'Anrejistre kliyan' : 'Swivan'),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildPane() {
    switch (_step) {
      case 0:
        return Column(
          key: const ValueKey(0),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_lastName, 'Siyati kliyan', hint: 'Eg: JEAN'),
            _field(_firstName, 'Non kliyan', hint: 'Eg: Marie'),
            _dateField(_birthDate, 'Dat li fet'),
            _field(_birthPlace, 'Kote li fet', hint: 'Eg: Sen Mak'),
            _field(_address, 'Adres kay kliyan an', hint: 'Eg: Delmas 33'),
            _field(_businessAddress, 'Adrès komès kliyan an', hint: 'Eg: N/A'),
            _field(_clientFileNumber, 'Nimewo dosye', hint: 'Eg: FBEE-F-0001'),
            _field(_amount, 'Montan pre', type: TextInputType.number, hint: 'Eg: 50000'),
            _navButtons(last: false),
          ],
        );
      case 1:
        return Column(
          key: const ValueKey(1),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_loanNumber, 'Nimewo prè', hint: 'Eg: PRE-2026-001'),
            _field(_previousLoanCount, 'Konbyen pre deja', type: TextInputType.number),
            _field(_interestRate, 'To enterè (%)', type: TextInputType.number),
            _field(_interestRateType, 'Tip to enterè', hint: 'Fiks / Varyab'),
            _dateField(_loanStartDate, 'Dat dekèsman'),
            _dateField(_firstPaymentDate, 'Premye dat peman'),
            _dateField(_loanEndDate, 'Dat fen pre'),
            _field(_durationMonths, 'Dire (mwa)', type: TextInputType.number),
            _field(_purpose, 'Objè prè a', hint: 'Eg: Aktivite komès'),
            _field(_guaranteeDescription, 'Deskripsyon garanti'),
            _field(_guaranteeEstimatedValue, 'Vale garanti', type: TextInputType.number),
            _field(_coSignerName, 'Non avalize', hint: 'Eg: Jean Paul'),
            _field(_coSignerPhone, 'Telefòn avalizè', hint: 'Eg: 50937000000'),
            _field(_proofResidencePath, 'Referans prèv adrès (dokiman)'),
            _navButtons(last: false),
          ],
        );
      case 2:
        return Column(
          key: const ValueKey(2),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_coSigner2Name, 'Non avalize (2)', hint: 'Eg: Marie Noel'),
            _field(_coSigner2Phone, 'Telefòn avalizè (2)', hint: 'Eg: 50938000000'),
            _field(_coSignerAddress, 'Adres avalize'),
            _field(_coSignerIdNumber, 'CIN/NIF avalize'),
            _navButtons(last: false),
          ],
        );
      case 3:
        return Column(
          key: const ValueKey(3),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_dailySales, 'Vant pa jou', type: TextInputType.number),
            _field(_weeklySales, 'Vant pa semenn', type: TextInputType.number),
            _field(_monthlySales, 'Vant pa mwa', type: TextInputType.number),
            _field(_otherIncome, 'Lot revni', type: TextInputType.number),
            _field(_familyExpenses, 'Depans fanmi', type: TextInputType.number),
            _field(_totalInventory, 'Total stok', type: TextInputType.number),
            _field(_cashOnHand, 'Lajan cash', type: TextInputType.number),
            _field(_accountsReceivable, 'Dèt kliyan dwe ou', type: TextInputType.number),
            _field(_otherDebts, 'Lot det', type: TextInputType.number),
            _navButtons(last: false),
          ],
        );
      case 4:
        return Column(
          key: const ValueKey(4),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_proofResidencePath2, 'Prev adrese (dokiman/URL)'),
            _field(_proofResidenceNotes, 'Detay kote kliyan rete'),
            _navButtons(last: false),
          ],
        );
      default:
        return Column(
          key: const ValueKey(5),
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _field(_decisionLocation, 'Kote siyati'),
            _field(_decisionSignatureName, 'Non siyate (kliyan/oswa ajan)'),
            _dateField(_decisionSignatureDate, 'Dat siyati'),
            _dateField(_contractDate, 'Dat kontra'),
            _field(_paymentSchedule, 'Modalite peman'),
            _field(_contractNotes, 'Not kontra'),
            CheckboxListTile(
              value: _clientDeclarationAccepted,
              onChanged: (value) => setState(() => _clientDeclarationAccepted = value ?? false),
              title: const Text('Kliyan an deklare li dakò ak kondisyon yo'),
              contentPadding: EdgeInsets.zero,
            ),
            CheckboxListTile(
              value: _contractSigned,
              onChanged: (value) => setState(() => _contractSigned = value ?? false),
              title: const Text('Kontra a deja siyen'),
              contentPadding: EdgeInsets.zero,
            ),
            const SizedBox(height: 8),
            Wrap(
              spacing: 8,
              runSpacing: 8,
              children: [
                ElevatedButton.icon(
                  onPressed: _submitting ? null : () => _capturePhoto(idCard: false),
                  icon: const Icon(Icons.camera_alt_outlined),
                  label: Text(_profilePhotoDataUrl == null ? 'Foto kliyan' : 'Foto kliyan OK'),
                ),
                ElevatedButton.icon(
                  onPressed: _submitting ? null : () => _capturePhoto(idCard: true),
                  icon: const Icon(Icons.badge_outlined),
                  label: Text(_idPhotoDataUrl == null ? 'Foto pyes idantite' : 'Foto pyes OK'),
                ),
                OutlinedButton.icon(
                  onPressed: _submitting ? null : _captureGps,
                  icon: const Icon(Icons.my_location),
                  label: const Text('Pran pwen GPS'),
                ),
              ],
            ),
            if (_gpsLatitude != null && _gpsLongitude != null)
              Padding(
                padding: const EdgeInsets.only(top: 8),
                child: Text('GPS pran: ${_gpsLatitude!.toStringAsFixed(6)}, ${_gpsLongitude!.toStringAsFixed(6)}'),
              ),
            _navButtons(last: true),
          ],
        );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Espas Ajan'),
        actions: [
          Center(
            child: Padding(
              padding: const EdgeInsets.only(right: 10),
              child: Text('Offline: $_offlineCount'),
            ),
          ),
          IconButton(
            tooltip: 'Senkwonize',
            onPressed: _syncing ? null : _syncOffline,
            icon: _syncing
                ? const SizedBox(
                    width: 18,
                    height: 18,
                    child: CircularProgressIndicator(strokeWidth: 2),
                  )
                : const Icon(Icons.sync),
          ),
        ],
      ),
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
            colors: [Color(0xFFF1F5F4), Color(0xFFE9F1EF)],
          ),
        ),
        child: SafeArea(
          child: ListView(
            padding: const EdgeInsets.all(14),
            children: [
              Container(
                padding: const EdgeInsets.all(18),
                decoration: BoxDecoration(
                  color: const Color(0xFF101725),
                  borderRadius: BorderRadius.circular(18),
                ),
                child: const Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Espas Ajan',
                      style: TextStyle(
                        color: Colors.white,
                        fontWeight: FontWeight.w700,
                        fontSize: 22,
                      ),
                    ),
                    SizedBox(height: 6),
                    Text(
                      'Ajan gen aksè sèlman ak fòmil anrejistreman kliyan.',
                      style: TextStyle(color: Colors.white70),
                    ),
                  ],
                ),
              ),
              const SizedBox(height: 14),
              Card(
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
                child: Padding(
                  padding: const EdgeInsets.all(14),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Fòmil Anrejistre Kliyan',
                        style: TextStyle(fontWeight: FontWeight.w700, fontSize: 18),
                      ),
                      const SizedBox(height: 6),
                      const Text('Ranpli enfòmasyon debaz kliyan an pou kreye dosye kredi a.'),
                      const SizedBox(height: 12),
                      Text(
                        'Etap ${_step + 1}/6',
                        style: const TextStyle(fontWeight: FontWeight.w700),
                      ),
                      const SizedBox(height: 6),
                      LinearProgressIndicator(value: (_step + 1) / 6),
                      const SizedBox(height: 10),
                      Container(
                        width: double.infinity,
                        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                        decoration: BoxDecoration(
                          color: const Color(0xFFF7FAFA),
                          borderRadius: BorderRadius.circular(10),
                          border: Border.all(color: const Color(0x22000000)),
                        ),
                        child: Text(
                          _stepTitles[_step],
                          style: const TextStyle(fontWeight: FontWeight.w700),
                        ),
                      ),
                      const SizedBox(height: 12),
                      AnimatedSwitcher(
                        duration: const Duration(milliseconds: 220),
                        child: _buildPane(),
                      ),
                      if (_status != null) ...[
                        const SizedBox(height: 10),
                        Text(
                          _status!,
                          style: TextStyle(
                            color: _status!.contains('siks') || _status!.contains('GPS pran')
                                ? Colors.green
                                : Colors.red,
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
