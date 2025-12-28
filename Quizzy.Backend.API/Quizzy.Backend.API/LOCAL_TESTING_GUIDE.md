# Local Testing Guide for Telegram Bot

## Option 1: Using Polling (Recommended for Local Development)

This is the easiest way to test locally. The bot will poll Telegram servers for new messages instead of using webhooks.

### Setup:

1. **Update `appsettings.json`** (already done):
```json
{
  "TelegramBot": {
    "BotToken": "8414878405:AAFdx-JtEkNGKISiSzuos8quDQI3wGhec6E",
    "WebhookUrl": "https://localhost:7241/api/telegram/webhook",
    "SecretToken": "",
    "UsePolling": true  // ← This enables polling mode
  }
}
```

2. **Start your application**:
```bash
dotnet run
```

3. **Check the logs** - You should see:
```
Telegram bot polling started (local development mode)
```

4. **Test the bot**:
   - Open Telegram
   - Search for your bot
   - Send `/start`
   - Follow the conversation flow

### How Polling Works:
- Your app continuously asks Telegram: "Any new messages?"
- Telegram responds with new messages
- Your app processes them
- No need for public URL or ngrok!

### Advantages:
✅ No external tools needed
✅ Works behind firewall
✅ Simple setup
✅ Perfect for development

### Disadvantages:
❌ Uses more resources (constant polling)
❌ Slight delay (up to 30 seconds)
❌ Not suitable for production

---

## Option 2: Using ngrok (Alternative Method)

If you prefer to test webhooks locally, use ngrok to expose your localhost.

### Setup:

1. **Download ngrok**:
   - Visit: https://ngrok.com/download
   - Extract to a folder

2. **Start your application** on `https://localhost:7241`

3. **Start ngrok** in a separate terminal:
```bash
ngrok http 7241
```

4. **Copy the HTTPS URL** from ngrok output:
```
Forwarding: https://abc123.ngrok.io -> https://localhost:7241
```

5. **Update `appsettings.json`**:
```json
{
  "TelegramBot": {
    "BotToken": "8414878405:AAFdx-JtEkNGKISiSzuos8quDQI3wGhec6E",
    "WebhookUrl": "https://abc123.ngrok.io/api/telegram/webhook",  // ← Use ngrok URL
    "SecretToken": "",
    "UsePolling": false  // ← Disable polling, use webhook
  }
}
```

6. **Restart your application**

7. **Test the bot** in Telegram

### Advantages:
✅ Tests actual webhook flow
✅ More realistic production simulation
✅ Instant message delivery

### Disadvantages:
❌ Requires external tool (ngrok)
❌ ngrok URL changes on each restart (free tier)
❌ More complex setup

---

## Switching Between Modes

### For Local Development:
```json
{
  "UsePolling": true,
  "WebhookUrl": "https://localhost:7241/api/telegram/webhook"  // Ignored when polling
}
```

### For Production:
```json
{
  "UsePolling": false,
  "WebhookUrl": "https://your-production-domain.com/api/telegram/webhook"
}
```

---

## Troubleshooting

### Bot not responding with polling:
1. Check logs for "Telegram bot polling started"
2. Verify bot token is correct
3. Make sure application is running
4. Check if bot is blocked or deleted

### Bot not responding with webhook:
1. Verify ngrok is running
2. Check webhook URL is correct
3. Test webhook endpoint manually:
   ```bash
   curl https://abc123.ngrok.io/api/telegram/health
   ```
4. Check Telegram webhook info:
   ```bash
   curl https://api.telegram.org/bot<YOUR_BOT_TOKEN>/getWebhookInfo
   ```

### Common Issues:

**"Bot token not configured"**
- Check `appsettings.json` has correct `BotToken`

**"Polling stopped"**
- Check application logs for errors
- Restart the application

**"Webhook URL not accessible"**
- Make sure ngrok is running
- Verify the URL in ngrok matches your config
- Check firewall settings

---

## Testing Checklist

- [ ] Application starts without errors
- [ ] Logs show "polling started" or "webhook set"
- [ ] Can find bot in Telegram
- [ ] `/start` command works
- [ ] Point of Sale selection works
- [ ] QR code count input works
- [ ] QR codes are generated
- [ ] Images are received
- [ ] PDF is received

---

## Quick Start (Polling Mode)

1. Set `UsePolling: true` in `appsettings.json`
2. Run: `dotnet run`
3. Open Telegram
4. Send `/start` to your bot
5. Test the flow!

That's it! No ngrok, no public URL needed. 🎉





