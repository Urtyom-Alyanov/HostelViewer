using HotelViewer.Domain.Value;

namespace HotelViewer.Domain.Entities;

public record HostelId(int Value);

/// <summary>
/// Сама гостиница
/// </summary>
public class Hostel
{
    public HostelId Id { get;  private set; }
    public string Name { get;  private set; }
    public Address Address { get;  private set; }
    public PhoneNumber Number { get;  private set; }
    public OrganizationId OrganizationId { get;  private set; }

    public Hostel(HostelId id, string name, Address address, PhoneNumber number,  OrganizationId organizationId)
    {
        Id = id;
        Name = name;
        Address = address;
        Number = number;
        OrganizationId = organizationId;
    }
}