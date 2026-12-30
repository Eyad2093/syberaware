namespace IBT.Application.Features.Scenarios.DTOs;

// DTO = the exact JSON shape sent to the browser. Property names become camelCase in JSON
// (PreTest -> preTest), which is what the React screens already expect.

/// <summary>An answer option of a pre-test or post-test question.</summary>
public record ChoiceDto(string Id, string Label, string Text);

/// <summary>An answer option of a quest level. Points: 2 = best, 1 = partly right, 0 = wrong.</summary>
public record QuestChoiceDto(string Id, string Label, string Text, int Points);

/// <summary>One pre-test or post-test question.</summary>
public record TestScenarioDto(
    string Id,
    string Tag,
    string Prompt,
    IReadOnlyList<ChoiceDto> Choices,
    string CorrectId,
    string Footer,
    string Difficulty = "medium");

/// <summary>The chat sender shown on a quest level.</summary>
public record StickerDto(string Sender, string Time);

/// <summary>The message shown after the player answers a quest level.</summary>
public record FeedbackDto(string Heading, string Summary, string Explanation);

/// <summary>One level of the Cyber Quest.</summary>
public record QuestScenarioDto(
    string Id,
    int QuestNumber,
    int TotalQuests,
    string LevelTitle,
    StickerDto Sticker,
    string Message,
    string ByteTip,
    IReadOnlyList<QuestChoiceDto> Choices,
    string CorrectId,
    int BestPoints,
    FeedbackDto FeedbackCorrect,
    FeedbackDto FeedbackWrong,
    string Footer,
    string Difficulty = "medium",
    FeedbackDto? FeedbackPartial = null);

/// <summary>Everything one dynamic game session needs, returned by GET /api/scenarios.</summary>
public record ScenariosDto(
    IReadOnlyList<TestScenarioDto> PreTest,
    IReadOnlyList<QuestScenarioDto> Quest,
    IReadOnlyList<TestScenarioDto> PostTest,
    IReadOnlyList<string> Topics,
    IReadOnlyList<string> TopicTips,
    string SessionId = "");
