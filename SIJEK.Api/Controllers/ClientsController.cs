using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

[ApiController]
[Route("api/clients")]
[Authorize(Roles = "Admin,Ajan Kredi,Sekrete Kredi,Direkte Kredi,Direkte Jeneral,Kontab,Rekouvreman")]
public class ClientsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ClientsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetAll()
    {
        var clients = await _db.Clients
            .Select(c => new ClientDto
            {
                Id = c.Id,
                FullName = c.FullName,
                ClientCode = c.ClientCode,
                Phone = c.Phone,
                Address = c.Address,
                CinNif = c.CinNif,
                Sex = c.Sex,
                BirthDate = c.BirthDate,
                BirthPlace = c.BirthPlace,
                EducationLevel = c.EducationLevel,
                Nickname = c.Nickname,
                MaritalStatus = c.MaritalStatus,
                Profession = c.Profession,
                HomeOwnership = c.HomeOwnership,
                Section = c.Section,
                Locality = c.Locality,
                Zone = c.Zone,
                MotherName = c.MotherName,
                MotherAlive = c.MotherAlive,
                ChildrenCount = c.ChildrenCount,
                DependentsCount = c.DependentsCount,
                BusinessActivity = c.BusinessActivity,
                BusinessSector = c.BusinessSector,
                BusinessAddress = c.BusinessAddress,
                ReferenceName = c.ReferenceName,
                ReferenceAddress = c.ReferenceAddress,
                ReferencePhone = c.ReferencePhone,
                SpouseFullName = c.SpouseFullName,
                SpouseBirthDate = c.SpouseBirthDate,
                SpouseIdNumber = c.SpouseIdNumber,
                SpouseBirthPlace = c.SpouseBirthPlace,
                SpouseProfession = c.SpouseProfession,
                SpouseActivity = c.SpouseActivity,
                SpouseAddress = c.SpouseAddress,
                SpouseSex = c.SpouseSex,
                SpouseSince = c.SpouseSince,
                SpousePhone = c.SpousePhone,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(clients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();

        return Ok(new ClientDto
        {
            Id = client.Id,
            FullName = client.FullName,
            ClientCode = client.ClientCode,
            Phone = client.Phone,
            Address = client.Address,
            CinNif = client.CinNif,
            Sex = client.Sex,
            BirthDate = client.BirthDate,
            BirthPlace = client.BirthPlace,
            EducationLevel = client.EducationLevel,
            Nickname = client.Nickname,
            MaritalStatus = client.MaritalStatus,
            Profession = client.Profession,
            HomeOwnership = client.HomeOwnership,
            Section = client.Section,
            Locality = client.Locality,
            Zone = client.Zone,
            MotherName = client.MotherName,
            MotherAlive = client.MotherAlive,
            ChildrenCount = client.ChildrenCount,
            DependentsCount = client.DependentsCount,
            BusinessActivity = client.BusinessActivity,
            BusinessSector = client.BusinessSector,
            BusinessAddress = client.BusinessAddress,
            ReferenceName = client.ReferenceName,
            ReferenceAddress = client.ReferenceAddress,
            ReferencePhone = client.ReferencePhone,
            SpouseFullName = client.SpouseFullName,
            SpouseBirthDate = client.SpouseBirthDate,
            SpouseIdNumber = client.SpouseIdNumber,
            SpouseBirthPlace = client.SpouseBirthPlace,
            SpouseProfession = client.SpouseProfession,
            SpouseActivity = client.SpouseActivity,
            SpouseAddress = client.SpouseAddress,
            SpouseSex = client.SpouseSex,
            SpouseSince = client.SpouseSince,
            SpousePhone = client.SpousePhone,
            CreatedAt = client.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(CreateClientDto dto)
    {
        if (dto.BirthDate == null)
            return BadRequest("Dat nesans kliyan an obligatwa pou jenere ID.");

        var clientCode = await ClientCodeGenerator.GenerateAsync(_db, dto.FullName, dto.BirthDate);

        var client = new Client
        {
            FullName = dto.FullName,
            ClientCode = clientCode,
            Phone = dto.Phone,
            Address = dto.Address,
            CinNif = dto.CinNif,
            Sex = dto.Sex,
            BirthDate = dto.BirthDate,
            BirthPlace = dto.BirthPlace,
            EducationLevel = dto.EducationLevel,
            Nickname = dto.Nickname,
            MaritalStatus = dto.MaritalStatus,
            Profession = dto.Profession,
            HomeOwnership = dto.HomeOwnership,
            Section = dto.Section,
            Locality = dto.Locality,
            Zone = dto.Zone,
            MotherName = dto.MotherName,
            MotherAlive = dto.MotherAlive,
            ChildrenCount = dto.ChildrenCount,
            DependentsCount = dto.DependentsCount,
            BusinessActivity = dto.BusinessActivity,
            BusinessSector = dto.BusinessSector,
            BusinessAddress = dto.BusinessAddress,
            ReferenceName = dto.ReferenceName,
            ReferenceAddress = dto.ReferenceAddress,
            ReferencePhone = dto.ReferencePhone,
            SpouseFullName = dto.SpouseFullName,
            SpouseBirthDate = dto.SpouseBirthDate,
            SpouseIdNumber = dto.SpouseIdNumber,
            SpouseBirthPlace = dto.SpouseBirthPlace,
            SpouseProfession = dto.SpouseProfession,
            SpouseActivity = dto.SpouseActivity,
            SpouseAddress = dto.SpouseAddress,
            SpouseSex = dto.SpouseSex,
            SpouseSince = dto.SpouseSince,
            SpousePhone = dto.SpousePhone,
            CreatedAt = DateTime.UtcNow
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = client.Id }, new ClientDto
        {
            Id = client.Id,
            FullName = client.FullName,
            ClientCode = client.ClientCode,
            Phone = client.Phone,
            Address = client.Address,
            CinNif = client.CinNif,
            Sex = client.Sex,
            BirthDate = client.BirthDate,
            BirthPlace = client.BirthPlace,
            EducationLevel = client.EducationLevel,
            Nickname = client.Nickname,
            MaritalStatus = client.MaritalStatus,
            Profession = client.Profession,
            HomeOwnership = client.HomeOwnership,
            Section = client.Section,
            Locality = client.Locality,
            Zone = client.Zone,
            MotherName = client.MotherName,
            MotherAlive = client.MotherAlive,
            ChildrenCount = client.ChildrenCount,
            DependentsCount = client.DependentsCount,
            BusinessActivity = client.BusinessActivity,
            BusinessSector = client.BusinessSector,
            BusinessAddress = client.BusinessAddress,
            ReferenceName = client.ReferenceName,
            ReferenceAddress = client.ReferenceAddress,
            ReferencePhone = client.ReferencePhone,
            SpouseFullName = client.SpouseFullName,
            SpouseBirthDate = client.SpouseBirthDate,
            SpouseIdNumber = client.SpouseIdNumber,
            SpouseBirthPlace = client.SpouseBirthPlace,
            SpouseProfession = client.SpouseProfession,
            SpouseActivity = client.SpouseActivity,
            SpouseAddress = client.SpouseAddress,
            SpouseSex = client.SpouseSex,
            SpouseSince = client.SpouseSince,
            SpousePhone = client.SpousePhone,
            CreatedAt = client.CreatedAt
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateClientDto dto)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();

        client.FullName = dto.FullName;
        client.Phone = dto.Phone;
        client.Address = dto.Address;
        client.CinNif = dto.CinNif;
        client.Sex = dto.Sex;
        client.BirthDate = dto.BirthDate;
        client.BirthPlace = dto.BirthPlace;
        client.EducationLevel = dto.EducationLevel;
        client.Nickname = dto.Nickname;
        client.MaritalStatus = dto.MaritalStatus;
        client.Profession = dto.Profession;
        client.HomeOwnership = dto.HomeOwnership;
        client.Section = dto.Section;
        client.Locality = dto.Locality;
        client.Zone = dto.Zone;
        client.MotherName = dto.MotherName;
        client.MotherAlive = dto.MotherAlive;
        client.ChildrenCount = dto.ChildrenCount;
        client.DependentsCount = dto.DependentsCount;
        client.BusinessActivity = dto.BusinessActivity;
        client.BusinessSector = dto.BusinessSector;
        client.BusinessAddress = dto.BusinessAddress;
        client.ReferenceName = dto.ReferenceName;
        client.ReferenceAddress = dto.ReferenceAddress;
        client.ReferencePhone = dto.ReferencePhone;
        client.SpouseFullName = dto.SpouseFullName;
        client.SpouseBirthDate = dto.SpouseBirthDate;
        client.SpouseIdNumber = dto.SpouseIdNumber;
        client.SpouseBirthPlace = dto.SpouseBirthPlace;
        client.SpouseProfession = dto.SpouseProfession;
        client.SpouseActivity = dto.SpouseActivity;
        client.SpouseAddress = dto.SpouseAddress;
        client.SpouseSex = dto.SpouseSex;
        client.SpouseSince = dto.SpouseSince;
        client.SpousePhone = dto.SpousePhone;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();

        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DownloadPdf(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();

        var pdf = GenerateClientPdf(client);
        var fileName = $"{client.ClientCode}_kliyan.pdf";
        return File(pdf, "application/pdf", fileName);
    }

    private static byte[] GenerateClientPdf(Client client)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(24);
                page.Header().Text($"Fichye Kliyan - {client.ClientCode}").SemiBold().FontSize(16);
                page.Content().Column(col =>
                {
                    col.Spacing(8);
                    col.Item().Text($"Non: {client.FullName}");
                    col.Item().Text($"CIN/NIF: {client.CinNif}");
                    col.Item().Text($"Telefòn: {client.Phone}");
                    col.Item().Text($"Adrès: {client.Address}");
                    col.Item().Text($"Dat nesans: {client.BirthDate:yyyy-MM-dd}");
                    col.Item().Text($"Kote li fèt: {client.BirthPlace}");
                    col.Item().Text($"Sèks: {client.Sex}");
                    col.Item().Text($"Nivo etid: {client.EducationLevel}");
                    col.Item().Text($"Aktivite/Komès: {client.BusinessActivity}");
                    col.Item().Text($"Sektè aktivite: {client.BusinessSector}");
                    col.Item().Text($"Adrès aktivite: {client.BusinessAddress}");
                    col.Item().Text($"Referans: {client.ReferenceName} - {client.ReferencePhone}");
                    col.Item().Text($"Manman: {client.MotherName} (Vivan: {client.MotherAlive})");
                    col.Item().Text($"Konjwen: {client.SpouseFullName} - {client.SpousePhone}");
                });
                page.Footer().AlignRight().Text($"Jenere: {DateTime.UtcNow:yyyy-MM-dd}");
            });
        });

        return document.GeneratePdf();
    }
}
