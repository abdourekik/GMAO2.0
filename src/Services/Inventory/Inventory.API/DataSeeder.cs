using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API;

public static class DataSeeder
{
    private static readonly Guid TenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    // Supplier IDs
    private static readonly Guid SupFacom    = Guid.Parse("c0000001-0000-0000-0000-000000000001");
    private static readonly Guid SupRSComp   = Guid.Parse("c0000002-0000-0000-0000-000000000001");
    private static readonly Guid SupGrainger = Guid.Parse("c0000003-0000-0000-0000-000000000001");
    private static readonly Guid SupSKF      = Guid.Parse("c0000004-0000-0000-0000-000000000001");

    // SparePart IDs
    private static readonly Guid SpBearing6205 = Guid.Parse("d0000001-0000-0000-0000-000000000001");
    private static readonly Guid SpBearing6308 = Guid.Parse("d0000002-0000-0000-0000-000000000001");
    private static readonly Guid SpBeltV100    = Guid.Parse("d0000003-0000-0000-0000-000000000001");
    private static readonly Guid SpBeltCB800   = Guid.Parse("d0000004-0000-0000-0000-000000000001");
    private static readonly Guid SpFilterHP250 = Guid.Parse("d0000005-0000-0000-0000-000000000001");
    private static readonly Guid SpFilterAir90 = Guid.Parse("d0000006-0000-0000-0000-000000000001");
    private static readonly Guid SpFilterOil90 = Guid.Parse("d0000007-0000-0000-0000-000000000001");
    private static readonly Guid SpSealKit     = Guid.Parse("d0000008-0000-0000-0000-000000000001");
    private static readonly Guid SpOilSaw5W30  = Guid.Parse("d0000009-0000-0000-0000-000000000001");
    private static readonly Guid SpOilHydro46  = Guid.Parse("d0000010-0000-0000-0000-000000000001");
    private static readonly Guid SpFuse63A     = Guid.Parse("d0000011-0000-0000-0000-000000000001");
    private static readonly Guid SpContactor   = Guid.Parse("d0000012-0000-0000-0000-000000000001");
    private static readonly Guid SpSparkPlug   = Guid.Parse("d0000013-0000-0000-0000-000000000001");
    private static readonly Guid SpWeldWire     = Guid.Parse("d0000014-0000-0000-0000-000000000001");
    private static readonly Guid SpKukaHarness = Guid.Parse("d0000015-0000-0000-0000-000000000001");
    private static readonly Guid SpSealOring   = Guid.Parse("d0000016-0000-0000-0000-000000000001");
    private static readonly Guid SpLubricant   = Guid.Parse("d0000017-0000-0000-0000-000000000001");
    private static readonly Guid SpBattery12V  = Guid.Parse("d0000018-0000-0000-0000-000000000001");
    private static readonly Guid SpRelayPLC    = Guid.Parse("d0000019-0000-0000-0000-000000000001");
    private static readonly Guid SpCoolantG11  = Guid.Parse("d0000020-0000-0000-0000-000000000001");

    public static async Task SeedAsync(InventoryDbContext db)
    {
        if (await db.Suppliers.AnyAsync(s => s.TenantId == TenantId)) return;

        var now = DateTime.UtcNow;

        var suppliers = new List<Supplier>
        {
            new() {
                Id = SupFacom, TenantId = TenantId,
                CompanyName = "FACOM Distribution France",
                ContactPerson = "Marie Leclerc",
                Email = "commandes@facom-distribution.fr",
                Phone = "+33 1 47 23 55 00",
                Address = "15 rue de l'Industrie, 93100 Montreuil, France",
                Rating = 5,
                CreatedAt = now.AddDays(-500), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SupRSComp, TenantId = TenantId,
                CompanyName = "RS Components SAS",
                ContactPerson = "Thomas Girard",
                Email = "pro@rs-components.fr",
                Phone = "+33 3 88 20 24 00",
                Address = "2 rue des Coopérateurs, 67000 Strasbourg, France",
                Rating = 4,
                CreatedAt = now.AddDays(-480), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SupGrainger, TenantId = TenantId,
                CompanyName = "Grainger Industrial Supply Europe",
                ContactPerson = "Isabelle Moreau",
                Email = "i.moreau@grainger.eu",
                Phone = "+33 1 55 12 30 00",
                Address = "Tour Atlantique, La Défense, 92400 Courbevoie, France",
                Rating = 4,
                CreatedAt = now.AddDays(-460), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SupSKF, TenantId = TenantId,
                CompanyName = "SKF France SA",
                ContactPerson = "Laurent Petit",
                Email = "l.petit@skf.com",
                Phone = "+33 1 43 99 80 80",
                Address = "30 rue d'Alsace, 92300 Levallois-Perret, France",
                Rating = 5,
                CreatedAt = now.AddDays(-450), CreatedBy = "admin@gmao.com"
            },
        };

        var spareParts = new List<SparePart>
        {
            new() {
                Id = SpBearing6205, TenantId = TenantId,
                PartNumber = "SKF-6205-2RS", Name = "Roulement à billes 6205-2RS",
                Description = "Roulement rigide à billes, 2 joints, dim. 25x52x15mm, charge dynamique 14.8kN",
                Category = "Roulements", Manufacturer = "SKF",
                UnitPrice = 12.50m, QuantityInStock = 24, MinimumStockLevel = 5, ReorderLevel = 10,
                Location = "Rayon A1 - Case 3", SupplierId = SupSKF,
                CreatedAt = now.AddDays(-450), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpBearing6308, TenantId = TenantId,
                PartNumber = "SKF-6308-C3", Name = "Roulement à billes 6308-C3",
                Description = "Roulement rigide à billes jeu C3, 40x90x23mm, pour applications haute vitesse",
                Category = "Roulements", Manufacturer = "SKF",
                UnitPrice = 28.80m, QuantityInStock = 12, MinimumStockLevel = 3, ReorderLevel = 6,
                Location = "Rayon A1 - Case 4", SupplierId = SupSKF,
                CreatedAt = now.AddDays(-440), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpBeltV100, TenantId = TenantId,
                PartNumber = "GATES-SPA-1600", Name = "Courroie trapézoïdale SPA-1600",
                Description = "Courroie trapézoïdale classique, profil SPA, longueur primitive 1600mm",
                Category = "Courroies", Manufacturer = "Gates",
                UnitPrice = 18.90m, QuantityInStock = 8, MinimumStockLevel = 2, ReorderLevel = 4,
                Location = "Rayon B2 - Case 1", SupplierId = SupGrainger,
                CreatedAt = now.AddDays(-430), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpBeltCB800, TenantId = TenantId,
                PartNumber = "CB-800-001-BELT", Name = "Courroie convoyeur CB-800 (25m)",
                Description = "Courroie plate 800mm de large, 25m de long, épaisseur 8mm, EP-315/3 caoutchouc",
                Category = "Courroies", Manufacturer = "Dunlop",
                UnitPrice = 1850.00m, QuantityInStock = 1, MinimumStockLevel = 1, ReorderLevel = 1,
                Location = "Zone stockage grands formats", SupplierId = SupGrainger,
                CreatedAt = now.AddDays(-420), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpFilterHP250, TenantId = TenantId,
                PartNumber = "HYDAC-0500R010BN4HC", Name = "Filtre hydraulique haute pression HP-250",
                Description = "Élément filtrant retour, 10 microns absolu, compatible presse hydraulique 200T",
                Category = "Filtres", Manufacturer = "HYDAC",
                UnitPrice = 65.00m, QuantityInStock = 6, MinimumStockLevel = 2, ReorderLevel = 4,
                Location = "Rayon C1 - Case 2", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-410), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpFilterAir90, TenantId = TenantId,
                PartNumber = "AC-GA90-AIRFILTER", Name = "Filtre à air compresseur GA90",
                Description = "Filtre à air inlet pour Atlas Copco GA90, réf. 1613872600",
                Category = "Filtres", Manufacturer = "Atlas Copco",
                UnitPrice = 89.50m, QuantityInStock = 3, MinimumStockLevel = 1, ReorderLevel = 2,
                Location = "Rayon C1 - Case 5", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-400), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpFilterOil90, TenantId = TenantId,
                PartNumber = "AC-GA90-OILFILTER", Name = "Filtre à huile compresseur GA90",
                Description = "Filtre à huile pour Atlas Copco GA90, réf. 1613610500",
                Category = "Filtres", Manufacturer = "Atlas Copco",
                UnitPrice = 54.20m, QuantityInStock = 3, MinimumStockLevel = 1, ReorderLevel = 2,
                Location = "Rayon C1 - Case 6", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-400), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpSealKit, TenantId = TenantId,
                PartNumber = "SCH-PH200-SEALKIT", Name = "Kit joints vérin principal presse 200T",
                Description = "Kit complet joints NBR pour vérin Ø200mm: bague de guidage, joint torique, racleur",
                Category = "Joints et étanchéité", Manufacturer = "Schuler",
                UnitPrice = 142.00m, QuantityInStock = 2, MinimumStockLevel = 1, ReorderLevel = 2,
                Location = "Rayon D2 - Case 1", SupplierId = SupGrainger,
                CreatedAt = now.AddDays(-390), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpOilSaw5W30, TenantId = TenantId,
                PartNumber = "TOTAL-QUARTZ-5W30-20L", Name = "Huile moteur 5W-30 (bidon 20L)",
                Description = "Huile moteur synthétique Total Quartz 9000 5W-30 ACEA C3, bidon 20 litres",
                Category = "Lubrifiants", Manufacturer = "Total",
                UnitPrice = 89.00m, QuantityInStock = 5, MinimumStockLevel = 2, ReorderLevel = 3,
                Location = "Zone produits chimiques - Rayon 1", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-380), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpOilHydro46, TenantId = TenantId,
                PartNumber = "TOTAL-AZOLLA-46-200L", Name = "Huile hydraulique ISO VG 46 (fût 200L)",
                Description = "Huile hydraulique antiwear Total Azolla ZS 46, fût 200 litres",
                Category = "Lubrifiants", Manufacturer = "Total",
                UnitPrice = 520.00m, QuantityInStock = 2, MinimumStockLevel = 1, ReorderLevel = 1,
                Location = "Zone produits chimiques - Rayon 2", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-370), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpFuse63A, TenantId = TenantId,
                PartNumber = "LEGRAND-63A-aM", Name = "Fusible 63A aM (boite de 10)",
                Description = "Fusibles cylindriques 10x38mm, 63A, type aM (accompagnement moteur), 500V",
                Category = "Électricité", Manufacturer = "Legrand",
                UnitPrice = 22.50m, QuantityInStock = 4, MinimumStockLevel = 2, ReorderLevel = 3,
                Location = "Rayon E1 - Case 1", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-360), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpContactor, TenantId = TenantId,
                PartNumber = "SCHNEIDER-LC1D40A", Name = "Contacteur tripolaire 40A Schneider",
                Description = "Contacteur tesys D, 3P, 40A, bobine 230Vac, LC1D40AP7",
                Category = "Électricité", Manufacturer = "Schneider Electric",
                UnitPrice = 87.60m, QuantityInStock = 3, MinimumStockLevel = 1, ReorderLevel = 2,
                Location = "Rayon E1 - Case 8", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-350), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpSparkPlug, TenantId = TenantId,
                PartNumber = "CAT-GE-SPARKPLUG", Name = "Bougie allumage groupe électrogène Caterpillar",
                Description = "Bougie d'allumage OEM Caterpillar pour C150 D5, culot M18, gap 0.7mm",
                Category = "Moteur", Manufacturer = "Caterpillar",
                UnitPrice = 38.00m, QuantityInStock = 8, MinimumStockLevel = 4, ReorderLevel = 6,
                Location = "Rayon F2 - Case 3", SupplierId = SupGrainger,
                CreatedAt = now.AddDays(-340), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpWeldWire, TenantId = TenantId,
                PartNumber = "LINCOLN-ER70S6-15KG", Name = "Fil à souder MIG ER70S6 Ø1.0mm (15kg)",
                Description = "Fil d'apport MIG/MAG acier ER70S-6, diamètre 1.0mm, bobine 15 kg",
                Category = "Consommables soudure", Manufacturer = "Lincoln Electric",
                UnitPrice = 68.00m, QuantityInStock = 12, MinimumStockLevel = 3, ReorderLevel = 6,
                Location = "Rayon G1 - Case 1", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-330), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpKukaHarness, TenantId = TenantId,
                PartNumber = "KUKA-KR16-HARNESS-J3", Name = "Faisceau câbles robot KUKA KR16 axe J3",
                Description = "Faisceau de câbles complet pour axe J3 KUKA KR16 R1610, réf. 00-111-882",
                Category = "Robotique", Manufacturer = "KUKA",
                UnitPrice = 1240.00m, QuantityInStock = 1, MinimumStockLevel = 0, ReorderLevel = 1,
                Location = "Armoire pièces critiques", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-320), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpSealOring, TenantId = TenantId,
                PartNumber = "PARKER-ORING-25x3-NBR", Name = "Joint torique NBR Ø25x3mm (sachet 10 pcs)",
                Description = "Joint torique NBR 70 shore, diam. intérieur 25mm, section 3mm, sachet 10 pièces",
                Category = "Joints et étanchéité", Manufacturer = "Parker",
                UnitPrice = 8.50m, QuantityInStock = 15, MinimumStockLevel = 5, ReorderLevel = 10,
                Location = "Rayon D1 - Case 5", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-310), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpLubricant, TenantId = TenantId,
                PartNumber = "KLUBER-ISOFLEX-NBU15", Name = "Graisse haute vitesse Klüber Isoflex NBU15 (180g)",
                Description = "Graisse basse viscosité pour roulements haute vitesse, compatible broche CNC",
                Category = "Lubrifiants", Manufacturer = "Klüber Lubrication",
                UnitPrice = 45.00m, QuantityInStock = 6, MinimumStockLevel = 2, ReorderLevel = 4,
                Location = "Zone produits chimiques - Rayon 3", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-300), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpBattery12V, TenantId = TenantId,
                PartNumber = "YUASA-12V-100AH", Name = "Batterie démarrage 12V 100Ah",
                Description = "Batterie plomb-acide démarrage 12V 100Ah, bornes B1, CCA 760A",
                Category = "Électricité", Manufacturer = "Yuasa",
                UnitPrice = 128.00m, QuantityInStock = 2, MinimumStockLevel = 1, ReorderLevel = 1,
                Location = "Rayon E2 - Case 1", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-290), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpRelayPLC, TenantId = TenantId,
                PartNumber = "WEIDMULLER-RELAY-24VDC", Name = "Relais interface 24VDC / 250VAC (10pcs)",
                Description = "Relais embrochable, bobine 24VDC, contact 8A 250VAC, boîtier DIL, Weidmüller",
                Category = "Électricité", Manufacturer = "Weidmüller",
                UnitPrice = 145.00m, QuantityInStock = 2, MinimumStockLevel = 1, ReorderLevel = 2,
                Location = "Rayon E1 - Case 12", SupplierId = SupRSComp,
                CreatedAt = now.AddDays(-280), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = SpCoolantG11, TenantId = TenantId,
                PartNumber = "TOTAL-GLYCOMIX-G11-5L", Name = "Liquide de refroidissement G11 (5L)",
                Description = "Liquide de refroidissement Total Coolelf Auto Supra -37°C G11, bidon 5L",
                Category = "Lubrifiants", Manufacturer = "Total",
                UnitPrice = 16.90m, QuantityInStock = 1, MinimumStockLevel = 2, ReorderLevel = 4,
                Location = "Zone produits chimiques - Rayon 1", SupplierId = SupFacom,
                CreatedAt = now.AddDays(-270), CreatedBy = "admin@gmao.com"
            },
        };

        // Work order reference IDs for movements
        var woConveyor = Guid.Parse("b0000004-0000-0000-0000-000000000001");
        var woPresse   = Guid.Parse("b0000001-0000-0000-0000-000000000001");
        var woForklift = Guid.Parse("b0000003-0000-0000-0000-000000000001");

        var movements = new List<InventoryMovement>
        {
            // Initial stock-in for bearings
            new() {
                Id = Guid.Parse("e0000001-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockIn, Quantity = 30,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Commande initiale stock roulements", CreatedAt = now.AddDays(-450), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000002-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockOut, Quantity = 6,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.WorkOrder, ReferenceId = woConveyor,
                Notes = "Remplacement roulements convoyeur", CreatedAt = now.AddDays(-40), CreatedBy = "tech@gmao.com"
            },
            // Conveyor belt usage
            new() {
                Id = Guid.Parse("e0000003-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpBeltCB800, MovementType = MovementType.StockIn, Quantity = 2,
                UnitPrice = 1850.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Commande urgente remplacement courroie convoyeur", CreatedAt = now.AddDays(-5), CreatedBy = "manager@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000004-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpBeltCB800, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 1850.00m, ReferenceType = ReferenceType.WorkOrder, ReferenceId = woConveyor,
                Notes = "Courroie utilisée pour remplacement convoyeur en cours", CreatedAt = now.AddDays(-2), CreatedBy = "tech@gmao.com"
            },
            // Hydraulic filter for press maintenance
            new() {
                Id = Guid.Parse("e0000005-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockIn, Quantity = 8,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement filtres hydrauliques", CreatedAt = now.AddDays(-90), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000006-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockOut, Quantity = 2,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.WorkOrder, ReferenceId = woPresse,
                Notes = "Filtres utilisés maintenance trimestrielle presse", CreatedAt = now.AddDays(-22), CreatedBy = "tech@gmao.com"
            },
            // Oil for forklift
            new() {
                Id = Guid.Parse("e0000007-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpOilSaw5W30, MovementType = MovementType.StockIn, Quantity = 8,
                UnitPrice = 89.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Stock huile moteur chariot élévateur", CreatedAt = now.AddDays(-120), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000008-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpOilSaw5W30, MovementType = MovementType.StockOut, Quantity = 3,
                UnitPrice = 89.00m, ReferenceType = ReferenceType.WorkOrder, ReferenceId = woForklift,
                Notes = "Vidange chariot élévateur Toyota", CreatedAt = now.AddDays(-31), CreatedBy = "tech@gmao.com"
            },
            // KUKA cable harness ordered
            new() {
                Id = Guid.Parse("e0000009-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpKukaHarness, MovementType = MovementType.StockIn, Quantity = 1,
                UnitPrice = 1240.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Faisceau câbles KUKA commandé suite diagnostic usure axe J3", CreatedAt = now.AddDays(-3), CreatedBy = "tech@gmao.com"
            },
            // Coolant low stock adjustment
            new() {
                Id = Guid.Parse("e0000010-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpCoolantG11, MovementType = MovementType.StockOut, Quantity = 4,
                UnitPrice = 16.90m, ReferenceType = ReferenceType.WorkOrder,
                Notes = "Appoint liquide de refroidissement machines CNC", CreatedAt = now.AddDays(-15), CreatedBy = "tech@gmao.com"
            },
        };

        // Historical inventory movements — 24 records spread across 6 months
        var historicalMovements = new List<InventoryMovement>
        {
            // ── Month -6 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000020-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockIn, Quantity = 4,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement trimestriel filtres hydrauliques HP-250",
                CreatedAt = now.AddMonths(-6).AddDays(-2), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000020-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockOut, Quantity = 2,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000020-0000-0000-0000-000000000002"),
                Notes = "Filtres consommés - remplacement joint vérin presse 200T",
                CreatedAt = now.AddMonths(-6).AddDays(6), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000020-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockIn, Quantity = 10,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Commande roulements SKF 6205 stock de sécurité",
                CreatedAt = now.AddMonths(-6).AddDays(-1), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000020-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpLubricant, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 45.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000020-0000-0000-0000-000000000001"),
                Notes = "Graisse Klüber consommée - maintenance CNC DMG Mori",
                CreatedAt = now.AddMonths(-6).AddDays(1), CreatedBy = "tech@gmao.com"
            },

            // ── Month -5 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000030-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpOilHydro46, MovementType = MovementType.StockIn, Quantity = 1,
                UnitPrice = 520.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement huile hydraulique ISO VG 46 fût 200L",
                CreatedAt = now.AddMonths(-5).AddDays(-3), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000030-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockOut, Quantity = 4,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000030-0000-0000-0000-000000000001"),
                Notes = "Roulements consommés - maintenance rouleaux convoyeur CB-800",
                CreatedAt = now.AddMonths(-5), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000030-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpWeldWire, MovementType = MovementType.StockIn, Quantity = 5,
                UnitPrice = 68.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement fil soudure MIG ER70S6",
                CreatedAt = now.AddMonths(-5).AddDays(-2), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000030-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpWeldWire, MovementType = MovementType.StockOut, Quantity = 2,
                UnitPrice = 68.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000030-0000-0000-0000-000000000004"),
                Notes = "Fil soudure consommé - remplacement faisceau robot KUKA",
                CreatedAt = now.AddMonths(-5).AddDays(15), CreatedBy = "tech@gmao.com"
            },

            // ── Month -4 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000040-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterAir90, MovementType = MovementType.StockIn, Quantity = 3,
                UnitPrice = 89.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Stock filtres air compresseur GA90 - anticipation maintenance",
                CreatedAt = now.AddMonths(-4).AddDays(-5), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000040-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpFilterAir90, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 89.50m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000040-0000-0000-0000-000000000003"),
                Notes = "Filtre air consommé - maintenance 2000h compresseur GA90",
                CreatedAt = now.AddMonths(-4).AddDays(10), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000040-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpLubricant, MovementType = MovementType.StockIn, Quantity = 4,
                UnitPrice = 45.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement graisse Klüber Isoflex NBU15",
                CreatedAt = now.AddMonths(-4).AddDays(-3), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000040-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpOilSaw5W30, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 89.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000040-0000-0000-0000-000000000004"),
                Notes = "Huile moteur consommée - vidange 500h chariot élévateur",
                CreatedAt = now.AddMonths(-4).AddDays(15), CreatedBy = "tech@gmao.com"
            },

            // ── Month -3 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000050-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockIn, Quantity = 4,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement trimestriel filtres hydrauliques",
                CreatedAt = now.AddMonths(-3).AddDays(-5), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000050-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpFilterHP250, MovementType = MovementType.StockOut, Quantity = 2,
                UnitPrice = 65.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000050-0000-0000-0000-000000000002"),
                Notes = "Filtres consommés - remplacement joint vérin secondaire presse",
                CreatedAt = now.AddMonths(-3).AddDays(5), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000050-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpSealOring, MovementType = MovementType.StockIn, Quantity = 20,
                UnitPrice = 8.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement joints toriques NBR Ø25x3mm",
                CreatedAt = now.AddMonths(-3).AddDays(-4), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000050-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpLubricant, MovementType = MovementType.StockOut, Quantity = 2,
                UnitPrice = 45.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000050-0000-0000-0000-000000000001"),
                Notes = "Graisse Klüber consommée - lubrification broche et axes CNC",
                CreatedAt = now.AddMonths(-3), CreatedBy = "tech@gmao.com"
            },

            // ── Month -2 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000060-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockIn, Quantity = 12,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Commande roulements SKF suite remplacement broche CNC",
                CreatedAt = now.AddMonths(-2).AddDays(-6), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000060-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpBearing6205, MovementType = MovementType.StockOut, Quantity = 3,
                UnitPrice = 12.50m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000060-0000-0000-0000-000000000001"),
                Notes = "Roulements consommés - remplacement encodeur axe X CNC",
                CreatedAt = now.AddMonths(-2).AddDays(1), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000060-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpOilSaw5W30, MovementType = MovementType.StockIn, Quantity = 4,
                UnitPrice = 89.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement huile moteur 5W-30",
                CreatedAt = now.AddMonths(-2).AddDays(-4), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000060-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpOilSaw5W30, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 89.00m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000060-0000-0000-0000-000000000004"),
                Notes = "Huile consommée - réparation mât télescopique chariot",
                CreatedAt = now.AddMonths(-2).AddDays(13), CreatedBy = "tech@gmao.com"
            },

            // ── Month -1 ─────────────────────────────────────────────────────────
            new() {
                Id = Guid.Parse("e0000070-0000-0000-0000-000000000001"), TenantId = TenantId,
                SparePartId = SpFilterAir90, MovementType = MovementType.StockIn, Quantity = 2,
                UnitPrice = 89.50m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement filtres air compresseur GA90",
                CreatedAt = now.AddMonths(-1).AddDays(-5), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000070-0000-0000-0000-000000000002"), TenantId = TenantId,
                SparePartId = SpFilterAir90, MovementType = MovementType.StockOut, Quantity = 1,
                UnitPrice = 89.50m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000070-0000-0000-0000-000000000003"),
                Notes = "Filtre air consommé - maintenance préventive 2000h compresseur",
                CreatedAt = now.AddMonths(-1).AddDays(9), CreatedBy = "tech@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000070-0000-0000-0000-000000000003"), TenantId = TenantId,
                SparePartId = SpWeldWire, MovementType = MovementType.StockIn, Quantity = 3,
                UnitPrice = 68.00m, ReferenceType = ReferenceType.Purchase,
                Notes = "Réapprovisionnement fil à souder MIG pour robot KUKA",
                CreatedAt = now.AddMonths(-1).AddDays(-4), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("e0000070-0000-0000-0000-000000000004"), TenantId = TenantId,
                SparePartId = SpSealOring, MovementType = MovementType.StockOut, Quantity = 5,
                UnitPrice = 8.50m, ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = Guid.Parse("b0000070-0000-0000-0000-000000000002"),
                Notes = "Joints toriques consommés - remplacement filtre retour presse",
                CreatedAt = now.AddMonths(-1).AddDays(4), CreatedBy = "tech@gmao.com"
            },
        };

        db.Suppliers.AddRange(suppliers);
        db.SpareParts.AddRange(spareParts);
        db.InventoryMovements.AddRange(movements);
        db.InventoryMovements.AddRange(historicalMovements);
        await db.SaveChangesAsync();
    }
}
