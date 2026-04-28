WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<JsInteropService>();

builder.Services.AddScoped<ICacheProvider, MemoryCacheProvider>();
builder.Services.AddScoped<ICacheProvider, LocalStorageCacheProvider>();
builder.Services.AddScoped<ICacheProvider, SessionStorageCacheProvider>();
builder.Services.AddScoped<ICacheProvider, IndexedDbCacheProvider>();
builder.Services.AddScoped<ICacheProvider, CacheApiCacheProvider>();
builder.Services.AddScoped<ICacheProvider, CookieCacheProvider>();

builder.Services.AddScoped<IBenchmarkEngine, BenchmarkEngine>();

builder.Services.AddScoped<StorageSnapshotService>();

await builder.Build().RunAsync();