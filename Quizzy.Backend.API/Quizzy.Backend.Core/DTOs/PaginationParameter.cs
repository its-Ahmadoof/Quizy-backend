namespace Quizzy.Backend.Core.DTOs;

public record PaginationParameter(int Page = 1, int PerPage = 1000);
