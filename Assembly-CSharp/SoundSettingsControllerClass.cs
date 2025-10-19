using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using Dissonance.Audio.Capture;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200131D RID: 4893
public class SoundSettingsControllerClass : GClass1081<SoundSettingsControllerClass>
{
	// Token: 0x17001748 RID: 5960
	// (get) Token: 0x06009D0B RID: 40203 RVA: 0x001E0354 File Offset: 0x001DE554
	[JsonIgnore]
	public int InterfaceVolumeValue
	{
		get
		{
			return this.GetRealSoundValue(this.InterfaceVolume);
		}
	}

	// Token: 0x17001749 RID: 5961
	// (get) Token: 0x06009D0C RID: 40204 RVA: 0x001E0367 File Offset: 0x001DE567
	[JsonIgnore]
	public int MusicVolumeValue
	{
		get
		{
			return this.GetRealSoundValue(this.MusicVolume);
		}
	}

	// Token: 0x1700174A RID: 5962
	// (get) Token: 0x06009D0D RID: 40205 RVA: 0x001E037A File Offset: 0x001DE57A
	[JsonIgnore]
	public int HideoutVolumeValue
	{
		get
		{
			return this.GetRealSoundValue(this.HideoutVolume);
		}
	}

	// Token: 0x1700174B RID: 5963
	// (get) Token: 0x06009D0E RID: 40206 RVA: 0x001E038D File Offset: 0x001DE58D
	[JsonIgnore]
	public bool IsMicrophoneValid
	{
		get
		{
			return SoundSettingsControllerClass.Nullable_0 != null && SoundSettingsControllerClass.Nullable_0.Value;
		}
	}

	// Token: 0x06009D0F RID: 40207 RVA: 0x004D8628 File Offset: 0x004D6828
	public SoundSettingsControllerClass()
	{
		this.OverallVolume = base.method_2<int>("Settings/Sound/OverallVolume", 10, new Func<int, int>(SoundSettingsControllerClass.smethod_0));
		this.InterfaceVolume = base.method_2<int>("Settings/Sound/InterfaceVolume", 10, new Func<int, int>(SoundSettingsControllerClass.smethod_0));
		this.ChatVolume = base.method_2<int>("Settings/Sound/ChatVolume", 0, new Func<int, int>(SoundSettingsControllerClass.smethod_0));
		this.MusicVolume = base.method_2<int>("Settings/Sound/MusicVolume", 5, new Func<int, int>(SoundSettingsControllerClass.smethod_0));
		this.HideoutVolume = base.method_2<int>("Settings/Sound/HideoutVolume", 10, new Func<int, int>(SoundSettingsControllerClass.smethod_0));
		this.MusicOnRaidEnd = base.method_2<bool>("Settings/Sound/MusicOnRaidEnd", true, null);
		this.BinauralSound = base.method_2<bool>("Settings/Sound/BinauralSound", true, null);
		this.VoipEnabled = base.method_2<bool>("Voip/Enable", true, null);
		this.VoipDevice = base.method_2<string>("Voip/Device", "Default", new Func<string, string>(SoundSettingsControllerClass.ValidateMicrophone));
		this.VoiceChatVolume = base.method_2<int>("Voip/DeviceSensitivity", 100, new Func<int, int>(SoundSettingsControllerClass.Class1823.class1823_0.method_0));
		this.MicrophoneSensitivity = base.method_2<int>("Voip/MicrophoneSensitivity", 1, new Func<int, int>(SoundSettingsControllerClass.Class1823.class1823_0.method_1));
		this.DenoiseAmount = base.method_4<NoiseSuppressionLevels>("Voip/DenoiseAmount", NoiseSuppressionLevels.Moderate, null);
	}

	// Token: 0x06009D10 RID: 40208 RVA: 0x001E03A7 File Offset: 0x001DE5A7
	public static int smethod_0(int value)
	{
		return Mathf.Clamp(value, 0, SoundSettingsControllerClass.Int_0.Length);
	}

	// Token: 0x06009D11 RID: 40209 RVA: 0x001E03B7 File Offset: 0x001DE5B7
	public int GetRealSoundValue(int index)
	{
		return SoundSettingsControllerClass.Int_0[index];
	}

	// Token: 0x06009D12 RID: 40210 RVA: 0x001E03C0 File Offset: 0x001DE5C0
	public static string ValidateMicrophone(string device)
	{
		if (Microphone.devices.Length == 0)
		{
			return SoundSettingsControllerClass.String_0.First<string>();
		}
		if (!SoundSettingsControllerClass.IsValidMicrophone(device))
		{
			return "Default";
		}
		return device;
	}

	// Token: 0x06009D13 RID: 40211 RVA: 0x004D87A8 File Offset: 0x004D69A8
	public static ReadOnlyCollection<string> GetMicrophones()
	{
		string[] devices = Microphone.devices;
		if (devices.Length == 0)
		{
			return Array.AsReadOnly<string>(SoundSettingsControllerClass.String_0);
		}
		List<string> list = new List<string>(devices.Length + 1);
		list.Add("Default");
		list.AddRange(devices);
		return new ReadOnlyCollection<string>(list);
	}

	// Token: 0x06009D14 RID: 40212 RVA: 0x001E03E4 File Offset: 0x001DE5E4
	public static bool IsValidMicrophone(string device)
	{
		return device == "Default" || Microphone.devices.Contains(device);
	}

	// Token: 0x06009D15 RID: 40213 RVA: 0x001E0400 File Offset: 0x001DE600
	public static bool IsCurrentMicrophoneValid()
	{
		return SoundSettingsControllerClass.IsValidMicrophone(SoundSettingsControllerClass.DefaultMicrophone);
	}

	// Token: 0x1700174C RID: 5964
	// (get) Token: 0x06009D16 RID: 40214 RVA: 0x001E040C File Offset: 0x001DE60C
	public static string DefaultMicrophone
	{
		get
		{
			return Microphone.devices.FirstOrDefault<string>();
		}
	}

	// Token: 0x06009D17 RID: 40215 RVA: 0x001E0418 File Offset: 0x001DE618
	public static bool smethod_1(bool voipEnabled)
	{
		return voipEnabled && SoundSettingsControllerClass.CheckMicrophone();
	}

	// Token: 0x06009D18 RID: 40216 RVA: 0x004D87EC File Offset: 0x004D69EC
	public static bool CheckMicrophone()
	{
		if (SoundSettingsControllerClass.Nullable_0 != null)
		{
			return SoundSettingsControllerClass.Nullable_0.Value;
		}
		try
		{
			foreach (string text in Microphone.devices)
			{
				int num;
				int num2;
				Microphone.GetDeviceCaps(text, out num, out num2);
				if (!(Microphone.Start(text, true, 1, num2) == null))
				{
					Debug.Log(string.Format("CheckMicrophone succeed. Selected device:{0} minFreq:{1}, maxFreq:{2}", text, num, num2));
					SoundSettingsControllerClass.Nullable_0 = new bool?(true);
					return true;
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		GClass722.Instance.LogWarn("CheckMicrophone failed. Devices:" + string.Join(", ", Microphone.devices), Array.Empty<object>());
		SoundSettingsControllerClass.Nullable_0 = new bool?(false);
		return false;
	}

	// Token: 0x06009D19 RID: 40217 RVA: 0x004D88C4 File Offset: 0x004D6AC4
	public void ForceApplyVolumeSettings()
	{
		this.OverallVolume.ForceApply();
		this.InterfaceVolume.ForceApply();
		this.ChatVolume.ForceApply();
		this.MusicVolume.ForceApply();
		this.HideoutVolume.ForceApply();
		this.VoiceChatVolume.ForceApply();
		this.DenoiseAmount.ForceApply();
		this.MicrophoneSensitivity.ForceApply();
	}

	// Token: 0x06009D1A RID: 40218 RVA: 0x004D892C File Offset: 0x004D6B2C
	public void UpdateMicrophoneDevice()
	{
		string value = this.VoipDevice.Value;
		if (Microphone.devices.Contains(value))
		{
			return;
		}
		SoundSettingsControllerClass.Nullable_0 = null;
		if (!SoundSettingsControllerClass.CheckMicrophone())
		{
			this.VoipDevice.Value = SoundSettingsControllerClass.ValidateMicrophone(value);
			return;
		}
		this.VoipDevice.Value = SoundSettingsControllerClass.DefaultMicrophone;
	}

	// Token: 0x06009D1B RID: 40219 RVA: 0x001E0424 File Offset: 0x001DE624
	public override SoundSettingsControllerClass Clone()
	{
		SoundSettingsControllerClass soundSettingsControllerClass = new SoundSettingsControllerClass();
		soundSettingsControllerClass.TakeSettingsFrom(this);
		return soundSettingsControllerClass;
	}

	// Token: 0x04007F7A RID: 32634
	public const string NOTHING_DEVICE = "Settings/UnavailablePressType";

	// Token: 0x04007F7B RID: 32635
	public const string DEFAULT_DEVICE = "Default";

	// Token: 0x04007F7C RID: 32636
	[NonSerialized]
	public static bool? Nullable_0;

	// Token: 0x04007F7D RID: 32637
	public readonly GameSetting<int> OverallVolume;

	// Token: 0x04007F7E RID: 32638
	public readonly GameSetting<int> InterfaceVolume;

	// Token: 0x04007F7F RID: 32639
	public readonly GameSetting<int> ChatVolume;

	// Token: 0x04007F80 RID: 32640
	public readonly GameSetting<int> MusicVolume;

	// Token: 0x04007F81 RID: 32641
	public readonly GameSetting<int> HideoutVolume;

	// Token: 0x04007F82 RID: 32642
	public readonly GameSetting<bool> MusicOnRaidEnd;

	// Token: 0x04007F83 RID: 32643
	public readonly GameSetting<bool> BinauralSound;

	// Token: 0x04007F84 RID: 32644
	public readonly GameSetting<bool> VoipEnabled;

	// Token: 0x04007F85 RID: 32645
	public readonly GameSetting<string> VoipDevice;

	// Token: 0x04007F86 RID: 32646
	public readonly GameSetting<int> VoiceChatVolume;

	// Token: 0x04007F87 RID: 32647
	public readonly GameSetting<int> MicrophoneSensitivity;

	// Token: 0x04007F88 RID: 32648
	public readonly GameSetting<NoiseSuppressionLevels> DenoiseAmount;

	// Token: 0x04007F89 RID: 32649
	[NonSerialized]
	public static int[] Int_0 = new int[]
	{
		-80,
		-40,
		-30,
		-25,
		-20,
		-17,
		-11,
		-8,
		-5,
		-2,
		0
	};

	// Token: 0x04007F8A RID: 32650
	[NonSerialized]
	public static string[] String_0 = new string[]
	{
		"Settings/UnavailablePressType"
	};

	// Token: 0x02002CC4 RID: 11460
	[CompilerGenerated]
	[Serializable]
	public class Class1823
	{
		// Token: 0x060131CE RID: 78286 RVA: 0x00247A86 File Offset: 0x00245C86
		public int method_0(int x)
		{
			return Mathf.Clamp(x, 0, 100);
		}

		// Token: 0x060131CF RID: 78287 RVA: 0x00247A91 File Offset: 0x00245C91
		public int method_1(int x)
		{
			return Mathf.Clamp(x, 1, 4);
		}

		// Token: 0x0400FB9B RID: 64411
		public static readonly SoundSettingsControllerClass.Class1823 class1823_0 = new SoundSettingsControllerClass.Class1823();

		// Token: 0x0400FB9C RID: 64412
		public static Func<int, int> func_0;

		// Token: 0x0400FB9D RID: 64413
		public static Func<int, int> func_1;
	}
}
