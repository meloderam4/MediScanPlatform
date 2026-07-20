import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:mediscan_app/core/services/api_client.dart';

class AuthState {
  final String? accessToken;
  final String? refreshToken;
  final String? userId;
  final String? username;
  final bool isAuthenticated;
  final bool mustChangePassword;

  const AuthState({
    this.accessToken,
    this.refreshToken,
    this.userId,
    this.username,
    this.isAuthenticated = false,
    this.mustChangePassword = false,
  });

  AuthState copyWith({
    String? accessToken,
    String? refreshToken,
    String? userId,
    String? username,
    bool? isAuthenticated,
    bool? mustChangePassword,
  }) {
    return AuthState(
      accessToken: accessToken ?? this.accessToken,
      refreshToken: refreshToken ?? this.refreshToken,
      userId: userId ?? this.userId,
      username: username ?? this.username,
      isAuthenticated: isAuthenticated ?? this.isAuthenticated,
      mustChangePassword: mustChangePassword ?? this.mustChangePassword,
    );
  }
}

class AuthNotifier extends StateNotifier<AuthState> {
  final ApiClient _api;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  AuthNotifier(this._api) : super(const AuthState()) {
    _loadStoredAuth();
  }

  Future<void> _loadStoredAuth() async {
    final token = await _storage.read(key: 'access_token');
    final refresh = await _storage.read(key: 'refresh_token');
    final userId = await _storage.read(key: 'user_id');
    final username = await _storage.read(key: 'username');
    if (token != null) {
      state = AuthState(
        accessToken: token,
        refreshToken: refresh,
        userId: userId,
        username: username,
        isAuthenticated: true,
      );
    }
  }

  Future<void> login(String username, String password) async {
    final result = await _api.login(username, password);
    await _persistAuth(result);
    state = AuthState(
      accessToken: result['accessToken'],
      refreshToken: result['refreshToken'],
      userId: result['userId'],
      username: result['username'],
      isAuthenticated: true,
      mustChangePassword: result['mustChangePassword'] ?? false,
    );
  }

  Future<void> qrRegister(String qrCode, String phone) async {
    final result = await _api.qrRegister(qrCode, phone);
    await _persistAuth(result);
    state = AuthState(
      accessToken: result['accessToken'],
      refreshToken: result['refreshToken'],
      userId: result['userId'],
      username: result['username'],
      isAuthenticated: true,
      mustChangePassword: true,
    );
  }

  Future<void> logout() async {
    await _storage.deleteAll();
    state = const AuthState();
  }

  Future<void> _persistAuth(Map<String, dynamic> result) async {
    await _storage.write(key: 'access_token', value: result['accessToken']);
    await _storage.write(key: 'refresh_token', value: result['refreshToken']);
    await _storage.write(key: 'user_id', value: result['userId'].toString());
    await _storage.write(key: 'username', value: result['username']);
  }
}

final authProvider = StateNotifierProvider<AuthNotifier, AuthState>((ref) {
  return AuthNotifier(ref.watch(apiClientProvider));
});
