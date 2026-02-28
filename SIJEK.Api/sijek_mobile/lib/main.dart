import 'package:flutter/material.dart';
import 'cover_screen.dart';
import 'login_screen.dart';
import 'registration_screen.dart';

void main() {
  runApp(const SIJEKApp());
}

class SIJEKApp extends StatelessWidget {
  const SIJEKApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'SIJEK',
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: const Color(0xFF1F55C8)),
        useMaterial3: true,
        inputDecorationTheme: const InputDecorationTheme(
          border: OutlineInputBorder(),
        ),
      ),
      routes: {
        '/': (context) => const CoverScreen(),
        '/login': (context) => const LoginScreen(),
        '/register': (context) => const RegistrationScreen(),
      },
    );
  }
}
