sealed class StartEmailSignInState {
  const StartEmailSignInState();
}

final class StartEmailSignInInitial extends StartEmailSignInState {
  const StartEmailSignInInitial();
}

final class StartEmailSignInLoading extends StartEmailSignInState {
  const StartEmailSignInLoading();
}

final class StartEmailSignInSuccess extends StartEmailSignInState {
  const StartEmailSignInSuccess();
}

final class StartEmailSignInFailure extends StartEmailSignInState {
  const StartEmailSignInFailure(this.message);

  final String message;
}
