import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:welcome_mat/features/sign_in/sign_in_repository.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_state.dart';

class StartEmailSignInCubit extends Cubit<StartEmailSignInState> {
  StartEmailSignInCubit(this._repository)
    : super(const StartEmailSignInInitial());

  final SignInRepository _repository;

  Future<void> start(String email) async {
    emit(const StartEmailSignInLoading());

    try {
      await _repository.startEmailSignIn(email);
      emit(const StartEmailSignInSuccess());
    } on Exception {
      // TODO: map the API errors (for example 503) to specific messages.
      emit(
        const StartEmailSignInFailure('Could not send the code. Try again.'),
      );
    }
  }
}
