using PortafolioWeb.Models;

namespace PortafolioWeb.Services;

public class ProjectService
{
    public List<Project> GetProjects()
    {
        return new()
        {
            new Project
            {
                Id = 1,
                Title = "Sistema de Inventarios",
                Description = "Aplicación ASP.NET Core para gestión de inventarios.",
                Technologies = ".NET 9, SQL Server, Bootstrap",
                GitHubUrl = "https://github.com/usuario/inventario"
            },
            new Project
            {
                Id = 2,
                Title = "Portal de Clientes",
                Description = "Portal web desarrollado con Blazor.",
                Technologies = ".NET 9, Blazor, Azure",
                GitHubUrl = "https://github.com/usuario/portal"
            }
        };
    }
}