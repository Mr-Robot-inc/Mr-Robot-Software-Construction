using CargoHub.Api.Models;

namespace CargoHub.Api.Data;

public static class RoleSeeder
{
    public const string AdminRole = "admin";

    private static readonly Dictionary<char, string> Methods = new()
    {
        ['G'] = "GET",
        ['C'] = "POST",
        ['U'] = "PUT",
        ['D'] = "DELETE"
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Matrix = new()
    {
        ["analytics"] = new()
        {
            ["warehouses"] = "G", ["locations"] = "G", ["transfers"] = "G", ["transferitems"] = "G",
            ["items"] = "G", ["itemline"] = "G", ["itemgroup"] = "G", ["itemtype"] = "G",
            ["inventories"] = "G", ["suppliers"] = "G", ["orders"] = "G", ["clients"] = "G",
            ["shipments"] = "G", ["shipmentitem"] = "G"
        },
        ["smartglass"] = new()
        {
            ["warehouses"] = "G", ["locations"] = "G", ["transfers"] = "GU", ["transferitems"] = "GU",
            ["items"] = "G", ["itemline"] = "G", ["itemgroup"] = "G", ["itemtype"] = "G",
            ["inventories"] = "GU", ["suppliers"] = "G", ["orders"] = "G", ["clients"] = "G",
            ["shipments"] = "G", ["shipmentitem"] = "G"
        },
        ["order_picker"] = new()
        {
            ["warehouses"] = "G", ["locations"] = "G", ["transfers"] = "GU", ["transferitems"] = "GU",
            ["items"] = "G", ["itemline"] = "G", ["itemgroup"] = "G", ["itemtype"] = "G",
            ["inventories"] = "GU", ["suppliers"] = "G", ["orders"] = "GU", ["clients"] = "G",
            ["shipments"] = "G", ["shipmentitem"] = "G"
        },
        ["receiving"] = new()
        {
            ["warehouses"] = "G", ["locations"] = "G", ["transfers"] = "GCU", ["transferitems"] = "GCU",
            ["items"] = "GCU", ["itemline"] = "GCU", ["itemgroup"] = "GCU", ["itemtype"] = "GCU",
            ["inventories"] = "GCU", ["suppliers"] = "GCU", ["orders"] = "GCU", ["clients"] = "G",
            ["shipments"] = "GCU", ["shipmentitem"] = "GCU"
        },
        ["shipping"] = new()
        {
            ["warehouses"] = "G", ["locations"] = "G", ["transfers"] = "GCU", ["transferitems"] = "GCU",
            ["items"] = "G", ["itemline"] = "G", ["itemgroup"] = "G", ["itemtype"] = "G",
            ["inventories"] = "GU", ["suppliers"] = "G", ["orders"] = "GU", ["clients"] = "GCU",
            ["shipments"] = "GCU", ["shipmentitem"] = "GCU"
        },
        ["facility_management"] = new()
        {
            ["warehouses"] = "GCUD", ["locations"] = "GCUD", ["transfers"] = "G", ["transferitems"] = "G",
            ["items"] = "G", ["itemline"] = "GCUD", ["itemgroup"] = "GCUD", ["itemtype"] = "GCUD",
            ["inventories"] = "G", ["suppliers"] = "GCUD", ["orders"] = "G", ["clients"] = "GCUD",
            ["shipments"] = "G", ["shipmentitem"] = "G"
        }
    };

    public static void Seed(AppDbContext db)
    {
        if (db.Roles.Any())
            return;

        db.Roles.Add(new Role { Name = AdminRole });

        foreach (var (roleName, resources) in Matrix)
        {
            var role = new Role { Name = roleName };

            foreach (var (resource, letters) in resources)
            {
                foreach (var letter in letters)
                {
                    role.Permissions.Add(new Permission
                    {
                        Resource = resource,
                        Method = Methods[letter]
                    });
                }
            }

            db.Roles.Add(role);
        }

        db.SaveChanges();
    }
}
