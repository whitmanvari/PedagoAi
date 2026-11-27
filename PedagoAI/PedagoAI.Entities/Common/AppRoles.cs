namespace PedagoAI.Entities.Common;

public static class AppRoles
{
    public const string Teacher = "Teacher";
    public const string Student = "Student";
    public const string Admin = "Admin";

    public static readonly string[] All = [Teacher, Student, Admin];
    public static readonly string[] SelfRegistrable = [Teacher, Student];
}
