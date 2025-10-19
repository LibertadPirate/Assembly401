using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Dissonance.Audio.Capture;
using Dissonance.Config;
using EFT.Communications;
using EFT.UI;
using TMPro;
using UnityEngine.Audio;

// Token: 0x0200131C RID: 4892
public class GClass1072 : GClass1071<SoundSettingsControllerClass>
{
	// Token: 0x17001745 RID: 5957
	// (get) Token: 0x06009CF5 RID: 40181 RVA: 0x001E01EF File Offset: 0x001DE3EF
	public static AudioMixer AudioMixer_0
	{
		get
		{
			if (!(GClass1072.AudioMixer_0_1 != null))
			{
				return GClass1072.AudioMixer_0_1 = GClass861.Load<AudioMixer>("Audio/MasterMixer");
			}
			return GClass1072.AudioMixer_0_1;
		}
	}

	// Token: 0x17001746 RID: 5958
	// (get) Token: 0x06009CF6 RID: 40182 RVA: 0x001E0214 File Offset: 0x001DE414
	// (set) Token: 0x06009CF7 RID: 40183 RVA: 0x001E021C File Offset: 0x001DE41C
	public string VoipDisabledReason
	{
		get
		{
			return this.String_0;
		}
		set
		{
			this.String_0 = value;
			if (!string.IsNullOrEmpty(this.String_0) && this.Gparam_0.VoipEnabled)
			{
				NotificationManagerClass.DisplayWarningNotification(this.String_0.Localized(null), ENotificationDurationType.Default);
			}
		}
	}

	// Token: 0x06009CF8 RID: 40184 RVA: 0x001E0256 File Offset: 0x001DE456
	public void ResetVoipDisabledReason()
	{
		this.VoipDisabledReason = null;
	}

	// Token: 0x06009CF9 RID: 40185 RVA: 0x001E025F File Offset: 0x001DE45F
	public void VoipDisabledByServer()
	{
		this.VoipDisabledReason = "Voip/DisabledForRaid";
	}

	// Token: 0x06009CFA RID: 40186 RVA: 0x001E026C File Offset: 0x001DE46C
	public void VoipDisabledInLocalGame()
	{
		this.VoipDisabledReason = "Voip/DisabledForOffline";
	}

	// Token: 0x06009CFB RID: 40187 RVA: 0x001E0279 File Offset: 0x001DE479
	public void VoipDisabledByInitializationFail()
	{
		this.VoipDisabledReason = "Voip/InitializationFailed";
	}

	// Token: 0x17001747 RID: 5959
	// (get) Token: 0x06009CFC RID: 40188 RVA: 0x001E0286 File Offset: 0x001DE486
	// (set) Token: 0x06009CFD RID: 40189 RVA: 0x001E0289 File Offset: 0x001DE489
	public static bool IsVoipFirstMessageShown
	{
		get
		{
			return true;
		}
		set
		{
			PlayerPrefHelperClass.SetIntForProfile("voip_first_message_shown", value ? 1 : 0);
		}
	}

	// Token: 0x06009CFE RID: 40190 RVA: 0x001E029C File Offset: 0x001DE49C
	public void CheckVoipInitialization()
	{
		this.Gparam_0.VoipEnabled.Value &= GClass1072.IsVoipFirstMessageShown;
		if (SoundSettingsControllerClass.CheckMicrophone())
		{
			this.ResetVoipDisabledReason();
			return;
		}
		this.VoipDisabledByInitializationFail();
	}

	// Token: 0x06009CFF RID: 40191 RVA: 0x001E02CE File Offset: 0x001DE4CE
	public override SoundSettingsControllerClass SettingsGroupFactory()
	{
		return new SoundSettingsControllerClass();
	}

	// Token: 0x06009D00 RID: 40192 RVA: 0x004D8460 File Offset: 0x004D6660
	public override void CreateBindings()
	{
		base.method_0<int>(this.Gparam_0.OverallVolume, new Action<int>(this.method_8));
		base.method_0<int>(this.Gparam_0.MusicVolume, new Action<int>(this.method_9));
		base.method_0<int>(this.Gparam_0.InterfaceVolume, new Action<int>(this.method_10));
		base.method_0<int>(this.Gparam_0.ChatVolume, new Action<int>(this.method_11));
		base.method_0<int>(this.Gparam_0.HideoutVolume, new Action<int>(this.method_3));
		base.method_0<int>(this.Gparam_0.MicrophoneSensitivity, new Action<int>(this.method_6));
		base.method_0<NoiseSuppressionLevels>(this.Gparam_0.DenoiseAmount, new Action<NoiseSuppressionLevels>(this.method_7));
		base.method_1<bool>(this.Gparam_0.VoipEnabled, new Action<bool>(this.method_5));
	}

	// Token: 0x06009D01 RID: 40193 RVA: 0x004D8558 File Offset: 0x004D6758
	public void method_3(int index)
	{
		string mixerChannel = string.Empty;
		if (Singleton<GUISounds>.Instantiated && Singleton<GUISounds>.Instance.HideoutSoundActive)
		{
			mixerChannel = "HideoutVolume";
		}
		this.method_4(mixerChannel, index);
	}

	// Token: 0x06009D02 RID: 40194 RVA: 0x001E02D5 File Offset: 0x001DE4D5
	public void method_4(string mixerChannel, int index)
	{
		if (!string.IsNullOrEmpty(mixerChannel))
		{
			GClass1072.AudioMixer_0.SetFloat(mixerChannel, (float)this.Gparam_0.GetRealSoundValue(index));
		}
	}

	// Token: 0x06009D03 RID: 40195 RVA: 0x004D858C File Offset: 0x004D678C
	public void method_5(bool value)
	{
		if (!this.Bool_0)
		{
			if (value)
			{
				NotificationManagerClass.DisplayMessageNotification("Voip/EnabledNotification".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			}
			else
			{
				NotificationManagerClass.DisplayWarningNotification("Voip/DisabledNotification".Localized(null), ENotificationDurationType.Default);
			}
		}
		if (value && this.Bool_0 && !GClass1072.IsVoipFirstMessageShown && !(ItemUiContext.Instance == null))
		{
			ItemUiContext.Instance.ShowMessageWindow("Voip/FirstTimeMessage".Localized(null), null, null, "Voip/FirstTimeMessageHeader".Localized(null), 0f, true, TextAlignmentOptions.Left);
			GClass1072.IsVoipFirstMessageShown = true;
			return;
		}
	}

	// Token: 0x06009D04 RID: 40196 RVA: 0x001E02F8 File Offset: 0x001DE4F8
	public void method_6(int value)
	{
		VoiceSettings.Instance.VadSensitivity = (VadSensitivityLevels)(value - 1);
	}

	// Token: 0x06009D05 RID: 40197 RVA: 0x001E0307 File Offset: 0x001DE507
	public void method_7(NoiseSuppressionLevels value)
	{
		VoiceSettings.Instance.DenoiseAmount = value;
	}

	// Token: 0x06009D07 RID: 40199 RVA: 0x001E031C File Offset: 0x001DE51C
	[CompilerGenerated]
	public void method_8(int x)
	{
		this.method_4("MasterVolume", x);
	}

	// Token: 0x06009D08 RID: 40200 RVA: 0x001E032A File Offset: 0x001DE52A
	[CompilerGenerated]
	public void method_9(int x)
	{
		this.method_4("MusicVolume", x);
	}

	// Token: 0x06009D09 RID: 40201 RVA: 0x001E0338 File Offset: 0x001DE538
	[CompilerGenerated]
	public void method_10(int x)
	{
		this.method_4("UIVolume", x);
	}

	// Token: 0x06009D0A RID: 40202 RVA: 0x001E0346 File Offset: 0x001DE546
	[CompilerGenerated]
	public void method_11(int x)
	{
		this.method_4("ChatVolume", x);
	}

	// Token: 0x04007F77 RID: 32631
	public const string VOIP_INIT_FAILED = "Voip/InitializationFailed";

	// Token: 0x04007F78 RID: 32632
	[NonSerialized]
	public static AudioMixer AudioMixer_0_1;

	// Token: 0x04007F79 RID: 32633
	[NonSerialized]
	public string String_0;
}
