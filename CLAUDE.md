# Slingshot Evolution (Dino Surf)

## Project Info
- **Unity Version:** 2022.3.62f2 (LTS)
- **Render Pipeline:** URP 14.0.12
- **Company:** Tummy Games
- **Bundle IDs:** `com.tummygames.dinosurf` (Android/iOS), `com.tummygames.slingshotevolution` (Standalone)
- **Min Android SDK:** 29, Target: 36
- **Scenes:** Preload (index 0), Game (index 1)

## CI/CD — GitHub Actions

### Overview
Android builds run via **GameCI** on GitHub Actions with two trigger modes:
- **Manual dispatch** — click "Run workflow" in the Actions tab (for test builds)
- **Tag push** — push a `v*` tag to trigger a release build (e.g. `git tag v1.0.0 && git push origin v1.0.0`)

Tag builds default to `.aab` format. Manual builds let you choose `.apk` or `.aab`.

### Files
- `.github/workflows/build-android.yml` — GitHub Actions workflow
- `Assets/Editor/BuildScript.cs` — Unity C# build script invoked by CI

### Required GitHub Secrets
Set these in **repo → Settings → Secrets and variables → Actions**:

| Secret | Description |
|--------|-------------|
| `UNITY_LICENSE` | Unity license file content (`.ulf`) |
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |
| `ANDROID_KEYSTORE_BASE64` | Base64-encoded `.keystore` file |
| `ANDROID_KEYSTORE_NAME` | Keystore filename (e.g. `user.keystore`) |
| `ANDROID_KEYSTORE_PASS` | Keystore password |
| `ANDROID_KEYALIAS_NAME` | Key alias name |
| `ANDROID_KEYALIAS_PASS` | Key alias password |
| `SLACK_WEBHOOK_URL` | Slack incoming webhook URL |

### How to get Unity License for CI
1. Use the GameCI activation workflow: https://game.ci/docs/github/activation
2. Run the activation workflow, download the `.alf` file
3. Go to https://license.unity3d.com/manual and upload the `.alf`
4. Download the `.ulf` file
5. Paste the entire `.ulf` content as the `UNITY_LICENSE` secret

### How to Base64-encode your Keystore
```bash
base64 -i your-keystore.keystore | pbcopy  # macOS — copies to clipboard
```
Paste the result as `ANDROID_KEYSTORE_BASE64` secret.

### Slack Webhook Setup
1. Go to https://api.slack.com/apps → Create New App → From Scratch
2. Enable **Incoming Webhooks** → Add New Webhook to Workspace
3. Pick the channel → Copy the webhook URL
4. Set it as `SLACK_WEBHOOK_URL` secret

### Build Artifacts
- Builds are uploaded as GitHub Actions artifacts (14-day retention)
- Download from the workflow run page in the Actions tab

## Future CI/CD Expansion (Not yet implemented)
- **Tier 2:** Fastlane + Google Play upload, iOS builds, Firebase App Distribution
- **Tier 3:** Auto-deploy to Play Store beta on tag, TestFlight upload, rich Slack messages with QR codes
