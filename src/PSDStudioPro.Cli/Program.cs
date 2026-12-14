using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Portable;
using PSDStudioPro.Core.Project;
using PSDStudioPro.Core.Themes;
using PSDStudioPro.Media;
using PSDStudioPro.Timeline;

var resolver = new PortablePathResolver(AppContext.BaseDirectory, args);
var themes = new ThemeRegistry();
Console.WriteLine($"PSD Studio Pro CLI v1.0.0 | OS: {Environment.OSVersion} | Portable: {resolver.IsPortable} | Built-in Themes: {themes.Themes.Count}");

if (args.Contains("--dcp-sample"))
{
    var (cpl, _, _) = DcpAuthoringService.GenerateDcpManifests("IMAX_CLI_Master", 2400, 24);
    Console.WriteLine(cpl);
}
else if (args.Contains("--srt-sample"))
{
    Console.WriteLine(SubtitleService.ExportSrt(new[] { new SubtitleCue(1, 0, 2.5, "PSD Studio Pro Cross-Platform") }));
}
else
{
    var (w, h) = PsdProjectDocument.ResolveDimensions(AspectRatioMode.Imax190, 3840);
    Console.WriteLine($"IMAX 1.90:1 Canvas: {w}x{h}");
}
