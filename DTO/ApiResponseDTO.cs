using System;
using System.Text.Json.Serialization;

namespace IdeaCenterExamPrep2026.DTO
{
	public class ApiResponseDTO
	{
		[JsonPropertyName("msg")]
		public string? Msg { get; set; }

		[JsonPropertyName("ideaID")]

		public string? IdeaID { get; set; }
	}
}

