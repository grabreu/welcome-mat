import 'package:material_ui/material_ui.dart';
import 'package:welcome_mat/router.dart';

void main() {
  runApp(const App());
}

class App extends StatelessWidget {
  const App({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp.router(title: 'Welcome Mat', routerConfig: router);
  }
}
