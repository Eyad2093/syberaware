namespace IBT.Application.Features.Evaluation.DTOs
{

    // Major Weight
    public record CourseOfferingMajorWeightDto(
        Guid Id, string Name, string? Description,
        decimal Percentage, int Order, Guid CourseOfferingId,
        List<CourseOfferingMinorWeightDto> MinorWeights);

    public record CreateMajorWeightDto(
        string Name, string? Description,
        decimal Percentage, int Order, Guid CourseOfferingId);

    // Minor Weight
    public record CourseOfferingMinorWeightDto(
        Guid Id, string Name, string? Description,
        decimal Percentage, int Order, int ChooseBest,
        Guid MajorWeightId);

    public record CreateMinorWeightDto(
        string Name, string? Description,
        decimal Percentage, int Order, int ChooseBest,
        Guid MajorWeightId);

    // Eval Method
    public record EvalMethodDto(
        Guid Id, string Name, string? Description,
        int Order, DateTime? DueDate, decimal MaxPoints,
        Guid MinorWeightId, int QuestionCount);

    public record CreateEvalMethodDto(
        string Name, string? Description,
        int Order, DateTime? DueDate, decimal MaxPoints,
        Guid MinorWeightId);

    // Eval Question
    public record EvalQuestionDto(
        Guid Id, string Name, string? Description,
        int Order, decimal MaxPoints, Guid EvalMethodId);

    public record CreateEvalQuestionDto(
        string Name, string? Description,
        int Order, decimal MaxPoints, Guid EvalMethodId);

    // Eval Question Answer
    public record EvalQuestionAnswerDto(
        Guid Id, Guid StudentId, string StudentName,
        Guid EvalQuestionId, decimal PointsEarned,
        DateTime? GradedAt, Guid? GradedById,
        string? GradedByName, string? Remarks,
        string? TeacherFeedback);

    public record CreateEvalQuestionAnswerDto(
        Guid StudentId, Guid EvalQuestionId,
        decimal PointsEarned, string? Remarks,
        string? TeacherFeedback);

    public record GradeAnswerDto(
        decimal PointsEarned,
        string? Remarks,
        string? TeacherFeedback);
}