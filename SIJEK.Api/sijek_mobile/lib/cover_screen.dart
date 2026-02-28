import 'package:flutter/material.dart';
import 'package:flutter/services.dart';

class CoverScreen extends StatefulWidget {
  const CoverScreen({super.key});

  @override
  State<CoverScreen> createState() => _CoverScreenState();
}

class _CoverScreenState extends State<CoverScreen> {
  String _title = 'Byenvini sou platfòm FBEE a';
  String _subtitle = 'SIJEK vle di Sistèm Jesyon Kredi.';

  @override
  void initState() {
    super.initState();
    _loadCoverTextFromHtml();
  }

  Future<void> _loadCoverTextFromHtml() async {
    try {
      final html = await rootBundle.loadString('assets/home.html');
      final h1 = RegExp(r'<h1>(.*?)</h1>', caseSensitive: false, dotAll: true).firstMatch(html);
      final p = RegExp(r'<p>(.*?)</p>', caseSensitive: false, dotAll: true).firstMatch(html);
      if (!mounted) return;
      setState(() {
        _title = (h1?.group(1) ?? _title).replaceAll(RegExp(r'<[^>]*>'), '').trim();
        _subtitle = (p?.group(1) ?? _subtitle).replaceAll(RegExp(r'<[^>]*>'), '').trim();
      });
    } catch (_) {}
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: SafeArea(
        child: Container(
          width: double.infinity,
          padding: const EdgeInsets.all(20),
          decoration: const BoxDecoration(
            gradient: LinearGradient(
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
              colors: [Color(0xFF0D6EFD), Color(0xFFFFD23F)],
            ),
          ),
          child: Center(
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 600),
              child: Card(
                elevation: 8,
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
                child: Padding(
                  padding: const EdgeInsets.all(22),
                  child: Column(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Row(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          Image.asset('assets/logo.png', width: 56, height: 56),
                          const SizedBox(width: 10),
                          const Text(
                            'FBEE/SIJEK',
                            style: TextStyle(fontWeight: FontWeight.w700, fontSize: 20),
                          ),
                        ],
                      ),
                      const SizedBox(height: 18),
                      Text(
                        _title,
                        textAlign: TextAlign.center,
                        style: const TextStyle(fontSize: 26, fontWeight: FontWeight.w700),
                      ),
                      const SizedBox(height: 12),
                      Text(
                        _subtitle,
                        textAlign: TextAlign.center,
                        style: const TextStyle(fontSize: 16),
                      ),
                      const SizedBox(height: 20),
                      SizedBox(
                        width: double.infinity,
                        child: ElevatedButton(
                          onPressed: () => Navigator.of(context).pushReplacementNamed('/login'),
                          child: const Text('Swivan pou w konekte'),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
