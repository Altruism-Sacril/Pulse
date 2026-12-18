<p align="center">
  <img src="docs/pulse-mark.png" width="92" height="92" alt="Pulse">
</p>
<h1 align="center">Pulse</h1>
<p align="center">Choose a frame limit and audio processing rate for osu!lazer on Windows.</p>
<p align="center">
  <a href="https://github.com/Altruism-Sacril/Pulse/releases/latest/download/Pulse.exe"><strong>Download Pulse.exe</strong></a>
  · <a href="https://github.com/Altruism-Sacril/Pulse/releases/download/v2.0.0/Pulse-v2.0.0-win-x64.zip">ZIP with guides</a>
  · <a href="https://github.com/Altruism-Sacril/Pulse/releases/latest">Release notes</a>
</p>
<p align="center">
  English · <a href="README.ru.md">Русский</a> · <a href="START-ZH.txt">简体中文</a>
</p>

> [!WARNING]
> Pulse is an independent third-party add-on. Approval for use on Bancho is unconfirmed. We cannot rule out an account restriction or ban. Use Pulse at your own risk.

<p align="center">
  <img src="docs/pulse.png" width="610" alt="Pulse on Windows with 2000 FPS and 1000 Hz selected">
</p>

## Start playing

1. Install [osu!lazer](https://osu.ppy.sh/home/download) on Windows 10 or 11 x64. Start the game once. In Graphics, set **Frame limiter** to **Unlimited** and **Threading mode** to **Multi-threaded**. Close the game.
2. Open **Pulse.exe**. If the game isn't detected, select **Find osu!lazer** and choose its `osu!.exe`.
3. Start with **2000 FPS** and **1000 Hz**. Choose **Install and play**. If you're updating from 1.0 or 1.1, review your saved rates and choose **Update and play**.
4. Check the folder and read the warning before confirming. Pulse applies your rates when the game loads. You can play in your usual mode without opening the in-game settings.

To change rates later, close the game, open Pulse and choose **Save and play**. To turn Pulse off, close the game and select **Remove add-on**. Launching the game directly still loads installed add-ons.

## Choose your rates

| Control | What it does |
| --- | --- |
| **2000 / 4000 FPS** | Sets a target of 0.50 / 0.25 ms per frame. The same rate applies to game updates and input processing. |
| **Custom** | Accepts a whole number from 1000 to 8000 FPS. |
| **Uncapped** | Removes Pulse's rate limit on drawing, updates and input processing. CPU and GPU load can increase. |
| **Audio processing** | Sets the target for processing sound commands to 1000, 2000 or 4000 Hz. At 1000 Hz the target is one update per millisecond. |

The pink ring shows the **target time per frame**. Actual FPS depends on your hardware, renderer and driver settings. Measuring end-to-end input latency requires a separate test. Pulse leaves your mouse polling rate and Windows audio format unchanged. If you hear crackling or see stutters, return audio to 1000 Hz and lower the FPS limit.

## Files and compatibility

Pulse stores `osu.Game.Rulesets.Pulse.dll` and `Pulse.rates` in the `rulesets` folder of your lazer data directory. You can remove these two files manually while the game is closed. Language and game path preferences are stored in `%LOCALAPPDATA%\Pulse`. Pulse leaves the game executable, `framework.ini` and Windows system settings unchanged.

Version 2.0 was tested with the libraries from osu!lazer `2026.1215.0-lazer` and osu!framework `2026.1117.0` on an isolated test host. Sign-in, score submission and live gameplay FPS were not tested. If an update breaks compatibility, remove the add-on. Avoid running multiple frame limiters at once.

<details>
<summary><strong>Verify your download</strong></summary>

The Windows executable is unsigned. In PowerShell, open the download folder and run

```powershell
Get-FileHash -LiteralPath .\Pulse.exe -Algorithm SHA256
```

Compare the result with the [published checksums](Pulse-SHA256SUMS.txt). If they differ, download a fresh copy from [Releases](https://github.com/Altruism-Sacril/Pulse/releases/latest).

</details>

This repository hosts the Windows release, guides and checksums for Pulse 2.0. The v2 application source is private. GitHub's automatic source archives for v2 contain the public documentation and assets. [Usage terms](NOTICE.md) · [Third-party notices](THIRD-PARTY-NOTICES.md)

## Donate

| Asset | Network | Address |
| --- | --- | --- |
| BTC | Bitcoin | `bc1qpsnuvzdjs4w8za9uuxdz5h57ppxkl3mswqptp9` |
| ETH | Ethereum | `0x861897bff95057ffe99F272841E8c152B708d1b6` |
| USDT | TRC20 · TRON | `TEAcKnaSowfaeZetdQhAqMekiVqrWoFx4p` |
| USDT | ERC20 · Ethereum | `0x861897bff95057ffe99F272841E8c152B708d1b6` |
