using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace ApexUniversity.Models
{
    public class Event
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        
        [Required(ErrorMessage = "Description is required")]
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Venue is required")]
        [JsonPropertyName("venue")]
        public string? Venue { get; set; }
        
        [JsonPropertyName("date")]
        public string? Date { get; set; }
        
        [JsonPropertyName("endDate")]
        public string? EndDate { get; set; }
        
        [JsonPropertyName("category")]
        public string? Category { get; set; } // Upcoming, Ongoing
        
        [JsonPropertyName("cover")]
        public string? Cover { get; set; } // Base64 or URL
    }

    public class RSVP
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        [JsonPropertyName("eventTitle")]
        public string? EventTitle { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [JsonPropertyName("studentName")]
        public string? StudentName { get; set; }

        [Required(ErrorMessage = "Email is required"), EmailAddress]
        [JsonPropertyName("studentEmail")]
        public string? StudentEmail { get; set; }

        [JsonPropertyName("registrationDate")]
        public string? RegistrationDate { get; set; }

        [JsonPropertyName("joined")]
        public bool Joined { get; set; }
    }

    public class EventFeedback
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [Required]
        [JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        [JsonPropertyName("eventTitle")]
        public string? EventTitle { get; set; }

        [Required]
        [JsonPropertyName("studentName")]
        public string? StudentName { get; set; }

        [Required, EmailAddress]
        [JsonPropertyName("studentEmail")]
        public string? StudentEmail { get; set; }

        [Required]
        [JsonPropertyName("rating")]
        public string? Rating { get; set; } // 1-5

        [Required]
        [JsonPropertyName("comments")]
        public string? Comments { get; set; }

        [JsonPropertyName("confirmAttendance")]
        public bool ConfirmAttendance { get; set; }

        [JsonPropertyName("isJoined")]
        public bool IsJoined { get; set; }
    }
}
