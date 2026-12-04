# Portable client core

Single source for `Jalsa.Client` immutable public snapshots, play intent, transport boundary and one-pending-command session controller. Targets netstandard2.1/C#9 with no dependencies on UnityEngine, HTTP, serialization, server rules, storage or authentication. Desktop `client/Jalsa.Client` references this assembly; its concrete wire decoder remains internal to the trusted adapter/test assemblies.

This is a prepared local UPM package, not yet referenced in the Unity manifest. No installed Unity packages, approved UI or gameplay have been changed. Register and compose it with a Unity-native local transport in the next bounded stage; never copy the sources into Assets or load the net10 desktop adapter there.

Clock boundary: `IClientClock.GetElapsedTime` must be monotonic; UTC only produces the RetryNotBefore display hint. `MonotonicClientClock` uses Stopwatch and DateTimeOffset.UtcNow, both available in the installed Unity netstandard2.1 reference set.

An ambiguous POST outcome retains the exact PlayIntent for explicit retry. There is no automatic request queue, offline replay, auth, persistence or optimistic mutation. Close suppresses late publication but cannot undo a server commit or necessarily cancel transport I/O. Consumers must drop previously captured private views when changing context and await/dispose transport work.

Run `tooling/test-client.ps1` for desktop executable specifications, and `tooling/check-client-core.ps1` for C#9 binding against installed Unity references. Passing source binding is not an editor/player/device/IL2CPP proof.
