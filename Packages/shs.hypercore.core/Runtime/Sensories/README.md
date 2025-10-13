# Haptics Integration

1. Add `HapticsManager` to a scene that needs tactile feedback. It registers the `IHaptics` facade with the existing `ServiceLocator`, so any `[Inject] IHaptics` field will be satisfied automatically.
2. Implement one or more `IHapticsProvider` components or scriptable assets that wrap the native/device SDK of choice. Providers simply need to answer capability queries and translate the `TryTrigger` calls into the platform API.
3. Assign providers to the manager (via the `providerSources` list or by parenting them under the manager in the hierarchy). The manager picks the first available provider and exposes a no-op fallback when none are ready.
4. In gameplay code, call `TryTrigger` or `TryTriggerPattern` on the injected `IHaptics` service. Always prefer the boolean return values to gracefully handle devices without haptic support.

For automated tests or environments without haptics hardware, rely on the built-in null provider by leaving the manager without providers.
