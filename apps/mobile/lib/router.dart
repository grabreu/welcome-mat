import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';

import 'package:welcome_mat/features/home/home_screen.dart';
import 'package:welcome_mat/features/onboarding/onboarding_screen.dart';
import 'package:welcome_mat/features/sign_in/complete_email_sign_in_screen.dart';
import 'package:welcome_mat/features/sign_in/sign_in_repository.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_cubit.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_screen.dart';
import 'package:welcome_mat/features/welcome/welcome_screen.dart';

const _isSignedIn = false;
const _isOnboarded = false;

final router = GoRouter(
  initialLocation: '/',
  redirect: (context, state) {
    final location = state.matchedLocation;
    final isWelcome = location == '/welcome';
    final isSignInFlow = location.startsWith('/sign-in');

    if (!_isSignedIn) return isWelcome || isSignInFlow ? null : '/welcome';
    if (!_isOnboarded) return location == '/onboarding' ? null : '/onboarding';
    if (isWelcome || isSignInFlow || location == '/onboarding') return '/';

    return null;
  },
  routes: [
    GoRoute(
      path: '/welcome',
      builder: (context, state) => const WelcomeScreen(),
    ),
    GoRoute(
      path: '/sign-in',
      builder: (context, state) => BlocProvider(
        create: (context) =>
            StartEmailSignInCubit(context.read<SignInRepository>()),
        child: const StartEmailSignInScreen(),
      ),
      routes: [
        GoRoute(
          path: 'code',
          builder: (context, state) => const CompleteEmailSignInScreen(),
        ),
      ],
    ),
    GoRoute(
      path: '/onboarding',
      builder: (context, state) => const OnboardingScreen(),
    ),
    GoRoute(path: '/', builder: (context, state) => const HomeScreen()),
  ],
);
