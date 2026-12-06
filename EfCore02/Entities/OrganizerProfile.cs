using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore02.Entities
{
    internal class OrganizerProfile
    {
        public int Id { get; set; }
        public string? Biography { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? Logo { get; set; }


        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
    }
}
