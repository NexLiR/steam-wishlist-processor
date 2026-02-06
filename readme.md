# Steam Discovery Queue Auto-Wishlister

A C# console tool that automates generating Steam Discovery Queues and adding games to your Wishlist. Useful for automatically collecting trading cards during Steam Sales.

## Prerequisites & Build

1. Install the **[.NET 10.0 SDK](https://dotnet.microsoft.com/download)**.
2. Open a terminal in the project folder and run:
```bash
dotnet publish -c Release -p:PublishSingleFile=true --self-contained false

```


*The executable will be in:* `bin/Release/net10.0/publish/`

## How to Get Cookies

You need your browser cookies to authenticate the bot:

1. Log in to [Steam Store](https://store.steampowered.com) in your browser.
2. Press **F12** -> Go to **Application** (or Storage) tab -> **Cookies**.
3. Copy the values for:
* `sessionid`
* `steamLoginSecure`



## Usage

Run the tool via command line (CMD/PowerShell):

```powershell
./SteamDiscoveryBot.exe "<sessionid>" "<steamLoginSecure>" <QueueCount>

```

**Example (3 queues):**

```powershell
./SteamDiscoveryBot.exe "8f3a2b1c" "76561198000%7C%7C..." 3

```

> **Note:** The bot includes built-in delays and anti-detection logic to protect your account.

## ⚠️ Disclaimer

This tool is for educational purposes only. Use at your own risk. The author is not responsible for any account restrictions.