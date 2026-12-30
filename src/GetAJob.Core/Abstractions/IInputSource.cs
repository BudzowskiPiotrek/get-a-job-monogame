namespace GetAJob.Core.Abstractions;

public interface IInputSource
{
    InputSnapshot Read();
}
