namespace Rishvi.Modules.Core.DTOs;

/// <summary>
/// Represents a data transfer object with an ID, and name.
/// </summary>
public class IdNameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

/// <summary>
/// Represents a data transfer object with an ID (int), and name.
/// </summary>
public class IdNameIntDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}

/// <summary>
/// Represents a data transfer object that contains lists of dynamic values for review users,
/// database form submissions, and studio form submissions.
/// </summary>
public class IdNameValueListDto
{
    public List<dynamic> ReviewUsers { get; set; }
    public List<dynamic> DatabaseFormSubmission { get; set; }
    public List<dynamic> StudioFormSubmissiont { get; set; }
}
