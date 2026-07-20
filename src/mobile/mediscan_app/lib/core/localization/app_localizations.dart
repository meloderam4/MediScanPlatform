import 'package:flutter/material.dart';

class AppLocalizations {
  static const supportedLocales = [Locale('fa', 'IR'), Locale('en', 'US')];
  static const localizationsDelegates = <LocalizationsDelegate<dynamic>>[];
}

final localeProvider = StateProvider<Locale>((ref) => const Locale('fa', 'IR'));
final themeModeProvider = StateProvider<ThemeMode>((ref) => ThemeMode.system);
