namespace hw_15.Classes;

internal class ComputerFacade
{
    private readonly Bios _bios;
    private readonly OperatingSystem _os;
    private readonly HardwareChecks _hardware;

    public ComputerFacade()
    {
        _bios = new Bios();
        _os = new OperatingSystem();
        _hardware = new HardwareChecks();
    }

    public void Start()
    {
        _bios.Execute();
        _hardware.CheckMemory();
        _hardware.CheckDrives();
        _os.Load();
    }
}
