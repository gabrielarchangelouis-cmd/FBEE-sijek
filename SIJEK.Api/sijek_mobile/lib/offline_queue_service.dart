import 'dart:convert';
import 'dart:io';

import 'package:path_provider/path_provider.dart';

import 'api_service.dart';

class OfflineQueueService {
  static const String _fileName = 'offline_registrations.json';
  static const String _opDraft = 'draft';
  static const String _opRegistration = 'registration';

  Future<File> _getQueueFile() async {
    final dir = await getApplicationDocumentsDirectory();
    return File('${dir.path}${Platform.pathSeparator}$_fileName');
  }

  Future<List<Map<String, dynamic>>> _readQueue() async {
    final file = await _getQueueFile();
    if (!await file.exists()) {
      return [];
    }

    final content = await file.readAsString();
    if (content.trim().isEmpty) {
      return [];
    }

    final decoded = jsonDecode(content);
    if (decoded is! List) {
      return [];
    }

    return decoded
        .whereType<Map>()
        .map((e) => Map<String, dynamic>.from(e))
        .toList();
  }

  Future<void> _writeQueue(List<Map<String, dynamic>> items) async {
    final file = await _getQueueFile();
    await file.writeAsString(jsonEncode(items), flush: true);
  }

  Future<int> count() async {
    final items = await _readQueue();
    return items.length;
  }

  Future<void> enqueueDraft(Map<String, dynamic> payload) async {
    final items = await _readQueue();
    items.add({
      'op': _opDraft,
      'payload': payload,
      'createdAt': DateTime.now().toIso8601String(),
      'attempts': 0,
    });
    await _writeQueue(items);
  }

  Future<Map<String, dynamic>> sync(ApiService api) async {
    final items = await _readQueue();
    if (items.isEmpty) {
      return {'ok': true, 'sent': 0, 'remaining': 0};
    }

    int sent = 0;
    final remaining = <Map<String, dynamic>>[];

    for (final item in items) {
      final payload = item['payload'];
      if (payload is! Map) {
        continue;
      }

      final op = item['op']?.toString();
      final normalized = Map<String, dynamic>.from(payload);
      // Backward compatibility for old queue items saved before op routing.
      final result = (op == _opRegistration || op == null)
          ? await api.createRegistration(normalized)
          : await api.saveRegistrationDraft(normalized);
      if (result['ok'] == true) {
        sent += 1;
      } else {
        final updated = Map<String, dynamic>.from(item);
        final attempts = (updated['attempts'] as int?) ?? 0;
        updated['attempts'] = attempts + 1;
        updated['lastError'] = result['message']?.toString();
        remaining.add(updated);
      }
    }

    await _writeQueue(remaining);
    return {
      'ok': true,
      'sent': sent,
      'remaining': remaining.length,
    };
  }
}
