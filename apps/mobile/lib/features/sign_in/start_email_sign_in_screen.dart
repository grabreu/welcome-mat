import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_cubit.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_state.dart';

class StartEmailSignInScreen extends StatefulWidget {
  const StartEmailSignInScreen({super.key});

  @override
  State<StartEmailSignInScreen> createState() => _StartEmailSignInScreenState();
}

class _StartEmailSignInScreenState extends State<StartEmailSignInScreen> {
  final _emailController = TextEditingController();

  @override
  void dispose() {
    _emailController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Center(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Text(
                "What's your email address?",
                style: Theme.of(context).textTheme.headlineSmall,
              ),
              const SizedBox(height: 24),
              TextField(
                controller: _emailController,
                keyboardType: TextInputType.emailAddress,
                decoration: const InputDecoration(
                  hintText: 'Enter your email address',
                  border: OutlineInputBorder(),
                ),
              ),
              const SizedBox(height: 16),
              BlocConsumer<StartEmailSignInCubit, StartEmailSignInState>(
                listener: (context, state) {
                  switch (state) {
                    case StartEmailSignInSuccess():
                      context.go('/sign-in/code');
                    case StartEmailSignInFailure(:final message):
                      ScaffoldMessenger.of(context)
                          .showSnackBar(SnackBar(content: Text(message)));
                    case StartEmailSignInInitial() || StartEmailSignInLoading():
                      break;
                  }
                },
                builder: (context, state) {
                  final isLoading = state is StartEmailSignInLoading;

                  return FilledButton(
                    // TODO: validate the e-mail before sending.
                    onPressed: isLoading
                        ? null
                        : () => context.read<StartEmailSignInCubit>().start(
                            _emailController.text.trim(),
                          ),
                    child: isLoading
                        ? const SizedBox(
                            height: 20,
                            width: 20,
                            child: CircularProgressIndicator(strokeWidth: 2),
                          )
                        : const Text('Continue'),
                  );
                },
              ),
            ],
          ),
        ),
      ),
    );
  }
}
