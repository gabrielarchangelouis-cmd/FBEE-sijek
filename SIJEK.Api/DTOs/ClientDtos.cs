public class ClientDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string ClientCode { get; set; } = default!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? CinNif { get; set; }
    public string? Sex { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? EducationLevel { get; set; }
    public string? Nickname { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Profession { get; set; }
    public string? HomeOwnership { get; set; }
    public string? Section { get; set; }
    public string? Locality { get; set; }
    public string? Zone { get; set; }
    public string? MotherName { get; set; }
    public bool? MotherAlive { get; set; }
    public int? ChildrenCount { get; set; }
    public int? DependentsCount { get; set; }
    public string? BusinessActivity { get; set; }
    public string? BusinessSector { get; set; }
    public string? BusinessAddress { get; set; }
    public string? ReferenceName { get; set; }
    public string? ReferenceAddress { get; set; }
    public string? ReferencePhone { get; set; }
    public string? SpouseFullName { get; set; }
    public DateTime? SpouseBirthDate { get; set; }
    public string? SpouseIdNumber { get; set; }
    public string? SpouseBirthPlace { get; set; }
    public string? SpouseProfession { get; set; }
    public string? SpouseActivity { get; set; }
    public string? SpouseAddress { get; set; }
    public string? SpouseSex { get; set; }
    public string? SpouseSince { get; set; }
    public string? SpousePhone { get; set; }
    public string? ProfilePhotoDataUrl { get; set; }
    public string? IdPhotoDataUrl { get; set; }
    public decimal? GpsLatitude { get; set; }
    public decimal? GpsLongitude { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateClientDto
{
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? CinNif { get; set; }
    public string? Sex { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? EducationLevel { get; set; }
    public string? Nickname { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Profession { get; set; }
    public string? HomeOwnership { get; set; }
    public string? Section { get; set; }
    public string? Locality { get; set; }
    public string? Zone { get; set; }
    public string? MotherName { get; set; }
    public bool? MotherAlive { get; set; }
    public int? ChildrenCount { get; set; }
    public int? DependentsCount { get; set; }
    public string? BusinessActivity { get; set; }
    public string? BusinessSector { get; set; }
    public string? BusinessAddress { get; set; }
    public string? ReferenceName { get; set; }
    public string? ReferenceAddress { get; set; }
    public string? ReferencePhone { get; set; }
    public string? SpouseFullName { get; set; }
    public DateTime? SpouseBirthDate { get; set; }
    public string? SpouseIdNumber { get; set; }
    public string? SpouseBirthPlace { get; set; }
    public string? SpouseProfession { get; set; }
    public string? SpouseActivity { get; set; }
    public string? SpouseAddress { get; set; }
    public string? SpouseSex { get; set; }
    public string? SpouseSince { get; set; }
    public string? SpousePhone { get; set; }
    public string? ProfilePhotoDataUrl { get; set; }
    public string? IdPhotoDataUrl { get; set; }
    public decimal? GpsLatitude { get; set; }
    public decimal? GpsLongitude { get; set; }
}

public class UpdateClientDto
{
    public string FullName { get; set; } = default!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? CinNif { get; set; }
    public string? Sex { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? EducationLevel { get; set; }
    public string? Nickname { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Profession { get; set; }
    public string? HomeOwnership { get; set; }
    public string? Section { get; set; }
    public string? Locality { get; set; }
    public string? Zone { get; set; }
    public string? MotherName { get; set; }
    public bool? MotherAlive { get; set; }
    public int? ChildrenCount { get; set; }
    public int? DependentsCount { get; set; }
    public string? BusinessActivity { get; set; }
    public string? BusinessSector { get; set; }
    public string? BusinessAddress { get; set; }
    public string? ReferenceName { get; set; }
    public string? ReferenceAddress { get; set; }
    public string? ReferencePhone { get; set; }
    public string? SpouseFullName { get; set; }
    public DateTime? SpouseBirthDate { get; set; }
    public string? SpouseIdNumber { get; set; }
    public string? SpouseBirthPlace { get; set; }
    public string? SpouseProfession { get; set; }
    public string? SpouseActivity { get; set; }
    public string? SpouseAddress { get; set; }
    public string? SpouseSex { get; set; }
    public string? SpouseSince { get; set; }
    public string? SpousePhone { get; set; }
    public string? ProfilePhotoDataUrl { get; set; }
    public string? IdPhotoDataUrl { get; set; }
    public decimal? GpsLatitude { get; set; }
    public decimal? GpsLongitude { get; set; }
}
