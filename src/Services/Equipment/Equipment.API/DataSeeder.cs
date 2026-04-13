using Equipment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Equipment.API;

public static class DataSeeder
{
    private static readonly Guid TenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public static async Task SeedAsync(EquipmentDbContext db)
    {
        if (await db.Equipments.CountAsync(e => e.TenantId == TenantId) >= 12) return;

        var now = DateTime.UtcNow;

        var equipments = new List<Domain.Entities.Equipment>
        {
            new() {
                Id = Guid.Parse("a0000001-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "CNC Machining Center DMG Mori", SerialNumber = "DMG-2019-00421",
                Model = "DMU 50", Manufacturer = "DMG Mori", Category = "CNC Machine",
                Location = "Atelier A - Zone 1", Status = "Active",
                PurchaseDate = new DateTime(2019, 6, 15), PurchasePrice = 185000,
                LastMaintenanceDate = now.AddDays(-45), NextMaintenanceDate = now.AddDays(45),
                Description = "Centre d'usinage 5 axes pour pièces de précision",
                Notes = "Dernier étalonnage: janvier 2026", CreatedAt = now.AddDays(-400), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000002-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Presse Hydraulique 200T", SerialNumber = "PH-2018-00155",
                Model = "PH-200", Manufacturer = "Schuler", Category = "Hydraulic Press",
                Location = "Atelier B - Zone 2", Status = "Active",
                PurchaseDate = new DateTime(2018, 3, 10), PurchasePrice = 95000,
                LastMaintenanceDate = now.AddDays(-20), NextMaintenanceDate = now.AddDays(70),
                Description = "Presse hydraulique 200 tonnes pour emboutissage",
                CreatedAt = now.AddDays(-380), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000003-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Compresseur Industriel Atlas Copco", SerialNumber = "AC-GA90-2020",
                Model = "GA 90", Manufacturer = "Atlas Copco", Category = "Compresseur",
                Location = "Salle des machines", Status = "Active",
                PurchaseDate = new DateTime(2020, 9, 1), PurchasePrice = 32000,
                LastMaintenanceDate = now.AddDays(-10), NextMaintenanceDate = now.AddDays(20),
                Description = "Compresseur à vis 90 kW, débit 16 m³/min",
                CreatedAt = now.AddDays(-350), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000004-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Convoyeur à Bande Principal", SerialNumber = "CVB-2021-001",
                Model = "CB-800", Manufacturer = "Interroll", Category = "Manutention",
                Location = "Ligne de production 1", Status = "Maintenance",
                PurchaseDate = new DateTime(2021, 2, 20), PurchasePrice = 48000,
                LastMaintenanceDate = now.AddDays(-2), NextMaintenanceDate = now.AddDays(28),
                Description = "Convoyeur à bande 800 mm, longueur 25 m",
                Notes = "Remplacement courroie en cours", CreatedAt = now.AddDays(-320), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000005-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Groupe Électrogène 150 kVA", SerialNumber = "GE-CAT-2017-088",
                Model = "C150 D5", Manufacturer = "Caterpillar", Category = "Groupe Électrogène",
                Location = "Extérieur - Zone sécurisée", Status = "Active",
                PurchaseDate = new DateTime(2017, 11, 5), PurchasePrice = 62000,
                LastMaintenanceDate = now.AddDays(-90), NextMaintenanceDate = now.AddDays(30),
                Description = "Groupe électrogène secours 150 kVA diesel",
                CreatedAt = now.AddDays(-300), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000006-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Chariot Élévateur Toyota 3T", SerialNumber = "TOY-8FBH30-2022",
                Model = "8FBH30", Manufacturer = "Toyota", Category = "Chariot Élévateur",
                Location = "Entrepôt - Allée centrale", Status = "Active",
                PurchaseDate = new DateTime(2022, 4, 15), PurchasePrice = 28500,
                LastMaintenanceDate = now.AddDays(-30), NextMaintenanceDate = now.AddDays(60),
                Description = "Chariot élévateur électrique 3 tonnes, hauteur 5.5m",
                CreatedAt = now.AddDays(-280), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000007-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Climatisation Industrielle Daikin", SerialNumber = "DAI-VRV-2020-012",
                Model = "REYQ20T", Manufacturer = "Daikin", Category = "CVC",
                Location = "Toit - Bâtiment principal", Status = "Active",
                PurchaseDate = new DateTime(2020, 7, 30), PurchasePrice = 41000,
                LastMaintenanceDate = now.AddDays(-60), NextMaintenanceDate = now.AddDays(30),
                Description = "Système VRV 20 HP pour climatisation des ateliers",
                CreatedAt = now.AddDays(-260), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000008-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Robot Soudeur KUKA KR16", SerialNumber = "KUKA-KR16-2019-334",
                Model = "KR 16 R1610", Manufacturer = "KUKA", Category = "Robot Industriel",
                Location = "Cellule robotisée 3", Status = "Active",
                PurchaseDate = new DateTime(2019, 1, 20), PurchasePrice = 130000,
                LastMaintenanceDate = now.AddDays(-15), NextMaintenanceDate = now.AddDays(75),
                Description = "Robot 6 axes charge utile 16 kg pour soudure MIG/MAG",
                CreatedAt = now.AddDays(-240), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000009-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Machine d'Emballage Automatique", SerialNumber = "PACK-2023-007",
                Model = "FS-1000", Manufacturer = "Bosch Packaging", Category = "Emballage",
                Location = "Ligne de conditionnement", Status = "Active",
                PurchaseDate = new DateTime(2023, 1, 10), PurchasePrice = 75000,
                LastMaintenanceDate = now.AddDays(-7), NextMaintenanceDate = now.AddDays(23),
                Description = "Machine flow-pack automatique 60 cycles/minute",
                CreatedAt = now.AddDays(-200), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000010-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Pompe Centrifuge Grundfos", SerialNumber = "GRU-NK100-2018",
                Model = "NK 100-200", Manufacturer = "Grundfos", Category = "Pompe",
                Location = "Chaufferie", Status = "Active",
                PurchaseDate = new DateTime(2018, 8, 22), PurchasePrice = 8500,
                LastMaintenanceDate = now.AddDays(-120), NextMaintenanceDate = now.AddDays(-30),
                Description = "Pompe centrifuge eau chaude 30 kW, débit 100 m³/h",
                Notes = "Maintenance en retard - planifier intervention", CreatedAt = now.AddDays(-180), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000011-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Tour CNC Mazak", SerialNumber = "MAZ-QT350-2016",
                Model = "QUICK TURN 350", Manufacturer = "Mazak", Category = "CNC Machine",
                Location = "Atelier A - Zone 2", Status = "Inactive",
                PurchaseDate = new DateTime(2016, 5, 3), PurchasePrice = 145000,
                LastMaintenanceDate = now.AddDays(-180), NextMaintenanceDate = null,
                Description = "Tour CNC bibroches pour pièces de révolution jusqu'à Ø 350mm",
                Notes = "En attente de réparation - broche principale HS", CreatedAt = now.AddDays(-160), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000012-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Pont Roulant 5T", SerialNumber = "PR-ABUS-2015-001",
                Model = "ELV 5", Manufacturer = "ABUS", Category = "Manutention",
                Location = "Atelier B - Toiture", Status = "Active",
                PurchaseDate = new DateTime(2015, 10, 15), PurchasePrice = 35000,
                LastMaintenanceDate = now.AddDays(-25), NextMaintenanceDate = now.AddDays(65),
                Description = "Pont roulant monopoutre 5 tonnes, portée 18m",
                CreatedAt = now.AddDays(-140), CreatedBy = "admin@gmao.com"
            },
        };

        var additionalEquipments = new List<Domain.Entities.Equipment>
        {
            new() {
                Id = Guid.Parse("a0000013-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Système de Traitement d'Eau", SerialNumber = "GRU-CRE-2021-003",
                Model = "CR 32-6", Manufacturer = "Grundfos", Category = "Pompe",
                Location = "Chaufferie", Status = "Active",
                PurchaseDate = new DateTime(2021, 4, 12), PurchasePrice = 15000,
                LastMaintenanceDate = now.AddDays(-35), NextMaintenanceDate = now.AddDays(55),
                Description = "Pompe multicellulaire verticale traitement eau process 30 m³/h",
                Notes = "Contrôle qualité eau hebdomadaire", CreatedAt = now.AddDays(-120), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000014-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Transformateur 400kVA", SerialNumber = "SCH-TR400-2016-001",
                Model = "Trihal 400 kVA", Manufacturer = "Schneider Electric", Category = "Électrique",
                Location = "Poste HTA", Status = "Active",
                PurchaseDate = new DateTime(2016, 2, 28), PurchasePrice = 28000,
                LastMaintenanceDate = now.AddDays(-180), NextMaintenanceDate = now.AddDays(185),
                Description = "Transformateur sec 400 kVA 20kV/400V alimentation atelier principal",
                Notes = "Inspection thermographique annuelle obligatoire", CreatedAt = now.AddDays(-110), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("a0000015-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Nacelle Élévatrice 12m", SerialNumber = "HAU-H12TX-2018-022",
                Model = "H 12 TX", Manufacturer = "Haulotte", Category = "Manutention",
                Location = "Zone extérieure - Parking engins", Status = "Inactive",
                PurchaseDate = new DateTime(2018, 7, 19), PurchasePrice = 22000,
                LastMaintenanceDate = now.AddDays(-200), NextMaintenanceDate = null,
                Description = "Nacelle télescopique thermique 12m hauteur de travail, 4x4 tout terrain",
                Notes = "En attente révision CACES - prévoir contrôle avant remise en service", CreatedAt = now.AddDays(-100), CreatedBy = "admin@gmao.com"
            },
        };

        db.Equipments.AddRange(equipments);
        db.Equipments.AddRange(additionalEquipments);
        await db.SaveChangesAsync();
    }
}
