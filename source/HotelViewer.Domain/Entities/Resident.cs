using HotelViewer.Domain.Value;

namespace HotelViewer.Domain.Entities;

public record ResidentId(int Value);
public record Fullname(string FirstName, string LastName, string MiddleName);

public enum Sex
{
    Male,
    Female
}

public class Resident
{
    public ResidentId Id { get; private set; }
    public Fullname Name { get; private set; }
    public Address Address { get; private set; }
    public Sex Sex { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }

    public Resident(ResidentId id, Fullname name, Address address, Sex sex, PhoneNumber phoneNumber)
    {
        Id = id;
        Name = name;
        Address = address;
        Sex = sex;
        PhoneNumber = phoneNumber;
    }
}