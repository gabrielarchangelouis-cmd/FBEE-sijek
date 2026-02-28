class Session {
  static String? token;
  static List<String> roles = [];
  static bool mustChangePassword = false;

  static bool get isAgent => roles.contains('Ajan Kredi') || roles.contains('Agent');
  static void clear() {
    token = null;
    roles = [];
    mustChangePassword = false;
  }
}
