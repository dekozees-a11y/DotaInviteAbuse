# Upgrade SteamKit2 to 3.3.0

This branch updates the SteamKit2 NuGet package to 3.3.0.

What I changed
- Updated PackageReference in `DotaInviteAbuse.csproj` to `SteamKit2` version `3.3.0`.

What I couldn't do in this environment
- I cannot run `dotnet restore` or `dotnet build` from here. Please run the build locally or let CI run it.

How to test locally
1. git clone https://github.com/dekozees-a11y/DotaInviteAbuse.git
2. git checkout update/steamkit2-3.3.0
3. dotnet restore
4. dotnet build -c Release

If build fails
- Paste the `dotnet build` output here and I'll prepare fixes and push additional commits to this branch.

Common areas to check (Dota GC handlers)
- Services/DotaClient.cs
  - OnLoggedOn: creation of `ClientGCMsgProtobuf<CMsgClientHello>` and `ClientMsgProtobuf<CMsgClientGamesPlayed>` should still be valid.
  - OnGCMessage and event invocation: ensure null-safe event invocation.
- Services/DotaTeamService.cs
  - Creation/deserialization of `ClientGCMsgProtobuf<T>` from `IPacketGCMsg` (used in `messageMap`) — verify constructors if build errors appear.

How to open a PR (two options)
A) Using GitHub UI (quick)
- Go to https://github.com/dekozees-a11y/DotaInviteAbuse
- Click Compare & pull request (for the branch `update/steamkit2-3.3.0`) and create a PR targeting `OnRaptor/DotaInviteAbuse:main` (or default branch).

B) Using gh CLI (recommended if you have it)
- gh auth login
- gh repo fork OnRaptor/DotaInviteAbuse --remote=true --clone=false (if you haven't forked)
- git fetch origin update/steamkit2-3.3.0
- gh pr create --base main --head dekozees-a11y:update/steamkit2-3.3.0 --title "chore: update SteamKit2 to 3.3.0" --body-file PR_UPGRADE_STEAMKIT.md --repo OnRaptor/DotaInviteAbuse

If you want me to open the PR for you
- I can prepare the PR body here and you can paste it into the PR description, or grant me permission to create PRs in the upstream repo and I'll open it.

Next steps I can take (choose):
1) Wait for you to run build and paste errors here — I'll fix and push additional commits. (recommended)
2) Proactively make small safety fixes (null-check event invocations) and push them to this branch, then open PR content for you to review. (I can do this now.)
3) If you grant permission, I can open the PR in the upstream repo. (I currently don't have permission to create PRs in OnRaptor/DotaInviteAbuse.)


