namespace ClientCache.Models;

public enum CacheMethod
{
    MemoryCache,
    LocalStorage,
    SessionStorage,
    IndexedDB,
    CacheApi,
    CookieStorage
}

public static class CacheMethodInfo
{
    public static string GetDisplayName(CacheMethod method) => method switch
    {
        CacheMethod.MemoryCache => "Memory Cache",
        CacheMethod.LocalStorage => "Local Storage",
        CacheMethod.SessionStorage => "Session Storage",
        CacheMethod.IndexedDB => "IndexedDB",
        CacheMethod.CacheApi => "Cache API",
        CacheMethod.CookieStorage => "Cookie Storage",
        _ => method.ToString()
    };

    public static string GetTypeLabel(CacheMethod method) => method switch
    {
        CacheMethod.MemoryCache => "In-RAM",
        CacheMethod.LocalStorage => "Persistent",
        CacheMethod.SessionStorage => "Session-Scoped",
        CacheMethod.IndexedDB => "Async DB",
        CacheMethod.CacheApi => "Network Cache",
        CacheMethod.CookieStorage => "Small / Legacy",
        _ => "Unknown"
    };

    public static string GetDescription(CacheMethod method) => method switch
    {
        CacheMethod.MemoryCache =>
            "Stores data in a C# Dictionary in WebAssembly memory. Fastest possible access but data is lost on page refresh.",
        CacheMethod.LocalStorage =>
            "Browser key-value store persisted across sessions. Synchronous API, typically limited to 5–10 MB.",
        CacheMethod.SessionStorage =>
            "Identical API to localStorage but scoped to the browser tab. Data is cleared when the tab closes.",
        CacheMethod.IndexedDB =>
            "Asynchronous NoSQL database in the browser. Supports large storage (hundreds of MB to GB) with structured data.",
        CacheMethod.CacheApi =>
            "Designed for caching HTTP Request/Response pairs (Service Worker). Asynchronous, supports large storage.",
        CacheMethod.CookieStorage =>
            "Legacy mechanism limited to ~4 KB per cookie. Sent with every HTTP request, primarily used for session tokens.",
        _ => string.Empty
    };

    public static string GetIcon(CacheMethod method) => method switch
    {
        CacheMethod.MemoryCache => "⚡",
        CacheMethod.LocalStorage => "💾",
        CacheMethod.SessionStorage => "📋",
        CacheMethod.IndexedDB => "🗄️",
        CacheMethod.CacheApi => "🌐",
        CacheMethod.CookieStorage => "🍪",
        _ => "❓"
    };

    public static string GetAccentColor(CacheMethod method) => method switch
    {
        CacheMethod.MemoryCache => "#f59e0b",
        CacheMethod.LocalStorage => "#3b82f6",
        CacheMethod.SessionStorage => "#8b5cf6",
        CacheMethod.IndexedDB => "#10b981",
        CacheMethod.CacheApi => "#ec4899",
        CacheMethod.CookieStorage => "#f97316",
        _ => "#6b7280"
    };
}