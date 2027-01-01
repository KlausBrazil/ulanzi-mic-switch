using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

enum EDataFlow { eRender = 0, eCapture = 1, eAll = 2 }
enum ERole { eConsole = 0, eMultimedia = 1, eCommunications = 2 }

[StructLayout(LayoutKind.Sequential)]
struct PROPERTYKEY { public Guid fmtid; public int pid; }

[StructLayout(LayoutKind.Explicit, Size = 24)]
struct PROPVARIANT { [FieldOffset(0)] public short vt; [FieldOffset(8)] public IntPtr p; }

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
class MMDeviceEnumerator { }

[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator {
  [PreserveSig] int EnumAudioEndpoints(EDataFlow dataFlow, int stateMask, out IMMDeviceCollection devices);
  [PreserveSig] int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice endpoint);
  [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);
}

[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceCollection {
  [PreserveSig] int GetCount(out int count);
  [PreserveSig] int Item(int index, out IMMDevice device);
}

[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice {
  [PreserveSig] int Activate(ref Guid iid, int clsCtx, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object iface);
  [PreserveSig] int OpenPropertyStore(int stgmAccess, out IPropertyStore properties);
  [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
  [PreserveSig] int GetState(out int state);
}

[ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPropertyStore {
  [PreserveSig] int GetCount(out int count);
  [PreserveSig] int GetAt(int index, out PROPERTYKEY key);
  [PreserveSig] int GetValue(ref PROPERTYKEY key, out PROPVARIANT value);
}

[ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioEndpointVolume {
  [PreserveSig] int RegisterControlChangeNotify(IntPtr notify);
  [PreserveSig] int UnregisterControlChangeNotify(IntPtr notify);
  [PreserveSig] int GetChannelCount(out int count);
  [PreserveSig] int SetMasterVolumeLevel(float levelDb, ref Guid eventContext);
  [PreserveSig] int SetMasterVolumeLevelScalar(float level, ref Guid eventContext);
  [PreserveSig] int GetMasterVolumeLevel(out float levelDb);
  [PreserveSig] int GetMasterVolumeLevelScalar(out float level);
  [PreserveSig] int SetChannelVolumeLevel(int channel, float levelDb, ref Guid eventContext);
  [PreserveSig] int SetChannelVolumeLevelScalar(int channel, float level, ref Guid eventContext);
  [PreserveSig] int GetChannelVolumeLevel(int channel, out float levelDb);
  [PreserveSig] int GetChannelVolumeLevelScalar(int channel, out float level);
  [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, ref Guid eventContext);
  [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
}
[ComImport, Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")]
class PolicyConfigClient { }

[ComImport, Guid("F8679F50-850A-41CF-9C72-430F290290C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPolicyConfig {
  [PreserveSig] int GetMixFormat(string id, IntPtr format);
  [PreserveSig] int GetDeviceFormat(string id, int defaultFormat, IntPtr format);
  [PreserveSig] int ResetDeviceFormat(string id);
  [PreserveSig] int SetDeviceFormat(string id, IntPtr endpointFormat, IntPtr mixFormat);
  [PreserveSig] int GetProcessingPeriod(string id, int defaultPeriod, IntPtr defaultPeriodOut, IntPtr minPeriod);
  [PreserveSig] int SetProcessingPeriod(string id, IntPtr period);
  [PreserveSig] int GetShareMode(string id, IntPtr mode);
  [PreserveSig] int SetShareMode(string id, IntPtr mode);
  [PreserveSig] int GetPropertyValue(string id, ref PROPERTYKEY key, IntPtr value);
  [PreserveSig] int SetPropertyValue(string id, ref PROPERTYKEY key, IntPtr value);
  [PreserveSig] int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id, ERole role);
  [PreserveSig] int SetEndpointVisibility(string id, int visible);
}

static class MicHelper {
  const int DEVICE_STATE_ACTIVE = 1;
  const int CLSCTX_ALL = 23;
  const short VT_LPWSTR = 31;
  static readonly object Lock = new object();
  static string lastJson = "";

  [DllImport("ole32.dll")]
  static extern int PropVariantClear(ref PROPVARIANT value);

  static string GetString(IMMDevice device, Guid fmtid, int pid) {
    IPropertyStore store;
    if (device.OpenPropertyStore(0, out store) != 0 || store == null) return "";
    PROPERTYKEY key = new PROPERTYKEY { fmtid = fmtid, pid = pid };
    PROPVARIANT value;
    if (store.GetValue(ref key, out value) != 0) return "";
    try {
      return value.vt == VT_LPWSTR && value.p != IntPtr.Zero ? Marshal.PtrToStringUni(value.p) : "";
    } finally {
      PropVariantClear(ref value);
    }
  }

  static string FriendlyName(IMMDevice d) { return GetString(d, new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 14); }
  static string AdapterName(IMMDevice d) { return GetString(d, new Guid("b3f8fa53-0004-438e-9003-51a46e139bfc"), 6); }

  static IAudioEndpointVolume Volume(IMMDevice device) {
    Guid iid = typeof(IAudioEndpointVolume).GUID;
    object o;
    if (device.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out o) != 0) return null;
    return (IAudioEndpointVolume)o;
  }

  static IMMDevice DefaultCapture(IMMDeviceEnumerator en) {
    IMMDevice d;
    return en.GetDefaultAudioEndpoint(EDataFlow.eCapture, ERole.eConsole, out d) == 0 ? d : null;
  }

  static string Esc(string s) {
    StringBuilder sb = new StringBuilder();
    foreach (char c in s ?? "") {
      if (c == '"' || c == '\\') sb.Append('\\').Append(c);
      else if (c < 32) sb.AppendFormat("\\u{0:x4}", (int)c);
      else sb.Append(c);
    }
    return sb.ToString();
  }

  static string BuildState() {
    IMMDeviceEnumerator en = (IMMDeviceEnumerator)new MMDeviceEnumerator();
    StringBuilder sb = new StringBuilder("{\"type\":\"state\",\"devices\":[");

    IMMDeviceCollection list;
    if (en.EnumAudioEndpoints(EDataFlow.eCapture, DEVICE_STATE_ACTIVE, out list) == 0) {
      int count; list.GetCount(out count);
      for (int i = 0; i < count; i++) {
        IMMDevice d; list.Item(i, out d);
        string id; d.GetId(out id);
        if (i > 0) sb.Append(',');
        sb.Append("{\"id\":\"").Append(Esc(id)).Append("\",\"name\":\"").Append(Esc(FriendlyName(d)))
          .Append("\",\"adapter\":\"").Append(Esc(AdapterName(d))).Append("\"}");
      }
    }
    sb.Append(']');

    IMMDevice def = DefaultCapture(en);
    if (def != null) {
      string id; def.GetId(out id);
      bool muted = false;
      IAudioEndpointVolume vol = Volume(def);
      if (vol != null) vol.GetMute(out muted);
      sb.Append(",\"default\":\"").Append(Esc(id)).Append("\",\"muted\":").Append(muted ? "true" : "false");
    } else {
      sb.Append(",\"default\":null,\"muted\":false");
    }
    return sb.Append('}').ToString();
  }

  static void Emit(bool force) {
    lock (Lock) {
      string json;
      try { json = BuildState(); }
      catch (Exception e) { json = "{\"type\":\"error\",\"message\":\"" + Esc(e.Message) + "\"}"; }
      if (!force && json == lastJson) return;
      lastJson = json;
      Console.WriteLine(json);
      Console.Out.Flush();
    }
  }

  static void Run(string line) {
    string[] parts = line.Trim().Split(new[] { ' ' }, 2);
    string cmd = parts[0].ToLowerInvariant();
    string arg = parts.Length > 1 ? parts[1].Trim() : "";
    lock (Lock) {
      try {
        if (cmd == "setdefault" && arg.Length > 0) {
          IPolicyConfig policy = (IPolicyConfig)new PolicyConfigClient();
          policy.SetDefaultEndpoint(arg, ERole.eConsole);
          policy.SetDefaultEndpoint(arg, ERole.eMultimedia);
          policy.SetDefaultEndpoint(arg, ERole.eCommunications);
        } else if (cmd == "mute") {
          IMMDevice def = DefaultCapture((IMMDeviceEnumerator)new MMDeviceEnumerator());
          IAudioEndpointVolume vol = def != null ? Volume(def) : null;
          if (vol != null) {
            bool muted; vol.GetMute(out muted);
            bool target = arg == "on" ? true : arg == "off" ? false : !muted;
            Guid ctx = Guid.Empty;
            vol.SetMute(target, ref ctx);
          }
        }
      } catch (Exception e) {
        Console.WriteLine("{\"type\":\"error\",\"message\":\"" + Esc(e.Message) + "\"}");
      }
    }
    Emit(cmd == "state");
  }

  [MTAThread]
  static void Main() {
    Console.OutputEncoding = new UTF8Encoding(false);
    Thread input = new Thread(() => {
      string line;
      while ((line = Console.ReadLine()) != null) {
        if (line.Trim() == "quit") break;
        if (line.Trim().Length > 0) Run(line);
      }
      Environment.Exit(0);
    });
    input.IsBackground = true;
    input.Start();

    while (true) {
      Emit(false);
      Thread.Sleep(400);
    }
  }
}
