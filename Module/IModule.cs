namespace ModuleName.Module;

internal interface IModule
{
    void Load();

    void PostLoad()
    {
    }

    void Unload()
    {
    }
}
