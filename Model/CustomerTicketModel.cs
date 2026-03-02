using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerTicketAPI.Models
{
    [Table("CustSupportTickets", Schema = "dbo")]
    public class CustSupportTicket
    {
        [Key]
        [Column("Ticket_ID")]
        public int? TicketId { get; set; }

        [Column("Status")]
        [StringLength(50)]
        public required string Status { get; set; }

        [Column("Priority")]
        [StringLength(50)]
        public string? Priority { get; set; }

        [Column("Source")]
        [StringLength(50)]
        public required string Source { get; set; }

        [Column("Topic")]
        public string? Topic { get; set; }

        [Column("Agent_Group")]
        [StringLength(50)]
        public string? AgentGroup { get; set; }

        [Column("Agent_Name")]
        [StringLength(100)]
        public string? AgentName { get; set; }

        [Column("Created_time")]
        public DateTime? CreatedTime { get; set; }

        [Column("Expected_SLA_to_resolve")]
        public DateTime? ExpectedSLAToResolve { get; set; }

        [Column("Expected_SLA_to_first_response")]
        public DateTime? ExpectedSLAToFirstResponse { get; set; }

        [Column("First_response_time")]
        public DateTime? FirstResponseTime { get; set; }

        [Column("SLA_For_first_response")]
        [StringLength(50)]
        public string? SLAForFirstResponse { get; set; }

        [Column("Resolution_time")]
        public DateTime? ResolutionTime { get; set; }

        [Column("SLA_For_Resolution")]
        [StringLength(50)]
        public string? SLAForResolution { get; set; }

        [Column("Close_time")]
        public DateTime? CloseTime { get; set; }

        [Column("Agent_interactions")]
        public int? AgentInteractions { get; set; }

        [Column("Survey_results")]
        public int? SurveyResults { get; set; }

        [Column("Product_group")]
        public string? ProductGroup { get; set; }

        [Column("Support_Level")]
        [StringLength(50)]
        public string? SupportLevel { get; set; }

        [Column("Country")]
        [StringLength(100)]
        public string? Country { get; set; }

        [Column("Latitude")]
        public double? Latitude { get; set; }

        [Column("Longitude")]
        public double? Longitude { get; set; }
    }
}