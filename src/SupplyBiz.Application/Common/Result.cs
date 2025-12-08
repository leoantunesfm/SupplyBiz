namespace SupplyBiz.Application.Common;

/// <summary>
/// Classe que encapsula o resultado de uma operação.
/// Permite retornar sucesso ou falha sem uso de exceções para fluxo de controle.
/// 
/// Princípio Clean Code: Evita estruturas condicionais complexas nos consumidores.
/// </summary>
/// <typeparam name="T">Tipo do valor retornado em caso de sucesso</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string? Error { get; }
    public IEnumerable<string> Errors { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Error = null;
        Errors = [];
    }

    private Result(string error)
    {
        IsSuccess = false;
        Value = default;
        Error = error;
        Errors = [error];
    }

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Value = default;
        Error = errors.FirstOrDefault();
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(string error) => new(error);
    public static Result<T> Failure(IEnumerable<string> errors) => new(errors);

    public static implicit operator Result<T>(T value) => Success(value);
}

/// <summary>
/// Classe que encapsula o resultado de uma operação sem valor de retorno.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; }
    public IEnumerable<string> Errors { get; }

    private Result()
    {
        IsSuccess = true;
        Error = null;
        Errors = [];
    }

    private Result(string error)
    {
        IsSuccess = false;
        Error = error;
        Errors = [error];
    }

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Error = errors.FirstOrDefault();
        Errors = errors;
    }

    public static Result Success() => new();
    public static Result Failure(string error) => new(error);
    public static Result Failure(IEnumerable<string> errors) => new(errors);
}
