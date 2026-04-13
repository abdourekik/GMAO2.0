namespace WorkOrder.Domain.Enums;

public enum WorkOrderType
{
    Corrective = 1,      // Fix broken equipment
    Preventive = 2,      // Scheduled maintenance
    Inspection = 3,      // Routine inspection
    Emergency = 4        // Urgent repair
}