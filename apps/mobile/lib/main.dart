import 'package:material_ui/material_ui.dart';

void main() {
  runApp(const WelcomeMatApp());
}

class WelcomeMatApp extends StatelessWidget {
  const WelcomeMatApp({super.key});

  @override
  Widget build(BuildContext context) {
    return const MaterialApp(
      title: 'Welcome Mat',
      home: Scaffold(body: Center(child: Text('Welcome Mat'))),
    );
  }
}
