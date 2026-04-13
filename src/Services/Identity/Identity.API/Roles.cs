namespace Identity.API;

public static class Roles
{
    public const string Admin      = "Admin";
    public const string Manager    = "Manager";
    public const string Technician = "Technician";

    public const string AdminOrManager            = "Admin,Manager";
    public const string AdminManagerOrTechnician  = "Admin,Manager,Technician";
}
