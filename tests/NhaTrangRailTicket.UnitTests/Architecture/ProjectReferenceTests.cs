using System.Xml.Linq;

namespace NhaTrangRailTicket.UnitTests.Architecture;

public class ProjectReferenceTests
{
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

    [Fact]
    public void Domain_has_no_package_or_framework_references()
    {
        var project = LoadProject("Domain");

        Assert.Empty(project.Descendants("PackageReference"));
        Assert.Empty(project.Descendants("FrameworkReference"));
    }

    private static string[] ReadProjectReferences(string layer) =>
        LoadProject(layer)
            .Descendants("ProjectReference")
            .Select(reference => reference.Attribute("Include")!.Value.Replace('\\', '/'))
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .ToArray();

    private static XDocument LoadProject(string layer)
    {
        var projectName = ToProjectName(layer);

        return XDocument.Load(Path.Combine(SolutionFiles.Root, "src", projectName, $"{projectName}.csproj"));
    }

    private static string ToProjectName(string layer) => $"{SolutionFiles.SolutionName}.{layer}";
}
