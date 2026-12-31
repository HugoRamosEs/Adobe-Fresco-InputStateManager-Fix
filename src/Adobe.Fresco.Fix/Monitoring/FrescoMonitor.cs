using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Monitoring;

/// <summary>
/// Waits for Fresco to start and reports each instance once.
/// </summary>
/// <param name="onStarted">Receives the process identifier of each new instance.</param>
internal sealed class FrescoMonitor(Action<int> onStarted)
{
    /// <summary>
    /// File name of the Adobe Fresco executable.
    /// </summary>
    internal const string ExecutableName = "Fresco.exe";

    private readonly List<RunningProcess> _instances = [];

    /// <summary>
    /// Reports running instances, then waits for new ones. It uses no processor time while waiting.
    /// </summary>
    internal void Run()
    {
        using ForegroundWatcher watcher = new(OnForegroundChanged);
        foreach (RunningProcess instance in RunningProcess.FindAll(ExecutableName))
        {
            Add(instance);
        }

        WorkingSet.Trim();
        MessageLoop.Run();
    }

    private void OnForegroundChanged(int processId)
    {
        ForgetClosedInstances();
        if (!IsKnown(processId) && RunningProcess.TryOpen(processId, ExecutableName) is { } instance)
        {
            Add(instance);
            WorkingSet.Trim();
        }
    }

    private void Add(RunningProcess instance)
    {
        _instances.Add(instance);
        onStarted(instance.Id);
    }

    private bool IsKnown(int processId)
    {
        foreach (RunningProcess instance in _instances)
        {
            if (instance.Id == processId)
            {
                return true;
            }
        }

        return false;
    }

    private void ForgetClosedInstances()
    {
        for (int index = _instances.Count - 1; index >= 0; index--)
        {
            if (_instances[index].HasExited)
            {
                _instances[index].Dispose();
                _instances.RemoveAt(index);
            }
        }
    }
}
