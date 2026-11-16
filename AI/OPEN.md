# Open items

As of 2026-11-16. Close an item by moving its outcome into `HISTORY.md` (decisions) or `VERIFICATION.md` (checks), and
deleting it here.

The findings of 2026-11-11 are fixed for 3.2.0 (`PLANS/RECOMMENDED_WAY_TO_FIX.md`, every item ticked; `HISTORY.md`,
2026-11-16). What is left is Zoltán's part of the release, and what was found on the way.

## Waiting for Zoltán

- **The 3.2.0 release.** Committed on 2026-11-16 (`/commit.changes`, subject `v3.2.0`; 53 tests on each of the five
  targets before the commit; the commit message lists what breaks under "Compatibility"). Zoltán's steps left:
  `dotnet build -c Release` now, after the commit, so the `.nuspec` records the release commit, then publish.
- **The 3.2.0 package in `artifacts/` was built before the commit** (found 2026-11-16, at the start of
  `/commit.changes`): a Release build at 11:35:22, not a command of the AI session, wrote it (63 188 bytes, SHA-256
  `49b1438e97fe1b9a…`). Its dlls are those of the committed source (compiled at 09:26:34, after the last source change),
  but its `.nuspec` records commit `2f4525e`, the 3.1.0 commit. Do not publish it; the Release build after the commit
  replaces it.
- **The 3.1.0 package in `artifacts/` is overwritten** (found 2026-11-16): at 09:07:54 a Release build with the default
  `PackageOutputPath` replaced the package of 2026-11-02 (SHA-256 `982e27a79c9c4ec4…`, 51 690 bytes) with a build of
  the working copy of that moment (60 832 bytes: five targets, Forge.Next.Formatters 3.4.0, `LangVersion` `latest`, the
  `.nuspec` records commit `2f4525e`). It was not a command of the AI session: its only Release build of that morning
  went to a temporary folder at 09:03, and the hash was unchanged after it (`VERIFICATION.md`). No other copy of the
  original is on this machine (not in the NuGet cache). If 3.1.0 is published, nuget.org has the original. Do not
  publish the file in `artifacts/` as 3.1.0; delete or replace it only on Zoltán's word.

## Not verified yet

- **The published state:** whether 3.0.0 and 3.1.0 are published, and whether the published files are the ones that
  were in `artifacts/` (the `.nuspec` of the original 3.1.0 recorded commit `a7c2345`, the 3.0.0 commit). Not checked
  against nuget.org: `! curl -s https://api.nuget.org/v3-flatcontainer/forge.next.formatters.newtonsoft/index.json`
  shows the published versions.

## Ideas, not decided

- **Test code:** Shouldly and NSubstitute are referenced by the test project but not used (Forge.Next.Formatters removed
  its unused Shouldly reference in 3.4.0).
