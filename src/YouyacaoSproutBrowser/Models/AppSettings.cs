namespace YouyacaoSproutBrowser.Models;

public sealed class AppSettings
{
    public int Schema { get; set; }
    public TabDock TabDock { get; set; } = TabDock.Left;
    public double RailSize { get; set; } = 292;
    public double WindowWidth { get; set; } = 1280;
    public double WindowHeight { get; set; } = 800;
    public double WindowLeft { get; set; } = double.NaN;
    public double WindowTop { get; set; } = double.NaN;
    public bool WindowMaximized { get; set; } = true;
}
