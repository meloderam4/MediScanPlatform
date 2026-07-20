import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:mediscan_app/core/services/api_client.dart';

final recentAnalysesProvider = FutureProvider<List<dynamic>>((ref) async {
  final api = ref.watch(apiClientProvider);
  return api.getAnalyses(page: 1);
});

final productsProvider = FutureProvider<List<dynamic>>((ref) async {
  final api = ref.watch(apiClientProvider);
  return api.getProducts();
});
