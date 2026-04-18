namespace Phoenix.Core.Application.Common.Responses;

// Пока что не понятно нужна ли такая штука, пока тестим в одном юзкейсе
public record Response<T>(ResponseStatus ResponseStatus, string Message = "", T? Value = null) where T : class;

public enum ResponseStatus
{
    Success,
    Failure,
}