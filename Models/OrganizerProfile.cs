using System;

public class OrganizerProfile
{
    public int OrganizerId { get; set; }

    public string Bio { get; set; }
    public string Website { get; set; }
    public string LogoUrl { get; set; }

    public Organizer Organizer { get; set; }
}