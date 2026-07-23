# Final Review Fixes — ViveDependencyCheck.cs

**File:** `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs`

## Diff Summary

### Fix 1: Duplicate manifest key on retry (lines 33–38 inserted)
Added a guard at the top of `Fix()`, immediately after reading the manifest. If the Vive
entry already exists (e.g. a previous `Fix()` call wrote it but `Client.Resolve()` failed
offline), the method short-circuits to just `Client.Resolve()` and returns, preventing a
second string insertion that would create a duplicate JSON key.

```csharp
if (Regex.IsMatch(manifest, $"\"{Regex.Escape(VivePackage)}\"\\s*:"))
{
    // Entry already present (e.g. a previous attempt); just retry the resolve.
    Client.Resolve();
    return;
}
```

### Fix 2: Silent no-match in file: branch (lines 52–55 inserted)
After computing `viveSource` via `Regex.Replace` in the `file:` branch, added an equality
check against the original `source`. If the replace found no match (the self package name
was not at the end of the path), `viveSource` equals `source` and we throw
`InvalidOperationException` with an actionable message rather than silently writing an
incorrect manifest entry.

```csharp
if (viveSource == source)
    throw new System.InvalidOperationException(
        $"Cannot derive the {VivePackage} location from '{source}'. Add it to " +
        $"manifest.json manually (sibling folder of this package).");
```

---

## Verification 1 — Compile check (`final-fix-compile.log`)

- **CS errors:** 0
- **Build result:** `Tundra build success (1.24 seconds), 5 items updated`
- **Shutdown:** `Batchmode quit successfully invoked - shutting down!`

## Verification 2 — Regression check (`final-fix-checks.log`)

- **SetupCheck result:** `[SetupCheck] done, 0 failure(s).`
- **All checks PASS**, including ViveDependencyCheck (package installed as embedded local
  package; `Evaluate()` returns true, so `Fix()` is never called during the regression run).
- Unity exited cleanly after `EditorApplication.Exit(0)` was called by `SetupCLI.RunChecks`.
