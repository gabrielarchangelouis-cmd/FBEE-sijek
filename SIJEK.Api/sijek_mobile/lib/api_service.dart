import 'dart:convert';
import 'dart:io';

import 'package:http/http.dart' as http;

import 'config.dart';
import 'session.dart';

class ApiService {
  final http.Client _client = http.Client();

  Future<Map<String, dynamic>> login(String email, String password) async {
    final response = await _client.post(
      Uri.parse('$apiBaseUrl/auth/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': email, 'password': password}),
    );

    if (response.statusCode != 200) {
      return {
        'ok': false,
        'message': _extractMessage(response.body) ?? 'Imel oswa modpas pa bon.'
      };
    }

    final data = jsonDecode(response.body) as Map<String, dynamic>;
    return {'ok': true, 'data': data};
  }

  Future<Map<String, dynamic>> createRegistration(Map<String, dynamic> payload) async {
    final token = Session.token;
    if (token == null) {
      return {'ok': false, 'message': 'Ou pa konekte.'};
    }

    try {
      final response = await _client.post(
        Uri.parse('$apiBaseUrl/registrations'),
        headers: {
          'Content-Type': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode(payload),
      );

      if (response.statusCode != 201 && response.statusCode != 200) {
        return {
          'ok': false,
          'message': _extractMessage(response.body) ?? 'Pa kapab sove fòm nan.'
        };
      }

      return {'ok': true};
    } on SocketException {
      return {'ok': false, 'offline': true, 'message': 'Pa gen entènèt kounye a.'};
    } on http.ClientException {
      return {'ok': false, 'offline': true, 'message': 'Pa kapab kontakte sèvè a.'};
    } catch (_) {
      return {'ok': false, 'offline': true, 'message': 'Gen yon pwoblèm rezo.'};
    }
  }

  String? _extractMessage(String body) {
    try {
      final data = jsonDecode(body);
      if (data is String) return data;
      if (data is Map<String, dynamic>) {
        if (data.containsKey('title')) return data['title']?.toString();
        if (data.containsKey('message')) return data['message']?.toString();
      }
    } catch (_) {}
    return null;
  }
}
