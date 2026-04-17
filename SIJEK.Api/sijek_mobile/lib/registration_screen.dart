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
  bool _draftBusy = false;
  int _offlineCount = 0;
  String? _status;
  List<Map<String, dynamic>> _drafts = const [];

  String? _profilePhotoDataUrl;
  String? _idPhotoDataUrl;
  double? _gpsLatitude;
  double? _gpsLongitude;

  final _lastName = TextEditingController();
  final _firstName = TextEditingController();
  final _clientCode = TextEditingController();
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
  static const _stepKeys = [
    'basic-info',
    'loan-guarantee',
    'co-signer-a',
    'evaluation',
    'proof-residence',
    'debt-contract',
  ];

  @override
  void initState() {
    super.initState();
    _refreshOfflineCount();
    _loadDrafts();
  }

  @override
  void dispose() {
    for (final controller in [
      _lastName,
      _firstName,
      _clientCode,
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

  String _currentStepKey() => _stepKeys[_step.clamp(0, _stepKeys.length - 1)];

  int _stepFromKey(String? stepKey) {
    final idx = _stepKeys.indexOf(stepKey ?? '');
    return idx >= 0 ? idx : 0;
  }

  String _dateFromValue(dynamic value) {
    final text = value?.toString() ?? '';
    if (text.isEmpty) return '';
    final idx = text.indexOf('T');
    return idx > 0 ? text.substring(0, idx) : text;
  }

  String _numToText(dynamic value) {
    if (value == null) return '';
    if (value is int) return value.toString();
    if (value is double) {
      return value == value.roundToDouble() ? value.toInt().toString() : value.toString();
    }
    return value.toString();
  }

  Map<String, dynamic>? _buildPayload() {
    final fullName = '${_lastName.text.trim()} ${_firstName.text.trim()}'.trim();
    final birthDate = _birthDate.text.trim();
    final amount = _parseDouble(_amount.text) ?? 0;

    if (fullName.isEmpty || birthDate.isEmpty || amount <= 0) {
      setState(() => _status = 'Verifye non, dat nesans, ak montan pre a.');
      return null;
    }

    if (!Session.isAgent) {
      setState(() => _status = 'Se sèlman ajan ki gen dwa ranpli fòmil la.');
      return null;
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

    return {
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
  }

  Future<void> _loadDrafts() async {
    if (_draftBusy) return;
    setState(() => _draftBusy = true);

    final result = await _api.listRegistrationDrafts(limit: 20);
    if (!mounted) return;

    if (result['ok'] == true) {
      final list = (result['data'] as List<dynamic>)
          .whereType<Map<String, dynamic>>()
          .toList();
      setState(() {
        _draftBusy = false;
        _drafts = list;
      });
      return;
    }

    setState(() {
      _draftBusy = false;
      _status = result['message']?.toString() ?? 'Pa kapab chaje brouyon yo.';
    });
  }

  void _applyDraft(Map<String, dynamic> data) {
    final registration = (data['registration'] as Map<String, dynamic>? ?? const {});
    final client = (registration['client'] as Map<String, dynamic>? ?? const {});
    final credit = (registration['creditRequest'] as Map<String, dynamic>? ?? const {});
    final evaluation = (registration['evaluation'] as Map<String, dynamic>? ?? const {});

    final clientCode = data['clientCode']?.toString() ?? '';
    if (clientCode.isNotEmpty) _clientCode.text = clientCode;

    final fullName = client['fullName']?.toString().trim() ?? '';
    final split = fullName.split(RegExp(r'\s+'));
    if (split.length > 1) {
      _lastName.text = split.first;
      _firstName.text = split.skip(1).join(' ');
    } else {
      _lastName.text = '';
      _firstName.text = fullName;
    }

    _birthDate.text = _dateFromValue(client['birthDate']);
    _birthPlace.text = client['birthPlace']?.toString() ?? '';
    _address.text = client['address']?.toString() ?? '';
    _businessAddress.text = client['businessAddress']?.toString() ?? '';
    _profilePhotoDataUrl = client['profilePhotoDataUrl']?.toString();
    _idPhotoDataUrl = client['idPhotoDataUrl']?.toString();
    _gpsLatitude = (client['gpsLatitude'] as num?)?.toDouble();
    _gpsLongitude = (client['gpsLongitude'] as num?)?.toDouble();

    _amount.text = _numToText(credit['amount']);
    _clientFileNumber.text = credit['clientFileNumber']?.toString() ?? '';
    _loanNumber.text = credit['loanNumber']?.toString() ?? '';
    _previousLoanCount.text = _numToText(credit['previousLoanCount']);
    _interestRate.text = _numToText(credit['interestRate']);
    _interestRateType.text = credit['interestRateType']?.toString() ?? '';
    _loanStartDate.text = _dateFromValue(credit['loanStartDate']);
    _firstPaymentDate.text = _dateFromValue(credit['firstPaymentDate']);
    _loanEndDate.text = _dateFromValue(credit['loanEndDate']);
    _durationMonths.text = _numToText(credit['durationMonths']);
    _purpose.text = credit['purpose']?.toString() ?? '';

    final garanties = (credit['garanties'] as List<dynamic>? ?? const [])
        .whereType<Map<String, dynamic>>()
        .toList();
    final avaliseurs = (credit['avaliseurs'] as List<dynamic>? ?? const [])
        .whereType<Map<String, dynamic>>()
        .toList();
    final proofs = (credit['proofResidences'] as List<dynamic>? ?? const [])
        .whereType<Map<String, dynamic>>()
        .toList();

    final g0 = garanties.isNotEmpty ? garanties.first : const <String, dynamic>{};
    final a0 = avaliseurs.isNotEmpty ? avaliseurs[0] : const <String, dynamic>{};
    final a1 = avaliseurs.length > 1 ? avaliseurs[1] : const <String, dynamic>{};

    _guaranteeDescription.text = g0['description']?.toString() ?? '';
    _guaranteeEstimatedValue.text = _numToText(g0['estimatedValue']);
    _coSignerName.text = a0['fullName']?.toString() ?? '';
    _coSignerPhone.text = a0['phone']?.toString() ?? '';
    _coSigner2Name.text = a1['fullName']?.toString() ?? '';
    _coSigner2Phone.text = a1['phone']?.toString() ?? '';
    _proofResidencePath.text = proofs.isNotEmpty ? proofs[0]['documentPath']?.toString() ?? '' : '';
    _proofResidencePath2.text = proofs.length > 1 ? proofs[1]['documentPath']?.toString() ?? '' : '';
    _proofResidenceNotes.text = proofs.length > 2 ? proofs[2]['documentPath']?.toString() ?? '' : '';

    _dailySales.text = _numToText(evaluation['dailySales']);
    _weeklySales.text = _numToText(evaluation['weeklySales']);
    _monthlySales.text = _numToText(evaluation['monthlySales']);
    _otherIncome.text = _numToText(evaluation['otherIncome']);
    _familyExpenses.text = _numToText(evaluation['familyExpenses']);
    _totalInventory.text = _numToText(evaluation['totalInventory']);
    _cashOnHand.text = _numToText(evaluation['cashOnHand']);
    _accountsReceivable.text = _numToText(evaluation['accountsReceivable']);
    _otherDebts.text = _numToText(evaluation['otherDebts']);

    _decisionLocation.text = credit['decisionLocation']?.toString() ?? '';
    _decisionSignatureName.text = credit['decisionSignatureName']?.toString() ?? '';
    _decisionSignatureDate.text = _dateFromValue(credit['decisionSignatureDate']);
    _contractDate.text = _dateFromValue(credit['contractDate']);
    _paymentSchedule.text = credit['paymentSchedule']?.toString() ?? '';
    _contractNotes.text = credit['contractNotes']?.toString() ?? '';
    _clientDeclarationAccepted = credit['clientDeclarationAccepted'] == true;
    _contractSigned = credit['contractSigned'] == true;
    _step = _stepFromKey(data['currentStep']?.toString());
  }

  Future<void> _loadDraftByCode() async {
    if (_submitting || _syncing || _draftBusy) return;
    final code = _clientCode.text.trim();
    if (code.isEmpty) {
      setState(() => _status = 'Antre kÃ²d kliyan an avan.');
      return;
    }

    setState(() {
      _draftBusy = true;
      _status = 'Ap chaje dosye a...';
    });

    final result = await _api.getRegistrationDraft(code);
    if (!mounted) return;

    if (result['ok'] == true) {
      _applyDraft(result['data'] as Map<String, dynamic>);
      await _loadDrafts();
      setState(() {
        _draftBusy = false;
        _status = 'Dosye a chaje pou kÃ²d ${_clientCode.text.trim()}.';
      });
      return;
    }

    setState(() {
      _draftBusy = false;
      _status = result['message']?.toString() ?? 'Pa jwenn dosye pou kÃ²d sa a.';
    });
  }

  Future<void> _saveDraft({required bool finalize}) async {
    if (_submitting || _syncing || _draftBusy) return;

    final payload = _buildPayload();
    if (payload == null) return;

    final body = {
      'clientCode': _clientCode.text.trim().isEmpty ? null : _clientCode.text.trim(),
      'currentStep': _currentStepKey(),
      'finalize': finalize,
      'client': payload['client'],
      'creditRequest': payload['creditRequest'],
      'evaluation': payload['evaluation'],
    };

    setState(() {
      _draftBusy = true;
      _status = finalize ? 'Ap finalize dosye a...' : 'Ap sove brouyon...';
    });

    final result = await _api.saveRegistrationDraft(body);
    if (!mounted) return;

    if (result['ok'] == true) {
      final data = result['data'] as Map<String, dynamic>;
      final clientCode = data['clientCode']?.toString() ?? '';
      if (clientCode.isNotEmpty) _clientCode.text = clientCode;
      await _loadDrafts();
      setState(() {
        _draftBusy = false;
        _status = finalize
            ? 'Dosye a finalize. KÃ²d kliyan: $clientCode'
            : 'Brouyon an sove. KÃ²d kliyan: $clientCode';
      });
      return;
    }

    setState(() {
      _draftBusy = false;
      _status = result['message']?.toString() ?? 'Brouyon an pa sove.';
    });

    if (result['offline'] == true) {
      await _offlineQueue.enqueueDraft(body);
      await _refreshOfflineCount();
      if (!mounted) return;
      setState(() {
        _status = 'Pa gen rezo, eboch la sove offline pou senkwonizasyon pita.';
      });
    }
  }

  Future<void> _submit() async {
    await _saveDraft(finalize: false);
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
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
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
                  child: Text(last ? 'Sove kom eboch' : 'Swivan'),
                ),
              ),
            ],
          ),
          const SizedBox(height: 8),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: [
              OutlinedButton.icon(
                onPressed: (_draftBusy || _submitting) ? null : () => _saveDraft(finalize: false),
                icon: const Icon(Icons.save_outlined),
                label: const Text('Sove brouyon'),
              ),
              if (last)
                ElevatedButton.icon(
                  onPressed: (_draftBusy || _submitting) ? null : () => _saveDraft(finalize: true),
                  icon: const Icon(Icons.done_all),
                  label: const Text('Finalize pa kÃ²d'),
                ),
            ],
          ),
          if (_clientCode.text.trim().isNotEmpty)
            Padding(
              padding: const EdgeInsets.only(top: 8),
              child: Text(
                'KÃ²d kliyan: ${_clientCode.text.trim()}',
                style: const TextStyle(fontWeight: FontWeight.w700),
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
                      TextField(
                        controller: _clientCode,
                        decoration: InputDecoration(
                          labelText: 'Kòd kliyan (pou rekòmanse dosye)',
                          hintText: 'Eg: FB-MA-250101',
                          suffixIcon: IconButton(
                            tooltip: 'Chaje dosye pa kòd',
                            onPressed: (_draftBusy || _submitting) ? null : _loadDraftByCode,
                            icon: const Icon(Icons.search),
                          ),
                        ),
                      ),
                      const SizedBox(height: 8),
                      Wrap(
                        spacing: 8,
                        runSpacing: 8,
                        children: [
                          OutlinedButton.icon(
                            onPressed: (_draftBusy || _submitting) ? null : _loadDraftByCode,
                            icon: const Icon(Icons.folder_open),
                            label: const Text('Chaje pa kòd'),
                          ),
                          OutlinedButton.icon(
                            onPressed: (_draftBusy || _submitting) ? null : _loadDrafts,
                            icon: const Icon(Icons.refresh),
                            label: const Text('Rafrechi lis brouyon'),
                          ),
                        ],
                      ),
                      if (_drafts.isNotEmpty) ...[
                        const SizedBox(height: 8),
                        const Text(
                          'Dènye dosye brouyon ou yo',
                          style: TextStyle(fontWeight: FontWeight.w700),
                        ),
                        const SizedBox(height: 6),
                        SizedBox(
                          height: 120,
                          child: ListView.builder(
                            itemCount: _drafts.length,
                            itemBuilder: (context, index) {
                              final item = _drafts[index];
                              final code = item['clientCode']?.toString() ?? '';
                              final name = item['clientName']?.toString() ?? '';
                              final stepKey = item['currentStep']?.toString();
                              final stepIndex = _stepFromKey(stepKey) + 1;
                              return ListTile(
                                dense: true,
                                contentPadding: EdgeInsets.zero,
                                title: Text('$code - $name'),
                                subtitle: Text('Etap $stepIndex/6'),
                                trailing: const Icon(Icons.chevron_right),
                                onTap: () {
                                  _clientCode.text = code;
                                  _loadDraftByCode();
                                },
                              );
                            },
                          ),
                        ),
                      ],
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

