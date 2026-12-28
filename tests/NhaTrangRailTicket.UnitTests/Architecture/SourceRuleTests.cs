using System.Text.RegularExpressions;

namespace NhaTrangRailTicket.UnitTests.Architecture;

public partial class SourceRuleTests
{
    private static readonly string[] PagesOpenToEveryone = ["Error.razor", "Home.razor", "Login.razor", "StatusPage.razor"];

    [Theory]
    [InlineData("var total = 1; // tong tien", true)]
    [InlineData("/* tong tien */", true)]
    [InlineData("<!-- tong tien -->", true)]
    [InlineData("@* tong tien *@", true)]
    [InlineData("var address = \"http://127.0.0.1:0\";", false)]
    public void Comment_detector_ignores_addresses_in_strings(string line, bool isComment) =>
        Assert.Equal(isComment, HasComment(line));

    [Theory]
    [InlineData("src")]
    [InlineData("tests")]
    public void Source_files_have_no_comments(string folder)
    {
        var sources = SolutionFiles.FindSources(folder, ".cs", ".razor", ".css", ".js", ".sql").ToList();

        Assert.NotEmpty(sources);
        Assert.Empty(FindLines(sources.Where(path => Path.GetFileName(path) != "SourceRuleTests.cs"), HasComment));
    }

    [Fact]
    public void Application_never_builds_sql_from_text() =>
        Assert.Empty(FindLines(SolutionFiles.FindSources("src", ".cs", ".razor"), line => UnsafeSql().IsMatch(line)));

    [Fact]
    public void Every_business_page_requires_a_role()
    {
        var openPages = SolutionFiles.FindSources("src", ".razor")
            .Where(path => File.ReadAllText(path) is var content
                && content.Contains("@page ")
                && !content.Contains("[Authorize(Policy = AuthorizationPolicies.Require"))
            .Select(path => Path.GetFileName(path));

        Assert.Equal(PagesOpenToEveryone, openPages.Order());
    }

    private static List<string> FindLines(IEnumerable<string> paths, Func<string, bool> isViolation) =>
        [.. paths.SelectMany(path => File.ReadLines(path)
            .Select((line, index) => (Text: line, Number: index + 1))
            .Where(line => isViolation(line.Text))
            .Select(line => $"{Path.GetRelativePath(SolutionFiles.Root, path)}:{line.Number}"))];

    private static bool HasComment(string line) => CommentMarker().IsMatch(StringLiteral().Replace(line, string.Empty));

    [GeneratedRegex("""//|/\*|<!--|@\*""")]
    private static partial Regex CommentMarker();

    [GeneratedRegex("""
        "(\\.|[^"\\])*"
        """)]
    private static partial Regex StringLiteral();

    [GeneratedRegex("""FromSqlRaw|ExecuteSqlRaw|SqlQueryRaw|SqlCommand|CommandText""")]
    private static partial Regex UnsafeSql();
}
