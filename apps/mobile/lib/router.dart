import 'package:go_router/go_router.dart';

import 'package:welcome_mat/features/home/home_screen.dart';
import 'package:welcome_mat/features/onboarding/onboarding_screen.dart';
import 'package:welcome_mat/features/sign_in/sign_in_screen.dart';

const _isSignedIn = false;
const _isOnboarded = false;

final router = GoRouter(
  initialLocation: '/',
  redirect: (context, state) {
    final location = state.matchedLocation;

    if (!_isSignedIn) return location == '/sign-in' ? null : '/sign-in';
    if (!_isOnboarded) return location == '/onboarding' ? null : '/onboarding';
    if (location == '/sign-in' || location == '/onboarding') return '/';

    return null;
  },
  routes: [
    GoRoute(
      path: '/sign-in',
      builder: (context, state) => const SignInScreen(),
    ),
    GoRoute(
      path: '/onboarding',
      builder: (context, state) => const OnboardingScreen(),
    ),
    GoRoute(path: '/', builder: (context, state) => const HomeScreen()),
  ],
);
