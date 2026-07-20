import 'dart:convert';
import 'package:hive/hive.dart';

/// Offline-first sync service for queuing operations when network is unavailable.
class SyncService {
  static const _boxName = 'sync_queue';
  static late Box<String> _box;

  static Future<void> initialize() async {
    _box = await Hive.openBox<String>(_boxName);
  }

  static Future<void> enqueue({
    required String entityType,
    required String operation,
    required String entityId,
    required Map<String, dynamic> payload,
    required int clientTimestamp,
  }) async {
    final item = jsonEncode({
      'entityType': entityType,
      'operation': operation,
      'entityId': entityId,
      'payload': payload,
      'clientTimestamp': clientTimestamp,
      'clientVersion': 1,
    });
    await _box.put('${DateTime.now().millisecondsSinceEpoch}_$entityId', item);
  }

  static List<Map<String, dynamic>> getPendingItems() {
    return _box.values.map((v) => jsonDecode(v) as Map<String, dynamic>).toList();
  }

  static Future<void> markProcessed(String key) async {
    await _box.delete(key);
  }

  static Future<void> clearAll() async {
    await _box.clear();
  }

  static int get pendingCount => _box.length;
}
