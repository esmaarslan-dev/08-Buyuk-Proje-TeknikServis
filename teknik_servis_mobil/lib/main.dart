
import 'dart:convert';
import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;

void main() => runApp(const TeknikServisApp());

class TeknikServisApp extends StatelessWidget {
  const TeknikServisApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'Akıllı Teknik Servis',
      theme: ThemeData(
        useMaterial3: true,
        colorSchemeSeed: Colors.indigo,
        brightness: Brightness.light,
      ),
      home: const LoginScreen(),
    );
  }
}

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();
  bool _isLoading = false;

  Future<void> _login() async {
    setState(() => _isLoading = true);
    try {
      final url = Uri.parse('http://localhost:5202/api/auth/login');
      final response = await http.post(
        url,
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'email': _emailController.text.trim(),
          'password': _passwordController.text,
        }),
      );

      if (response.statusCode == 200 && mounted) {
        final data = jsonDecode(response.body);
        Navigator.push(
          context,
          CupertinoPageRoute(
            builder: (_) => DashboardScreen(token: data['token']),
          ),
        );
      } else if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Hatalı e-posta veya şifre!')),
        );
      }
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('API sunucusuna bağlanılamadı!')),
        );
      }
    } finally {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24),
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 400),
            child: Column(
              children: [
                const Hero(
                  tag: 'service-logo',
                  child: Icon(Icons.build_circle, size: 84, color: Colors.indigo),
                ),
                const SizedBox(height: 16),
                Text('Akıllı Teknik Servis',
                    style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold)),
                const SizedBox(height: 24),
                TextField(
                  controller: _emailController,
                  decoration: const InputDecoration(labelText: 'E-Posta', border: OutlineInputBorder()),
                ),
                const SizedBox(height: 16),
                TextField(
                  controller: _passwordController,
                  obscureText: true,
                  decoration: const InputDecoration(labelText: 'Şifre', border: OutlineInputBorder()),
                ),
                const SizedBox(height: 24),
                SizedBox(
                  width: double.infinity,
                  height: 48,
                  child: FilledButton(
                    onPressed: _isLoading ? null : _login,
                    child: _isLoading
                        ? const CupertinoActivityIndicator(color: Colors.white)
                        : const Text('Giriş Yap'),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

class DashboardScreen extends StatefulWidget {
  final String token;
  const DashboardScreen({super.key, required this.token});

  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  int _tabIndex = 0;
  List<dynamic> _tickets = [];
  List<dynamic> _parts = [];
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _loadData();
  }

  Future<void> _loadData() async {
    setState(() => _loading = true);
    try {
      final headers = {'Authorization': 'Bearer ${widget.token}'};
      final tRes = await http.get(Uri.parse('http://localhost:5202/api/tickets'), headers: headers);
      final pRes = await http.get(Uri.parse('http://localhost:5202/api/spareparts'), headers: headers);

      if (mounted) {
        setState(() {
          if (tRes.statusCode == 200) _tickets = jsonDecode(tRes.body);
          if (pRes.statusCode == 200) _parts = jsonDecode(pRes.body);
          _loading = false;
        });
      }
    } catch (_) {
      if (mounted) setState(() => _loading = false);
    }
  }

  void _showAddTicketDialog() {
    final brandCtrl = TextEditingController();
    final modelCtrl = TextEditingController();
    final serialCtrl = TextEditingController();
    final descCtrl = TextEditingController();

    showDialog(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Yeni Arıza Kaydı'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(controller: brandCtrl, decoration: const InputDecoration(labelText: 'Marka')),
            TextField(controller: modelCtrl, decoration: const InputDecoration(labelText: 'Model')),
            TextField(controller: serialCtrl, decoration: const InputDecoration(labelText: 'Seri No')),
            TextField(controller: descCtrl, decoration: const InputDecoration(labelText: 'Arıza Açıklaması (Min 10 krk)')),
          ],
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('İptal')),
          FilledButton(
            onPressed: () async {
              final headers = {'Authorization': 'Bearer ${widget.token}', 'Content-Type': 'application/json'};
              final dRes = await http.post(
                Uri.parse('http://localhost:5202/api/devices'),
                headers: headers,
                body: jsonEncode({'brand': brandCtrl.text, 'model': modelCtrl.text, 'serialNumber': serialCtrl.text, 'userId': 1}),
              );
              if (dRes.statusCode == 201) {
                final dev = jsonDecode(dRes.body);
                await http.post(
                  Uri.parse('http://localhost:5202/api/tickets'),
                  headers: headers,
                  body: jsonEncode({'deviceId': dev['id'], 'problemDescription': descCtrl.text}),
                );
              }
              if (ctx.mounted) Navigator.pop(ctx);
              _loadData();
            },
            child: const Text('Kaydet'),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(_tabIndex == 0 ? 'Arıza Kayıtları' : 'Yedek Parça Stokları'),
        actions: [IconButton(onPressed: _loadData, icon: const Icon(Icons.refresh))],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: _showAddTicketDialog,
        icon: const Icon(Icons.add),
        label: const Text('Arıza Aç'),
      ),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _tabIndex,
        onDestinationSelected: (i) => setState(() => _tabIndex = i),
        destinations: const [
          NavigationDestination(icon: Icon(Icons.build_outlined), selectedIcon: Icon(Icons.build), label: 'Arızalar'),
          NavigationDestination(icon: Icon(Icons.inventory_2_outlined), selectedIcon: Icon(Icons.inventory_2), label: 'Stoklar'),
        ],
      ),
      body: _loading
          ? const Center(child: CupertinoActivityIndicator())
          : _tabIndex == 0
              ? ListView.builder(
                  padding: const EdgeInsets.all(12),
                  itemCount: _tickets.length,
                  itemBuilder: (_, i) {
                    final t = _tickets[i];
                    return Card(
                      child: ListTile(
                        leading: CircleAvatar(child: Text('#${t['id']}')),
                        title: Text(t['problemDescription'] ?? ''),
                        subtitle: Text('Durum: ${t['status']}'),
                        trailing: Text('${t['serviceFee']} ₺', style: const TextStyle(fontWeight: FontWeight.bold)),
                      ),
                    );
                  },
                )
              : ListView.builder(
                  padding: const EdgeInsets.all(12),
                  itemCount: _parts.length,
                  itemBuilder: (_, i) {
                    final p = _parts[i];
                    return Card(
                      child: ListTile(
                        leading: const Icon(Icons.memory, color: Colors.indigo),
                        title: Text(p['partName'] ?? ''),
                        subtitle: Text('Kod: ${p['partCode']}'),
                        trailing: Chip(label: Text('${p['stockQuantity']} Adet')),
                      ),
                    );
                  },
                ),
    );
  }
}
