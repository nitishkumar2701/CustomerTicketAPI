using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerTicketAPI.Queries
{
    public static class SqlQueries
    {
        public const string AllTicketsViewQuery = "Select * from dbo.v_AllTickets";
        public const string ActiveTicketsViewQuery = "Select * from dbo.v_ActiveTickets";
        public const string ClosedTicketsViewQuery = "Select * from dbo.v_ClosedTickets";
        public const string ResolvedTicketsViewQuery = "Select * from dbo.v_ResolvedTickets";
    }
}