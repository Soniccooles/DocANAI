namespace DocANAI.Persistence.Entities.Formats;

[Flags]
public enum FileRoles
{
    None = 0,
    Input = 1,
    Output = 2,
    InputOutput = Input | Output,
}