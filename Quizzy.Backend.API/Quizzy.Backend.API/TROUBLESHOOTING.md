# Troubleshooting: Bot Not Responding

## Quick Checklist

When you run the project and send `/start` but nothing happens, check these:

### 1. Check Application Logs

Look for these log messages when the app starts:

✅ **Good signs:**
```
Configuring Telegram bot with token: 8414878405...
Bot connected successfully! Bot username: @YourBotName
🚀 Starting Telegram bot polling...
✅ Telegram bot polling started successfully (local development mode)
📱 Bot is ready! Send /start to your bot in Telegram.
```

❌ **Bad signs:**
```
Telegram bot token not configured
Failed to connect to Telegram bot
Error setting up Telegram webhook
```

### 2. Verify Configuration

Check `appsettings.json`:
```json
{
  "TelegramBot": {
    "BotToken": "8414878405:AAFdx-JtEkNGKISiSzuos8quDQI3wGhec6E",
    "UsePolling": true  // ← Must be true for local testing
  }
}
```

### 3. Test Bot Token

Test if your bot token is valid:
```bash
curl https://api.telegram.org/bot8414878405:AAFdx-JtEkNGKISiSzuos8quDQI3wGhec6E/getMe
```

Should return bot information. If you get an error, the token is invalid.

### 4. Check Database Connection

The bot needs database access for:
- Conversation state
- Points of Sale
- Subjects
- QR code storage

Make sure your database connection string is correct in `appsettings.json`.

### 5. Verify Points of Sale Exist

The bot needs at least one Point of Sale in the database. Check:
- Do you have PointOfSale records?
- Are they not soft-deleted?

### 6. Check for Exceptions

Look for any red error messages in the console. Common issues:

**"Telegram bot token not configured"**
- Fix: Check `appsettings.json` has correct `BotToken`

**"Failed to connect to Telegram bot"**
- Fix: Verify bot token is correct
- Fix: Check internet connection
- Fix: Bot might be deleted/blocked

**"No points of sale are available"**
- Fix: Add PointOfSale records to database

**"No subjects are available"**
- Fix: Add Subject records to database

### 7. Enable Detailed Logging

Update `appsettings.json` to see more details:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Quizzy.Backend.Service.Services.TelegramBotService": "Debug",
      "Quizzy.Backend.API": "Debug"
    }
  }
}
```

### 8. Test Manually

After starting the app, check logs for:
```
Received X update(s) from Telegram
Processing message from user 123456789 (@username): /start
User 123456789 sent /start command
```

If you see these, the bot is receiving messages but might have an error processing them.

### 9. Common Issues & Solutions

#### Issue: No logs at all
**Solution:** 
- Make sure application is running
- Check if there are startup errors
- Verify `UsePolling: true` in config

#### Issue: "Polling started" but no updates received
**Solution:**
- Wait up to 30 seconds (polling timeout)
- Make sure you're messaging the correct bot
- Check if bot is blocked

#### Issue: Updates received but no response
**Solution:**
- Check for exceptions in logs
- Verify database connection
- Check if Points of Sale exist
- Look for "Error handling Telegram update" messages

#### Issue: "Bot connected successfully" but polling doesn't start
**Solution:**
- Check if `UsePolling: true` is set
- Look for "Polling mode enabled" message
- Verify no exceptions after "Bot connected"

### 10. Debug Steps

1. **Start the application**
2. **Watch the console** for startup messages
3. **Send `/start` to your bot**
4. **Check console** for:
   - "Received X update(s)"
   - "Processing message"
   - Any error messages
5. **Share the logs** if still not working

### 11. Manual Test

Test if the webhook endpoint works (even in polling mode):
```bash
curl https://localhost:7241/api/telegram/health
```

Should return: `{"status":"ok","service":"telegram-webhook"}`

---

## Still Not Working?

1. **Check all logs** from application start to when you send `/start`
2. **Verify bot token** is correct and bot exists
3. **Ensure database** has required data (PointOfSale, Subject)
4. **Check internet connection** (bot needs to reach Telegram API)
5. **Restart the application** after any config changes

---

## Expected Log Flow

When everything works correctly, you should see:

```
[Startup]
Configuring Telegram bot with token: 8414878405...
Bot connected successfully! Bot username: @YourBotName
Polling mode enabled. Deleting any existing webhook...
Existing webhook deleted (if any)
🚀 Starting Telegram bot polling...
✅ Telegram bot polling started successfully (local development mode)
📱 Bot is ready! Send /start to your bot in Telegram.

[When you send /start]
Received 1 update(s) from Telegram
Processing update ID: 123, Type: Message
Processing message from user 123456789 (@username): /start
User 123456789 sent /start command
Handling start command...
```

If you see different logs, share them for further debugging!





