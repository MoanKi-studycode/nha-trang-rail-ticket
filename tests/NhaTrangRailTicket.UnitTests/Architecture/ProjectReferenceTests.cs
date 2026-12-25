using System.Xml.Linq;

namespace NhaTrangRailTicket.UnitTests.Architecture;

public class ProjectReferenceTests
{
    private const string SolutionName = "NhaTrangRailTicket";

    [Theory]
    [InlineData("Domain")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application", "Domain")]
    [InlineData("Web", "Application", "Infrastructure")]
    public void Layer_references_only_allowed_projects(string layer, params string[] allowedLayers)
    {
        var referencedProjects = ReadProjectReferences(layer);

        Assert.Equal(allowedLayers.Select(ToProjectName).Order(), referencedProjects.Order());
    }

    private static string[] ReadProjectReferences(string layer)
    {
        var projectName = ToProjectName(layer);
        var projectFile = Path.Combine(FindSolutionDirectory(), "src", projectName, $"{projectName}.csproj");

        return XDocument.Load(projectFile)
            .Descendants("ProjectReference")
            .Select(reference => reference.Attribute("Include")!.Value.Replace('\\', '/'))
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .ToArray();
    }

    private static string ToProjectName(string layer) => $"{SolutionName}.{layer}";

    private static string FindSolutionDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, $"{SolutionName}.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new DirectoryNotFoundException($"{SolutionName}.sln");
    }
}
