# Telegram Bot Setup Guide

## Overview

This Telegram bot allows authorized staff to generate QR codes through a conversational interface. The bot supports:
- Viewing available Points of Sale
- Selecting a Point of Sale
- Generating multiple QR codes
- Receiving QR codes as images and PDF files

## Prerequisites

1. A Telegram Bot Token (obtain from [@BotFather](https://t.me/botfather))
2. A publicly accessible HTTPS URL for webhook (required for production)
3. Database migration for new entities

## Configuration

### 1. Get Telegram Bot Token

1. Open Telegram and search for [@BotFather](https://t.me/botfather)
2. Send `/newbot` command
3. Follow the instructions to create a bot
4. Copy the bot token provided

### 2. Update appsettings.json

Add or update the `TelegramBot` section in `appsettings.json`:

```json
{
  "TelegramBot": {
    "BotToken": "YOUR_BOT_TOKEN_HERE",
    "WebhookUrl": "https://your-domain.com/api/telegram/webhook",
    "SecretToken": ""  // Optional: for webhook security
  }
}
```

**Important:**
- `BotToken`: Your bot token from BotFather
- `WebhookUrl`: Your public HTTPS URL + `/api/telegram/webhook`
- `SecretToken`: Optional secret token for webhook verification (recommended for production)

### 3. Database Migration

Run the following commands to create and apply the migration:

```bash
dotnet ef migrations add AddTelegramBotSupport
dotnet ef database update
```

This will create the `TelegramConversationStates` table to store user conversation state.

## Installation

### Required NuGet Packages

The following packages are already added to the project:

- **Telegram.Bot** (v19.0.0) - Telegram Bot API client
- **QRCoder** (v1.6.0) - QR code image generation
- **QuestPDF** (v2024.10.3) - PDF generation
- **System.Drawing.Common** (v9.0.0) - Image processing

## Usage

### Starting the Bot

1. Start your application
2. The webhook will be automatically configured on startup
3. Open Telegram and search for your bot
4. Send `/start` to begin

### Bot Commands

- `/start` - Start the bot and view Points of Sale
- `/cancel` - Cancel the current operation

### Conversation Flow

1. **Start Command**: User sends `/start`
   - Bot displays list of available Points of Sale as inline buttons

2. **Select Point of Sale**: User clicks on a Point of Sale button
   - Bot saves the selection and asks for QR code count

3. **Enter QR Code Count**: User sends a number (1-500)
   - Bot validates the input
   - Bot generates the requested QR codes

4. **Receive Results**: 
   - Bot sends QR codes as images (in batches)
   - Bot sends a PDF file containing all QR codes

## API Endpoints

### Webhook Endpoint

- **POST** `/api/telegram/webhook`
  - Receives Telegram updates
  - Returns 200 OK immediately (async processing)

### Health Check

- **GET** `/api/telegram/health`
  - Returns bot service health status

## Architecture

### Components

1. **TelegramWebhookController**: Receives webhook updates from Telegram
2. **TelegramBotService**: Handles conversation flow and business logic
3. **QrCodeImageService**: Generates QR code images
4. **QrCodePdfService**: Generates PDF files with QR codes
5. **PointOfSaleService**: Manages Point of Sale data
6. **QrCodeService**: Handles QR code generation (existing service)

### Conversation State

The bot uses `TelegramConversationState` entity to track user progress:
- `TelegramUserId`: Unique Telegram user ID
- `SelectedPointOfSaleId`: Currently selected Point of Sale
- `CurrentStep`: Current step in conversation (enum)
- `PendingQrCount`: Number of QR codes to generate

### State Management

- State is persisted in the database
- Each user has one active conversation state
- State is reset after successful QR code generation
- State can be cancelled with `/cancel` command

## Error Handling

- Invalid inputs are handled gracefully with user-friendly messages
- All errors are logged for debugging
- Users receive error messages via Telegram
- Webhook errors don't crash the application

## Security Considerations

1. **Webhook Security**: Use `SecretToken` in production
2. **Bot Token**: Keep bot token secure (use environment variables or secrets)
3. **Authorization**: Currently simplified - add role-based access if needed
4. **Rate Limiting**: Telegram has rate limits - bot handles delays between batches

## Troubleshooting

### Bot Not Responding

1. Check if webhook is set correctly:
   ```bash
   curl https://api.telegram.org/bot<YOUR_BOT_TOKEN>/getWebhookInfo
   ```

2. Verify bot token in appsettings.json
3. Check application logs for errors
4. Ensure webhook URL is publicly accessible via HTTPS

### QR Codes Not Generating

1. Verify Points of Sale exist in database
2. Verify Subjects exist in database (QR codes are linked to subjects)
3. Check database connection
4. Review application logs

### PDF Generation Issues

1. Ensure QuestPDF license is set (Community license is used)
2. Check image generation service
3. Verify QR code data is valid

## Development Notes

- The bot uses the first available Subject for QR code generation
- You may want to make Subject selection configurable in the future
- Maximum QR code count is 500 per request
- Images are sent in batches of 10 (Telegram limit)
- PDF contains 2 QR codes per row

## Future Enhancements

- [ ] Subject selection in bot conversation
- [ ] Role-based authorization
- [ ] Multi-language support (Arabic/English)
- [ ] Webhook secret token validation
- [ ] Conversation state cleanup (old states)
- [ ] Batch QR code download as ZIP
- [ ] QR code statistics and reporting





