namespace Rishvi.Modules.Sizes.Models.DTOs;

public class SizeEditDto
{
	public Guid Id { get; set; }
	public Guid CategoryId { get; set; }
	public Guid GenderId { get; set; }
	public string SizeName { get; set; }
	public string SizeTitle { get; set; }
	public bool IsActive { get; set; }
	// Edit Properties
}
