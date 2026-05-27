namespace HotelViewer.Domain.Entities;

public record OrganizationId(int Value);

/// <summary>
/// Организация, управляющая гостиницами
/// </summary>
public class Organization
{
    public HostelId OrganizationId { get;  private set; }
    public string Name { get;  private set; }

    public Organization(HostelId organizationId, string name)
    {
        OrganizationId = organizationId;
        Name = name;
    }
}