using Microsoft.EntityFrameworkCore;
using Planning.Domain.Entities;
using Planning.Domain.Enums;
using Planning.Infrastructure.Data;

namespace Planning.API;

public static class DataSeeder
{
    private static readonly Guid TenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    // Equipment IDs matching Equipment service seed data
    private static readonly Guid EqCNC        = Guid.Parse("a0000001-0000-0000-0000-000000000001");
    private static readonly Guid EqPresse     = Guid.Parse("a0000002-0000-0000-0000-000000000001");
    private static readonly Guid EqCompressor = Guid.Parse("a0000003-0000-0000-0000-000000000001");
    private static readonly Guid EqConveyor   = Guid.Parse("a0000004-0000-0000-0000-000000000001");
    private static readonly Guid EqGenerator  = Guid.Parse("a0000005-0000-0000-0000-000000000001");
    private static readonly Guid EqForklift   = Guid.Parse("a0000006-0000-0000-0000-000000000001");
    private static readonly Guid EqHVAC       = Guid.Parse("a0000007-0000-0000-0000-000000000001");
    private static readonly Guid EqRobot      = Guid.Parse("a0000008-0000-0000-0000-000000000001");
    private static readonly Guid EqPacking    = Guid.Parse("a0000009-0000-0000-0000-000000000001");
    private static readonly Guid EqPump       = Guid.Parse("a0000010-0000-0000-0000-000000000001");
    private static readonly Guid EqCrane      = Guid.Parse("a0000012-0000-0000-0000-000000000001");

    public static async Task SeedAsync(PlanningDbContext db)
    {
        if (await db.MaintenanceSchedules.AnyAsync(s => s.TenantId == TenantId)) return;

        var now = DateTime.UtcNow;

        var schedules = new List<MaintenanceSchedule>
        {
            new() {
                Id = Guid.Parse("f0000001-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Maintenance préventive trimestrielle - CNC DMG Mori",
                Description = "Maintenance trimestrielle complète: étalonnage axes, graissage broche, vérification outils, nettoyage filtres refroidissement.",
                EquipmentId = EqCNC, EquipmentName = "CNC Machining Center DMG Mori",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Quarterly, RecurrenceInterval = 1,
                StartDate = new DateTime(2026, 1, 1),
                WorkOrderTitle = "Maintenance préventive trimestrielle - CNC DMG Mori",
                WorkOrderDescription = "Effectuer l'étalonnage des axes X/Y/Z, graisser la broche avec Klüber Isoflex NBU15, vérifier usure outils, nettoyer filtres refroidissement.",
                DefaultPriority = WorkOrderPriority.High, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 8,
                DefaultAssigneeName = "Sophie Laurent",
                IsActive = true,
                LastExecutedAt = now.AddDays(-46),
                NextExecutionAt = now.AddDays(44),
                ExecutionCount = 5,
                CreatedAt = now.AddDays(-400), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000002-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Maintenance 4000h - Compresseur Atlas Copco GA90",
                Description = "Maintenance aux 4000 heures: remplacement filtres air/huile/séparateur, vérification soupapes de sécurité, analyse huile.",
                EquipmentId = EqCompressor, EquipmentName = "Compresseur Industriel Atlas Copco",
                ScheduleType = ScheduleType.Hybrid, RecurrencePattern = RecurrencePattern.Monthly, RecurrenceInterval = 4,
                UsageTriggerHours = 4000,
                StartDate = new DateTime(2025, 9, 1),
                WorkOrderTitle = "Maintenance 4000h - Compresseur GA90",
                WorkOrderDescription = "Remplacer filtre air (réf. AC-GA90-AIRFILTER), filtre huile (AC-GA90-OILFILTER), séparateur huile/air. Vérifier soupapes de sécurité. Envoyer échantillon huile pour analyse.",
                DefaultPriority = WorkOrderPriority.Medium, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 12,
                DefaultAssigneeName = "Jean-Marc Dupont",
                IsActive = true,
                LastExecutedAt = now.AddDays(-10),
                NextExecutionAt = now.AddDays(110),
                ExecutionCount = 3,
                CreatedAt = now.AddDays(-350), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000003-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Inspection mensuelle - Presse Hydraulique 200T",
                Description = "Inspection mensuelle: vérification niveaux huile, pression circuit, état joints, test sécurités.",
                EquipmentId = EqPresse, EquipmentName = "Presse Hydraulique 200T",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Monthly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 6, 1),
                WorkOrderTitle = "Inspection mensuelle - Presse 200T",
                WorkOrderDescription = "Vérifier niveau huile hydraulique ISO VG 46, contrôler pression (objectif 200 bar), inspecter état joints visibles, tester arrêts d'urgence et barrières de sécurité.",
                DefaultPriority = WorkOrderPriority.Medium, DefaultType = WorkOrderType.Inspection,
                EstimatedHours = 2,
                DefaultAssigneeName = "Ahmed Benali",
                IsActive = true,
                LastExecutedAt = now.AddDays(-20),
                NextExecutionAt = now.AddDays(10),
                ExecutionCount = 9,
                CreatedAt = now.AddDays(-320), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000004-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Vidange trimestrielle - Chariot Élévateur Toyota 3T",
                Description = "Vidange huile moteur, remplacement filtres, graissage, vérification batterie de traction.",
                EquipmentId = EqForklift, EquipmentName = "Chariot Élévateur Toyota 3T",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Quarterly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 10, 1),
                WorkOrderTitle = "Vidange trimestrielle - Chariot Toyota",
                WorkOrderDescription = "Vidanger huile moteur 5W-30 (4.5L), remplacer filtre huile et filtre air, graisser les articulations châssis, contrôler charge batterie de traction 48V.",
                DefaultPriority = WorkOrderPriority.Medium, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 3,
                DefaultAssigneeName = "Ahmed Benali",
                IsActive = true,
                LastExecutedAt = now.AddDays(-31),
                NextExecutionAt = now.AddDays(60),
                ExecutionCount = 4,
                CreatedAt = now.AddDays(-300), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000005-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Inspection annuelle réglementaire - Pont Roulant 5T",
                Description = "Inspection réglementaire annuelle obligatoire DREET par organisme agréé (APAVE). Vérification structure, mécanismes, sécurités.",
                EquipmentId = EqCrane, EquipmentName = "Pont Roulant 5T",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Yearly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 10, 15),
                WorkOrderTitle = "Inspection annuelle DREET - Pont Roulant 5T",
                WorkOrderDescription = "Préparer carnet de levage. Accueillir inspecteur APAVE. Inspection structure, câbles, crochets, freins, limiteurs de charge et de course. Obtenir rapport et PVTM.",
                DefaultPriority = WorkOrderPriority.High, DefaultType = WorkOrderType.Inspection,
                EstimatedHours = 8,
                DefaultAssigneeName = "Inspecteur Externe APAVE",
                IsActive = true,
                LastExecutedAt = now.AddDays(-25),
                NextExecutionAt = now.AddDays(340),
                ExecutionCount = 1,
                CreatedAt = now.AddDays(-280), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000006-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Nettoyage filtre + contrôle fluide - Climatisation Daikin VRV",
                Description = "Nettoyage trimestriel filtres unités intérieures, contrôle charge frigorifique R32, vérification robinets, mesure températures.",
                EquipmentId = EqHVAC, EquipmentName = "Climatisation Industrielle Daikin",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Quarterly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 7, 1),
                WorkOrderTitle = "Maintenance préventive - Climatisation Daikin VRV",
                WorkOrderDescription = "Nettoyer filtres des 8 unités intérieures. Contrôler pression côté haute et basse pression. Mesurer températures soufflage/reprise. Vérifier état robinets et raccords.",
                DefaultPriority = WorkOrderPriority.Low, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 4,
                DefaultAssigneeName = "Sophie Laurent",
                IsActive = true,
                LastExecutedAt = now.AddDays(-60),
                NextExecutionAt = now.AddDays(30),
                ExecutionCount = 5,
                CreatedAt = now.AddDays(-260), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000007-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Maintenance préventive 6 mois - Robot KUKA KR16",
                Description = "Maintenance semestrielle robot soudeur: graissage axes, vérification câblage, test précision, mise à jour calibration TCP.",
                EquipmentId = EqRobot, EquipmentName = "Robot Soudeur KUKA KR16",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Monthly, RecurrenceInterval = 6,
                StartDate = new DateTime(2025, 7, 20),
                WorkOrderTitle = "Maintenance semestrielle - Robot KUKA KR16",
                WorkOrderDescription = "Graisser les 6 axes (quantités selon notice KUKA). Vérifier usure câblage et flexibles. Test de répétabilité TCP (objectif ±0.05mm). Mise à jour éventuelle firmware KRC4.",
                DefaultPriority = WorkOrderPriority.High, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 10,
                DefaultAssigneeName = "Technicien KUKA France",
                IsActive = true,
                LastExecutedAt = now.AddDays(-15),
                NextExecutionAt = now.AddDays(165),
                ExecutionCount = 3,
                CreatedAt = now.AddDays(-240), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000008-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Maintenance hebdomadaire - Machine d'emballage FS-1000",
                Description = "Inspection hebdomadaire et lubrification machine d'emballage automatique.",
                EquipmentId = EqPacking, EquipmentName = "Machine d'Emballage Automatique",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Weekly, RecurrenceInterval = 1,
                StartDate = new DateTime(2026, 1, 6),
                WorkOrderTitle = "Inspection hebdomadaire - Emballage FS-1000",
                WorkOrderDescription = "Lubrifier glissières et chaînes. Vérifier et régler températures de scellage (H: 160°C, V: 155°C). Nettoyer cellules photoélectriques. Contrôler tension film.",
                DefaultPriority = WorkOrderPriority.Low, DefaultType = WorkOrderType.Preventive,
                EstimatedHours = 1,
                IsActive = true,
                LastExecutedAt = now.AddDays(-7),
                NextExecutionAt = now.AddDays(0),
                ExecutionCount = 8,
                CreatedAt = now.AddDays(-200), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000009-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Maintenance mensuelle - Pompe Centrifuge Grundfos",
                Description = "Vérification mensuelle pompe centrifuge: vibrations, température paliers, étanchéité presse-étoupe, mesure débit.",
                EquipmentId = EqPump, EquipmentName = "Pompe Centrifuge Grundfos",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Monthly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 8, 22),
                WorkOrderTitle = "Contrôle mensuel - Pompe Grundfos NK100",
                WorkOrderDescription = "Mesurer vibrations (objectif <4.5 mm/s RMS). Contrôler température paliers (max 70°C). Inspecter étanchéité presse-étoupe. Mesurer pression refoulement et débit.",
                DefaultPriority = WorkOrderPriority.Medium, DefaultType = WorkOrderType.Inspection,
                EstimatedHours = 2,
                DefaultAssigneeName = "Jean-Marc Dupont",
                IsActive = true,
                LastExecutedAt = now.AddDays(-120),
                NextExecutionAt = now.AddDays(-30),
                ExecutionCount = 6,
                CreatedAt = now.AddDays(-180), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("f0000010-0000-0000-0000-000000000001"), TenantId = TenantId,
                Title = "Test mensuel charge - Groupe Électrogène Caterpillar",
                Description = "Test mensuel sous charge à 100% pendant 2h pour maintenir le groupe électrogène en bon état de fonctionnement.",
                EquipmentId = EqGenerator, EquipmentName = "Groupe Électrogène 150 kVA",
                ScheduleType = ScheduleType.TimeBased, RecurrencePattern = RecurrencePattern.Monthly, RecurrenceInterval = 1,
                StartDate = new DateTime(2025, 11, 5),
                WorkOrderTitle = "Test mensuel charge - Groupe Électrogène 150 kVA",
                WorkOrderDescription = "Test de charge 100% (150 kVA) pendant 2 heures. Vérifier paramètres: tension 400V ±2%, fréquence 50Hz ±0.5%, température moteur <95°C. Contrôler niveau carburant et huile après test.",
                DefaultPriority = WorkOrderPriority.High, DefaultType = WorkOrderType.Inspection,
                EstimatedHours = 3,
                IsActive = true,
                LastExecutedAt = now.AddDays(-90),
                NextExecutionAt = now.AddDays(30),
                ExecutionCount = 4,
                CreatedAt = now.AddDays(-160), CreatedBy = "admin@gmao.com"
            },
        };

        db.MaintenanceSchedules.AddRange(schedules);
        await db.SaveChangesAsync();
    }
}
