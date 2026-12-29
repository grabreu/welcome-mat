import 'package:bloc_test/bloc_test.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';
import 'package:welcome_mat/features/sign_in/sign_in_repository.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_cubit.dart';
import 'package:welcome_mat/features/sign_in/start_email_sign_in_state.dart';

class _MockSignInRepository extends Mock implements SignInRepository {}

void main() {
  late _MockSignInRepository repository;

  setUp(() {
    repository = _MockSignInRepository();
  });

  test('starts in the initial state', () {
    final cubit = StartEmailSignInCubit(repository);

    expect(cubit.state, isA<StartEmailSignInInitial>());
  });

  blocTest<StartEmailSignInCubit, StartEmailSignInState>(
    'emits loading and success when the code is requested',
    setUp: () {
      when(() => repository.startEmailSignIn(any())).thenAnswer((_) async {});
    },
    build: () => StartEmailSignInCubit(repository),
    act: (cubit) => cubit.start('user@example.com'),
    expect: () => [
      isA<StartEmailSignInLoading>(),
      isA<StartEmailSignInSuccess>(),
    ],
    verify: (_) {
      verify(() => repository.startEmailSignIn('user@example.com')).called(1);
    },
  );

  blocTest<StartEmailSignInCubit, StartEmailSignInState>(
    'emits loading and failure when the request throws',
    setUp: () {
      when(() => repository.startEmailSignIn(any()))
          .thenThrow(Exception('boom'));
    },
    build: () => StartEmailSignInCubit(repository),
    act: (cubit) => cubit.start('user@example.com'),
    expect: () => [
      isA<StartEmailSignInLoading>(),
      isA<StartEmailSignInFailure>().having(
        (state) => state.message,
        'message',
        isNotEmpty,
      ),
    ],
  );
}
