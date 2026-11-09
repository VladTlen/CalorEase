namespace CalorEase.TelegramBot;

public sealed record TelegramBotOptions(IReadOnlySet<long> AllowedChatIds);
