using NAudio.CoreAudioApi;

namespace EchoMod.Core.Audio;

public static class AudioDeviceManager
{
    public const string CableInputName = "CABLE Input";
    public const string CableOutputName = "CABLE Output";

    public static List<AudioDeviceInfo> GetMicrophones()
    {
        var list = new List<AudioDeviceInfo>();
        using var enumerator = new MMDeviceEnumerator();
        MMDevice? defaultMic = null;
        try { defaultMic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console); } catch { }

        foreach (var dev in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
        {
            try
            {
                bool isDef = defaultMic != null && dev.Id == defaultMic.Id;
                bool isCable = dev.FriendlyName.Contains("CABLE", StringComparison.OrdinalIgnoreCase) ||
                               dev.FriendlyName.Contains("VB-Audio", StringComparison.OrdinalIgnoreCase);

                list.Add(new AudioDeviceInfo
                {
                    Id = dev.Id,
                    Name = dev.FriendlyName,
                    IsDefault = isDef,
                    IsVbCable = isCable
                });
            }
            finally
            {
                dev.Dispose();
            }
        }
        defaultMic?.Dispose();
        return list;
    }

    public static List<AudioDeviceInfo> GetHeadphones()
    {
        var list = new List<AudioDeviceInfo>();
        using var enumerator = new MMDeviceEnumerator();
        MMDevice? defaultRender = null;
        try { defaultRender = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console); } catch { }

        foreach (var dev in enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
        {
            try
            {
                bool isDef = defaultRender != null && dev.Id == defaultRender.Id;
                bool isCable = dev.FriendlyName.Contains("CABLE", StringComparison.OrdinalIgnoreCase) ||
                               dev.FriendlyName.Contains("VB-Audio", StringComparison.OrdinalIgnoreCase);

                list.Add(new AudioDeviceInfo
                {
                    Id = dev.Id,
                    Name = dev.FriendlyName,
                    IsDefault = isDef,
                    IsVbCable = isCable
                });
            }
            finally
            {
                dev.Dispose();
            }
        }
        defaultRender?.Dispose();
        return list;
    }

    public static MMDevice? GetDeviceById(string id, DataFlow flow)
    {
        using var enumerator = new MMDeviceEnumerator();
        foreach (var dev in enumerator.EnumerateAudioEndPoints(flow, DeviceState.Active))
        {
            if (dev.Id == id) return dev;
            dev.Dispose();
        }
        return null;
    }

    public static MMDevice? GetCableInput()
    {
        using var enumerator = new MMDeviceEnumerator();
        foreach (var dev in enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
        {
            if (dev.FriendlyName.Contains(CableInputName, StringComparison.OrdinalIgnoreCase))
                return dev;
            dev.Dispose();
        }
        return null;
    }

    public static bool IsVbCableInstalled()
    {
        using var dev = GetCableInput();
        return dev != null;
    }
}
