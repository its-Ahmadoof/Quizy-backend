namespace Quizzy.Backend.Core.Enums;

/// <summary>
/// Represents the current step in the Telegram bot conversation flow
/// </summary>
public enum BotStep
{
    None,
    SelectingPointOfSale,
    SelectingSubject,
    WaitingForQrCount,
    Processing
}





