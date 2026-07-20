import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:mediscan_app/core/ai/offline_image_engine.dart';
import 'package:mediscan_app/core/services/api_client.dart';
import 'package:mediscan_app/core/services/sync_service.dart';
import 'dart:typed_data';

class AnalysisNotifier extends StateNotifier<AsyncValue<Map<String, dynamic>?>> {
  final ApiClient _api;
  final OfflineImageEngine _engine = OfflineImageEngine();

  AnalysisNotifier(this._api) : super(const AsyncValue.data(null));

  Future<Map<String, dynamic>> processOffline({
    required Uint8List imageBytes,
    required Uint8List? referenceBytes,
    required List<ParameterCalibration> calibrations,
    required String productId,
    required String title,
  }) async {
    state = const AsyncValue.loading();

    try {
      final result = await _engine.processImage(
        rawImageBytes: imageBytes,
        referenceImageBytes: referenceBytes,
        calibrations: calibrations,
      );

      final analysisData = {
        'productId': productId,
        'title': title,
        'clientId': DateTime.now().millisecondsSinceEpoch.toString(),
        'clientTimestamp': DateTime.now().millisecondsSinceEpoch,
        'isOfflineCreated': true,
        'qualityScore': result.qualityScore,
        'parameters': result.parameterValues,
      };

      // Queue for sync when online
      await SyncService.enqueue(
        entityType: 'Analysis',
        operation: 'Create',
        entityId: analysisData['clientId'] as String,
        payload: analysisData,
        clientTimestamp: analysisData['clientTimestamp'] as int,
      );

      state = AsyncValue.data(analysisData);
      return analysisData;
    } catch (e, st) {
      state = AsyncValue.error(e, st);
      rethrow;
    }
  }
}

final analysisProvider = StateNotifierProvider<AnalysisNotifier, AsyncValue<Map<String, dynamic>?>>((ref) {
  return AnalysisNotifier(ref.watch(apiClientProvider));
});
