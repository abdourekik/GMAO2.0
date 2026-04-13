using Integration.Domain.Entities;
using Integration.Domain.Enums;
using Integration.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Integration.API;

public static class DataSeeder
{
    private static readonly Guid TenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public static async Task SeedAsync(IntegrationDbContext db)
    {
        if (await db.Webhooks.AnyAsync(w => w.TenantId == TenantId)) return;

        var now = DateTime.UtcNow;

        var webhooks = new List<Webhook>
        {
            new() {
                Id = Guid.Parse("c0000001-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "ERP SAP - Synchronisation équipements",
                Description = "Synchronise les créations et modifications d'équipements vers le système SAP PM (Plant Maintenance).",
                Url = "https://sap-erp.example.com/api/gmao/equipment-sync",
                Secret = "sap-webhook-secret-key-2026",
                Events = "equipment.created,equipment.updated,equipment.deleted",
                IsActive = true, Status = WebhookStatus.Active,
                MaxRetries = 5, RetryDelaySeconds = 120,
                TotalDeliveries = 234, SuccessfulDeliveries = 228, FailedDeliveries = 6,
                LastDeliveryAt = now.AddHours(-2), LastSuccessAt = now.AddHours(-2), LastFailureAt = now.AddDays(-3),
                CustomHeaders = "{\"X-System\": \"SAP-PM\", \"X-Version\": \"2.0\"}",
                CreatedAt = now.AddDays(-300), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("c0000002-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Slack - Alertes maintenance critique",
                Description = "Envoie les alertes critiques (pannes, ordres de travail urgents) dans le canal Slack #maintenance-alertes.",
                Url = "https://hooks.slack.com/services/T00000000/B00000000/gmao-webhook-token",
                Secret = "slack-signing-secret-gmao",
                Events = "workorder.created,workorder.assigned,equipment.alert,inventory.low_stock",
                IsActive = true, Status = WebhookStatus.Active,
                MaxRetries = 3, RetryDelaySeconds = 30,
                TotalDeliveries = 89, SuccessfulDeliveries = 89, FailedDeliveries = 0,
                LastDeliveryAt = now.AddMinutes(-45), LastSuccessAt = now.AddMinutes(-45),
                CreatedAt = now.AddDays(-200), CreatedBy = "manager@gmao.com"
            },
            new() {
                Id = Guid.Parse("c0000003-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Portail fournisseur - Commandes automatiques",
                Description = "Déclenche automatiquement des commandes de réapprovisionnement sur le portail fournisseur en cas de stock bas.",
                Url = "https://supplier-portal.example.com/api/auto-order",
                Secret = "supplier-portal-hmac-key-xyz",
                Events = "inventory.low_stock,inventory.stock_out",
                IsActive = false, Status = WebhookStatus.Inactive,
                MaxRetries = 3, RetryDelaySeconds = 300,
                TotalDeliveries = 12, SuccessfulDeliveries = 11, FailedDeliveries = 1,
                LastDeliveryAt = now.AddDays(-10), LastSuccessAt = now.AddDays(-10), LastFailureAt = now.AddDays(-25),
                CreatedAt = now.AddDays(-150), CreatedBy = "admin@gmao.com"
            },
        };

        var emailTemplates = new List<EmailTemplate>
        {
            new() {
                Id = Guid.Parse("d0000001-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Nouvel ordre de travail",
                Subject = "GMAO - Nouvel ordre de travail assigné: {{workOrderTitle}}",
                Body = """
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                      <div style="background: #1e40af; color: white; padding: 20px; border-radius: 8px 8px 0 0;">
                        <h1 style="margin: 0; font-size: 20px;">Nouvel Ordre de Travail</h1>
                        <p style="margin: 5px 0 0; opacity: 0.8;">GMAO 2.0 - Gestion de Maintenance</p>
                      </div>
                      <div style="background: #f8fafc; padding: 24px; border: 1px solid #e2e8f0; border-radius: 0 0 8px 8px;">
                        <p>Bonjour <strong>{{assigneeName}}</strong>,</p>
                        <p>Un nouvel ordre de travail vous a été assigné :</p>
                        <table style="width: 100%; border-collapse: collapse; margin: 16px 0;">
                          <tr><td style="padding: 8px; font-weight: bold; color: #475569;">Titre :</td><td style="padding: 8px;">{{workOrderTitle}}</td></tr>
                          <tr style="background:#f1f5f9"><td style="padding: 8px; font-weight: bold; color: #475569;">Équipement :</td><td style="padding: 8px;">{{equipmentName}}</td></tr>
                          <tr><td style="padding: 8px; font-weight: bold; color: #475569;">Priorité :</td><td style="padding: 8px;">{{priority}}</td></tr>
                          <tr style="background:#f1f5f9"><td style="padding: 8px; font-weight: bold; color: #475569;">Échéance :</td><td style="padding: 8px;">{{dueDate}}</td></tr>
                        </table>
                        <a href="{{workOrderUrl}}" style="background: #1e40af; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; display: inline-block; margin-top: 8px;">Voir l'ordre de travail</a>
                      </div>
                    </body>
                    </html>
                    """,
                PlainTextBody = "Bonjour {{assigneeName}},\n\nNouvel ordre de travail assigné:\n- Titre: {{workOrderTitle}}\n- Équipement: {{equipmentName}}\n- Priorité: {{priority}}\n- Échéance: {{dueDate}}\n\nConsultez GMAO pour plus de détails.",
                Variables = "[\"assigneeName\",\"workOrderTitle\",\"equipmentName\",\"priority\",\"dueDate\",\"workOrderUrl\"]",
                IsHtml = true, IsActive = true, Category = "WorkOrder",
                CreatedAt = now.AddDays(-200), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("d0000002-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Alerte stock bas",
                Subject = "GMAO - ALERTE STOCK: {{partName}} sous le seuil minimum",
                Body = """
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                      <div style="background: #d97706; color: white; padding: 20px; border-radius: 8px 8px 0 0;">
                        <h1 style="margin: 0; font-size: 20px;">⚠️ Alerte Stock Bas</h1>
                      </div>
                      <div style="background: #fffbeb; padding: 24px; border: 1px solid #fde68a; border-radius: 0 0 8px 8px;">
                        <p>Le stock de la pièce suivante est sous le seuil minimum :</p>
                        <table style="width: 100%; border-collapse: collapse; margin: 16px 0;">
                          <tr><td style="padding: 8px; font-weight: bold;">Pièce :</td><td style="padding: 8px;">{{partName}} ({{partNumber}})</td></tr>
                          <tr style="background:#fef3c7"><td style="padding: 8px; font-weight: bold;">Stock actuel :</td><td style="padding: 8px; color: #dc2626; font-weight: bold;">{{currentStock}}</td></tr>
                          <tr><td style="padding: 8px; font-weight: bold;">Seuil minimum :</td><td style="padding: 8px;">{{minimumStock}}</td></tr>
                          <tr style="background:#fef3c7"><td style="padding: 8px; font-weight: bold;">Fournisseur :</td><td style="padding: 8px;">{{supplierName}}</td></tr>
                        </table>
                        <p style="color: #92400e;">Action requise: Commander immédiatement pour éviter une rupture de stock.</p>
                      </div>
                    </body>
                    </html>
                    """,
                PlainTextBody = "ALERTE STOCK BAS\n\nPièce: {{partName}} ({{partNumber}})\nStock actuel: {{currentStock}}\nSeuil minimum: {{minimumStock}}\nFournisseur: {{supplierName}}\n\nCommanderimmédiatement.",
                Variables = "[\"partName\",\"partNumber\",\"currentStock\",\"minimumStock\",\"supplierName\"]",
                IsHtml = true, IsActive = true, Category = "Inventory",
                CreatedAt = now.AddDays(-190), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("d0000003-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Maintenance préventive due",
                Subject = "GMAO - Rappel maintenance préventive: {{equipmentName}}",
                Body = """
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                      <div style="background: #7c3aed; color: white; padding: 20px; border-radius: 8px 8px 0 0;">
                        <h1 style="margin: 0; font-size: 20px;">Rappel Maintenance Préventive</h1>
                      </div>
                      <div style="background: #faf5ff; padding: 24px; border: 1px solid #e9d5ff; border-radius: 0 0 8px 8px;">
                        <p>La maintenance préventive suivante est due :</p>
                        <table style="width: 100%; border-collapse: collapse; margin: 16px 0;">
                          <tr><td style="padding: 8px; font-weight: bold;">Équipement :</td><td style="padding: 8px;">{{equipmentName}}</td></tr>
                          <tr style="background:#f3e8ff"><td style="padding: 8px; font-weight: bold;">Type :</td><td style="padding: 8px;">{{maintenanceType}}</td></tr>
                          <tr><td style="padding: 8px; font-weight: bold;">Date due :</td><td style="padding: 8px; color: {{dueDateColor}}; font-weight: bold;">{{dueDate}}</td></tr>
                          <tr style="background:#f3e8ff"><td style="padding: 8px; font-weight: bold;">Durée estimée :</td><td style="padding: 8px;">{{estimatedHours}}h</td></tr>
                        </table>
                        <a href="{{planningUrl}}" style="background: #7c3aed; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; display: inline-block;">Planifier maintenant</a>
                      </div>
                    </body>
                    </html>
                    """,
                PlainTextBody = "RAPPEL MAINTENANCE PRÉVENTIVE\n\nÉquipement: {{equipmentName}}\nType: {{maintenanceType}}\nDate due: {{dueDate}}\nDurée estimée: {{estimatedHours}}h\n\nPlanifier via GMAO.",
                Variables = "[\"equipmentName\",\"maintenanceType\",\"dueDate\",\"dueDateColor\",\"estimatedHours\",\"planningUrl\"]",
                IsHtml = true, IsActive = true, Category = "Planning",
                CreatedAt = now.AddDays(-180), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("d0000004-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Rapport hebdomadaire maintenance",
                Subject = "GMAO - Rapport hebdomadaire du {{weekStart}} au {{weekEnd}}",
                Body = """
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family: Arial, sans-serif; max-width: 700px; margin: 0 auto;">
                      <div style="background: #0f172a; color: white; padding: 24px; border-radius: 8px 8px 0 0;">
                        <h1 style="margin: 0; font-size: 22px;">Rapport Hebdomadaire GMAO</h1>
                        <p style="margin: 5px 0 0; opacity: 0.7;">{{weekStart}} - {{weekEnd}}</p>
                      </div>
                      <div style="background: #f8fafc; padding: 24px; border: 1px solid #e2e8f0; border-radius: 0 0 8px 8px;">
                        <h2 style="color: #1e293b; font-size: 16px;">Résumé de la semaine</h2>
                        <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 16px; margin: 16px 0;">
                          <div style="background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; text-align: center;">
                            <div style="font-size: 32px; font-weight: bold; color: #2563eb;">{{openWorkOrders}}</div>
                            <div style="color: #64748b; font-size: 14px;">OT Ouverts</div>
                          </div>
                          <div style="background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; text-align: center;">
                            <div style="font-size: 32px; font-weight: bold; color: #16a34a;">{{completedWorkOrders}}</div>
                            <div style="color: #64748b; font-size: 14px;">OT Complétés</div>
                          </div>
                          <div style="background: white; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; text-align: center;">
                            <div style="font-size: 32px; font-weight: bold; color: #dc2626;">{{overdueWorkOrders}}</div>
                            <div style="color: #64748b; font-size: 14px;">En retard</div>
                          </div>
                        </div>
                        <p style="color: #64748b; font-size: 13px;">Ce rapport est généré automatiquement par GMAO 2.0</p>
                      </div>
                    </body>
                    </html>
                    """,
                PlainTextBody = "RAPPORT HEBDOMADAIRE GMAO\n{{weekStart}} - {{weekEnd}}\n\nOT Ouverts: {{openWorkOrders}}\nOT Complétés: {{completedWorkOrders}}\nEn retard: {{overdueWorkOrders}}",
                Variables = "[\"weekStart\",\"weekEnd\",\"openWorkOrders\",\"completedWorkOrders\",\"overdueWorkOrders\"]",
                IsHtml = true, IsActive = true, Category = "Report",
                CreatedAt = now.AddDays(-160), CreatedBy = "admin@gmao.com"
            },
            new() {
                Id = Guid.Parse("d0000005-0000-0000-0000-000000000001"), TenantId = TenantId,
                Name = "Bienvenue nouvel utilisateur",
                Subject = "Bienvenue sur GMAO 2.0 - Vos identifiants de connexion",
                Body = """
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                      <div style="background: #0f172a; color: white; padding: 32px; border-radius: 8px 8px 0 0; text-align: center;">
                        <h1 style="margin: 0; font-size: 28px;">GMAO 2.0</h1>
                        <p style="margin: 8px 0 0; opacity: 0.7;">Gestion de Maintenance Assistée par Ordinateur</p>
                      </div>
                      <div style="background: white; padding: 32px; border: 1px solid #e2e8f0; border-radius: 0 0 8px 8px;">
                        <h2 style="color: #1e293b;">Bienvenue, {{fullName}} !</h2>
                        <p>Votre compte GMAO 2.0 a été créé. Voici vos informations de connexion :</p>
                        <div style="background: #f1f5f9; border-radius: 8px; padding: 20px; margin: 16px 0; border-left: 4px solid #2563eb;">
                          <p style="margin: 4px 0;"><strong>Email :</strong> {{email}}</p>
                          <p style="margin: 4px 0;"><strong>Mot de passe temporaire :</strong> {{temporaryPassword}}</p>
                          <p style="margin: 4px 0;"><strong>Rôle :</strong> {{role}}</p>
                        </div>
                        <p style="color: #dc2626; font-size: 14px;">Changez votre mot de passe dès votre première connexion.</p>
                        <a href="{{loginUrl}}" style="background: #2563eb; color: white; padding: 14px 28px; text-decoration: none; border-radius: 6px; display: inline-block; margin-top: 8px;">Se connecter</a>
                      </div>
                    </body>
                    </html>
                    """,
                PlainTextBody = "Bienvenue {{fullName}} sur GMAO 2.0!\n\nEmail: {{email}}\nMot de passe temporaire: {{temporaryPassword}}\nRôle: {{role}}\n\nConnectez-vous sur: {{loginUrl}}\n\nChangez votre mot de passe dès votre première connexion.",
                Variables = "[\"fullName\",\"email\",\"temporaryPassword\",\"role\",\"loginUrl\"]",
                IsHtml = true, IsActive = true, Category = "User",
                CreatedAt = now.AddDays(-140), CreatedBy = "admin@gmao.com"
            },
        };

        db.Webhooks.AddRange(webhooks);
        db.EmailTemplates.AddRange(emailTemplates);
        await db.SaveChangesAsync();
    }
}
