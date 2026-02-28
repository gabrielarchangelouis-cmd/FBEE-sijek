import 'package:flutter/material.dart';
import 'api_service.dart';
import 'session.dart';

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  final _formKey = GlobalKey<FormState>();
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();
  final _api = ApiService();

  bool _loading = false;
  String? _error;

  Future<void> _submit() async {
    if (!_formKey.currentState!.validate()) {
      return;
    }

    setState(() {
      _loading = true;
      _error = null;
    });

    final result = await _api.login(
      _emailController.text.trim(),
      _passwordController.text,
    );

    if (!mounted) return;

    if (result['ok'] != true) {
      setState(() {
        _loading = false;
        _error = result['message'] as String?;
      });
      return;
    }

    final data = result['data'] as Map<String, dynamic>;
    Session.token = data['token'] as String?;
    final user = data['user'] as Map<String, dynamic>;
    final roles = (user['roles'] as List<dynamic>? ?? []).map((e) => e.toString()).toList();
    Session.roles = roles;
    Session.mustChangePassword = user['mustChangePassword'] == true;

    if (Session.mustChangePassword) {
      setState(() {
        _loading = false;
        _error = 'Tanpri chanje modpas ou sou web la avan ou kontinye.';
      });
      return;
    }

    if (!Session.isAgent) {
      setState(() {
        _loading = false;
        _error = 'Se sèlman ajan ki gen dwa ranpli fòmil la.';
      });
      return;
    }

    setState(() {
      _loading = false;
    });

    if (!mounted) return;
    Navigator.of(context).pushReplacementNamed('/register');
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Konekte'),
      ),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: Form(
          key: _formKey,
          child: Column(
            children: [
              TextFormField(
                controller: _emailController,
                decoration: const InputDecoration(labelText: 'Imel'),
                keyboardType: TextInputType.emailAddress,
                validator: (value) => value == null || value.isEmpty ? 'Imel obligatwa' : null,
              ),
              const SizedBox(height: 16),
              TextFormField(
                controller: _passwordController,
                decoration: const InputDecoration(labelText: 'Modpas'),
                obscureText: true,
                validator: (value) => value == null || value.isEmpty ? 'Modpas obligatwa' : null,
              ),
              const SizedBox(height: 24),
              if (_error != null)
                Text(
                  _error!,
                  style: const TextStyle(color: Colors.red),
                ),
              const SizedBox(height: 12),
              SizedBox(
                width: double.infinity,
                child: ElevatedButton(
                  onPressed: _loading ? null : _submit,
                  child: Text(_loading ? 'Ap konekte...' : 'Konekte'),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

