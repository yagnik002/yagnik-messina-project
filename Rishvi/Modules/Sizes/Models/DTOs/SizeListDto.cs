namespace Rishvi.Modules.Sizes.Models.DTOs;

public class SizeListDto
{
	// Admin List Properties
	public Guid Id { get; set; }
	public Guid CategoryId { get; set; }
	public string CategoryName { get; set; }
	public Guid GenderId { get; set; }
	public string GenderText { get; set; }
	public string SizeName { get; set; }
	public string SizeTitle { get; set; }
	public Guid CreatedById { get; set; }

	public string CreatedBy { get; set; }
	public DateTime CreatedAt { get; set; }
}
