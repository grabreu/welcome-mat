import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:material_ui/material_ui.dart';
import 'package:welcome_mat/features/sign_in/sign_in_repository.dart';
import 'package:welcome_mat/router.dart';

void main() {
  runApp(const App());
}

class App extends StatelessWidget {
  const App({super.key});

  @override
  Widget build(BuildContext context) {
    return RepositoryProvider(
      create: (context) => SignInRepository(),
      child: MaterialApp.router(title: 'Welcome Mat', routerConfig: router),
    );
  }
}
