using System.Collections.Concurrent;

using Humanizer;

namespace Rishvi.Modules.Core;

/// <summary>
/// Represents the result of an operation, including success status, messages, errors, and other metadata.
/// </summary>
public class Result
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class with default values.
    /// </summary>
    public Result()
    {
        Success = true;
    }

    public Guid? Id { get; set; }
    public bool Success;
    public string Message;
    public MessageType MessageType = MessageType.Success;
    public IDictionary<string, string> Errors = new ConcurrentDictionary<string, string>();

    private bool? _isRedirect;
    public bool IsRedirect
    {
        get => _isRedirect ?? !string.IsNullOrEmpty(Redirect);
        set => _isRedirect = value;
    }
    public string Redirect;

    public bool ClearForm;

    public Paging Paging = new();

    public dynamic Data;

    #region Helpers

    /// <summary>
    /// Sets the result as an error with the specified message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetError(string message)
    {
        Success = false;
        Message = message;
        MessageType = MessageType.Error;

        return this;
    }

    /// <summary>
    /// Sets the result to indicate a blank redirect.
    /// </summary>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetBlankRedirect()
    {
        IsRedirect = true;

        return this;
    }

    /// <summary>
    /// Sets the result to redirect to the specified URL.
    /// </summary>
    /// <param name="url">The URL to redirect to.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetRedirect(string url)
    {
        Redirect = url;
        return this;
    }

    /// <summary>
    /// Sets the unique identifier for the result.
    /// </summary>
    /// <param name="id">The unique identifier.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetId(Guid id)
    {
        Id = id;
        return this;
    }

    /// <summary>
    /// Sets the result as successful with an optional message.
    /// </summary>
    /// <param name="message">The success message.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetSuccess(string message = null)
    {
        Success = true;

        if (!string.IsNullOrEmpty(message))
        {
            Message = message;
        }

        MessageType = MessageType.Success;

        return this;
    }

    /// <summary>
    /// Sets the result as successful with a formatted message.
    /// </summary>
    /// <param name="message">The success message format.</param>
    /// <param name="args">The arguments to format the message.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetSuccess(string message, params object[] args) => SetSuccess(string.Format(message, args));

    /// <summary>
    /// Clears the form associated with the result.
    /// </summary>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result Clear()
    {
        ClearForm = true;
        return this;
    }

    /// <summary>
    /// Sets the paging information for the result.
    /// </summary>
    /// <param name="page">The current page number.</param>
    /// <param name="size">The size of each page.</param>
    /// <param name="total">The total number of items.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetPaging(int page, int size, int total)
    {
        Paging.Size = size == 0 ? 10 : size;
        Paging.Page = page == 0 ? 1 : page;
        Paging.Total = total;

        return this;
    }

    /// <summary>
    /// Sets the paging information for the result based on a filter DTO.
    /// </summary>
    /// <param name="dto">The filter DTO containing paging information.</param>
    /// <param name="total">The total number of items.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetPaging(BaseFilterDto dto, int total)
    {
        SetPaging(dto?.Page ?? 1, dto?.Size ?? 10, total);

        Paging.SortColumn = (dto?.SortColumn ?? "createdAt").Camelize();
        Paging.SortType = (dto?.SortType ?? "desc").ToLower();

        return this;
    }

    /// <summary>
    /// Sets the data associated with the result.
    /// </summary>
    /// <param name="data">The data to associate with the result.</param>
    /// <returns>The current <see cref="Result"/> instance.</returns>
    public Result SetData(dynamic data)
    {
        Data = data;
        return this;
    }

    /// <summary>
    /// Asynchronously sets the result as an error with the specified message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetErrorAsync(string message) => GetTaskResult(SetError(message));

    /// <summary>
    /// Asynchronously sets the result to indicate a blank redirect.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetBlankRedirectAsync() => GetTaskResult(SetBlankRedirect());

    /// <summary>
    /// Asynchronously sets the result to redirect to the specified URL.
    /// </summary>
    /// <param name="url">The URL to redirect to.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetRedirectAsync(string url) => GetTaskResult(SetRedirect(url));

    /// <summary>
    /// Asynchronously sets the unique identifier for the result.
    /// </summary>
    /// <param name="id">The unique identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetIdAsync(Guid id) => GetTaskResult(SetId(id));

    /// <summary>
    /// Asynchronously sets the result as successful with an optional message.
    /// </summary>
    /// <param name="message">The success message.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetSuccessAsync(string message = null) => GetTaskResult(SetSuccess(message));

    /// <summary>
    /// Asynchronously sets the result as successful with a formatted message.
    /// </summary>
    /// <param name="message">The success message format.</param>
    /// <param name="args">The arguments to format the message.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetSuccessAsync(string message, params object[] args) => GetTaskResult(SetSuccess(message, args));

    /// <summary>
    /// Asynchronously clears the form associated with the result.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> ClearAsync() => GetTaskResult(Clear());

    /// <summary>
    /// Asynchronously sets the paging information for the result.
    /// </summary>
    /// <param name="page">The current page number.</param>
    /// <param name="size">The size of each page.</param>
    /// <param name="total">The total number of items.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetPagingAsync(int page, int size, int total) => GetTaskResult(SetPaging(page, size, total));

    /// <summary>
    /// Asynchronously sets the paging information for the result based on a filter DTO.
    /// </summary>
    /// <param name="dto">The filter DTO containing paging information.</param>
    /// <param name="total">The total number of items.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetPagingAsync(BaseFilterDto dto, int total) => GetTaskResult(SetPaging(dto, total));

    /// <summary>
    /// Asynchronously sets the data associated with the result.
    /// </summary>
    /// <param name="data">The data to associate with the result.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> SetDataAsync(dynamic data) => GetTaskResult(SetData(data));

    /// <summary>
    /// Asynchronously gets the current result as a task.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    public Task<Result> GetTaskResult() => GetTaskResult(this);

    private Task<Result> GetTaskResult(Result result) => Task.FromResult(result);

    #endregion Helpers
}

/// <summary>
/// Represents the type of message.
/// </summary>
public enum MessageType
{
    /// <summary>
    /// Indicates an error message.
    /// </summary>
    Error = 0,

    /// <summary>
    /// Indicates a success message.
    /// </summary>
    Success = 1,

    /// <summary>
    /// Indicates an informational message.
    /// </summary>
    Info = 2,

    /// <summary>
    /// Indicates a warning message.
    /// </summary>
    Warning = 3
}

/// <summary>
/// Represents a paging model that contains information about the current page, 
/// page size, total number of items, and sorting options.
/// </summary>
public class Paging
{
    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Gets the last page number based on the total number of items and page size.
    /// </summary>
    public int LastPage
    {
        get
        {
            if (Page == 0)
            {
                return 0;
            }

            var lastPage = Total / (decimal)Size;

            if (lastPage == 0)
            {
                lastPage = 1;
            }

            return (int)Math.Ceiling(lastPage);
        }
    }

    /// <summary>
    /// Gets or sets the number of items per page.
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Gets or sets the total number of items.
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// Gets or sets the column name by which the items are sorted.
    /// </summary>
    public string SortColumn { get; set; }

    /// <summary>
    /// Gets or sets the sort type (e.g., ascending or descending).
    /// </summary>
    public string SortType { get; set; }
}
