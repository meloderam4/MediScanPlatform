import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

class ApiClient {
  static const baseUrl = String.fromEnvironment('API_URL', defaultValue: 'http://10.0.2.2:5000');

  late final Dio _dio;

  ApiClient({String? token}) {
    _dio = Dio(BaseOptions(
      baseUrl: '$baseUrl/api/v1',
      connectTimeout: const Duration(seconds: 30),
      headers: {'Content-Type': 'application/json', if (token != null) 'Authorization': 'Bearer $token'},
    ));
  }

  Future<Map<String, dynamic>> login(String username, String password) async {
    final response = await _dio.post('/auth/login', data: {'username': username, 'password': password});
    return response.data as Map<String, dynamic>;
  }

  Future<Map<String, dynamic>> qrRegister(String qrCode, String phone) async {
    final response = await _dio.post('/auth/qr-register', data: {'qrCode': qrCode, 'phoneNumber': phone});
    return response.data as Map<String, dynamic>;
  }

  Future<List<dynamic>> getAnalyses({int page = 1}) async {
    final response = await _dio.get('/analyses', queryParameters: {'page': page});
    return response.data as List<dynamic>;
  }

  Future<Map<String, dynamic>> createAnalysis(Map<String, dynamic> data) async {
    final response = await _dio.post('/analyses', data: data);
    return response.data as Map<String, dynamic>;
  }

  Future<Map<String, dynamic>> uploadAnalysisImage(String analysisId, FormData formData) async {
    final response = await _dio.post('/analyses/$analysisId/upload-image', data: formData);
    return response.data as Map<String, dynamic>;
  }

  Future<List<dynamic>> getProducts() async {
    final response = await _dio.get('/products');
    return response.data as List<dynamic>;
  }

  Future<Map<String, dynamic>> syncBatch(List<Map<String, dynamic>> items) async {
    final response = await _dio.post('/sync/batch', data: {'items': items});
    return response.data as Map<String, dynamic>;
  }
}

final apiClientProvider = Provider<ApiClient>((ref) => ApiClient());
