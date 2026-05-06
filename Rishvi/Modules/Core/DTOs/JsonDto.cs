namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents a JSON Data Transfer Object (DTO).
/// </summary>
public class JsonDto
{
    public string Script { get; set; }
    public bool UseIsoDate { get; set; }
    public Cancellationtoken cancellationToken { get; set; }
}

/// <summary>
/// Represents a cancellation token.
/// </summary>
public class Cancellationtoken
{
    private bool IsCancellationRequested = false;
    private bool CanBeCanceled = false;
    public Waithandle WaitHandle { get; set; }
}

/// <summary>
/// Represents a wait handle.
/// </summary>
public class Waithandle
{
    public Handle Handle { get; set; }
    public Safewaithandle SafeWaitHandle { get; set; }
}

/// <summary>
/// Represents a handle.
/// </summary>
public class Handle
{
    private int value = 1224;
}

/// <summary>
/// Represents a safe wait handle.
/// </summary>
public class Safewaithandle
{
    private bool IsInvalid = false;
    private bool IsClosed = false;
}
