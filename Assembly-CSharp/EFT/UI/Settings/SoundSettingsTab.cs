using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Comfort.Common;
using Dissonance.Audio.Capture;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA8 RID: 8104
	public class SoundSettingsTab : SettingsTab
	{
		// Token: 0x0600FA10 RID: 64016 RVA: 0x005F7784 File Offset: 0x005F5984
		public void Show(SoundSettingsControllerClass soundSettings, InfoClass profileInfo, GClass2197 customization, ISession session, bool isUiBlockersActive)
		{
			this.UI.Dispose();
			this.soundSettingsControllerClass = soundSettings;
			this.gclass1072_0 = new GClass1072();
			this.gclass1072_0.BindTo(this.soundSettingsControllerClass, true);
			this.bool_1 = isUiBlockersActive;
			this.iSession = session;
			this.infoClass = profileInfo;
			this.gclass2197_0 = customization;
			this.method_6(this.soundSettingsControllerClass.OverallVolume);
			this.method_6(this.soundSettingsControllerClass.InterfaceVolume);
			this.method_6(this.soundSettingsControllerClass.ChatVolume);
			this.method_6(this.soundSettingsControllerClass.MusicVolume);
			this.method_6(this.soundSettingsControllerClass.HideoutVolume);
			this.method_7(this.soundSettingsControllerClass.MusicOnRaidEnd);
			this.method_9();
			AudioSettings.OnAudioConfigurationChanged += this.method_1;
		}

		// Token: 0x0600FA11 RID: 64017 RVA: 0x00220B30 File Offset: 0x0021ED30
		public void Update()
		{
			this.method_11();
		}

		// Token: 0x0600FA12 RID: 64018 RVA: 0x00220B38 File Offset: 0x0021ED38
		public override Task TakeSettingsFrom(SharedGameSettingsClass settingsManager)
		{
			this.soundSettingsControllerClass.TakeSettingsFrom(settingsManager.Sound.Default);
			return Task.CompletedTask;
		}

		// Token: 0x0600FA13 RID: 64019 RVA: 0x005F785C File Offset: 0x005F5A5C
		public override void OnTabSelected()
		{
			if (!this.bool_0)
			{
				GClass3681 voice = Singleton<CustomizationSolverClass>.Instance.GetVoice(this.gclass2197_0[EBodyModelPart.Voice]);
				this._voiceSelector.Initialize(voice.Name, this.infoClass.Side, new Func<MongoID, Task<bool>>(this.method_0));
				this.bool_0 = true;
			}
			this.UI.AddDisposable<VoiceSelector>(this._voiceSelector);
			VoiceSelector voiceSelector = this._voiceSelector;
			ProfileStatusClass activeProfileStatus = this.iSession.ActiveProfileStatus;
			voiceSelector.Show(activeProfileStatus != null && activeProfileStatus.status == EProfileStatus.Free && !this.bool_1);
			this.method_1(true);
		}

		// Token: 0x0600FA14 RID: 64020 RVA: 0x005F7904 File Offset: 0x005F5B04
		public Task<bool> method_0(MongoID voiceCustomizationId)
		{
			SoundSettingsTab.Struct1186 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.soundSettingsTab_0 = this;
			@struct.voiceCustomizationId = voiceCustomizationId;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SoundSettingsTab.Struct1186>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FA15 RID: 64021 RVA: 0x005F7950 File Offset: 0x005F5B50
		public void method_1(bool isDeviceChanged)
		{
			if (!isDeviceChanged)
			{
				return;
			}
			this.soundSettingsControllerClass.UpdateMicrophoneDevice();
			bool flag;
			object obj = (flag = (this.vOIPBanDataClass == null || this.vOIPBanDataClass.Expired)) && this.soundSettingsControllerClass.IsMicrophoneValid;
			bool flag2 = flag && !this.soundSettingsControllerClass.IsMicrophoneValid;
			string text = string.Empty;
			object obj2 = obj;
			if (obj2 != null)
			{
				this.gclass1072_0.ResetVoipDisabledReason();
				this.method_13();
			}
			else if (flag2)
			{
				text = "Voip/InitializationFailedTooltip";
				this.method_12(text.Localized(null));
			}
			bool value = (obj2 | flag2) != null && this.soundSettingsControllerClass.VoipEnabled;
			this.method_14(value);
			this._voipBanBlocker.SetBlock(!flag, text);
			this.settingToggle_0.BindTo(this.soundSettingsControllerClass.VoipEnabled);
			this.method_4(this.soundSettingsControllerClass.VoipDevice, SoundSettingsControllerClass.GetMicrophones());
		}

		// Token: 0x0600FA16 RID: 64022 RVA: 0x00220B55 File Offset: 0x0021ED55
		public void method_2()
		{
			this.method_3(this.soundSettingsControllerClass.VoipDevice, this._voipDropDownsSection, SoundSettingsControllerClass.GetMicrophones());
		}

		// Token: 0x0600FA17 RID: 64023 RVA: 0x00220B73 File Offset: 0x0021ED73
		public void method_3(GameSetting<string> setting, Transform container, ReadOnlyCollection<string> devices)
		{
			this.settingDropDown_0 = base.CreateControl<SettingDropDown>(this._dropDownPrefab, container);
			this.method_4(setting, devices);
			this.UI.AddDisposable(new Action(this.method_15));
		}

		// Token: 0x0600FA18 RID: 64024 RVA: 0x00220BA7 File Offset: 0x0021EDA7
		public void method_4(GameSetting<string> setting, ReadOnlyCollection<string> devices)
		{
			this.settingDropDown_0.BindTo<string>(setting, devices, new Func<string, string>(SoundSettingsTab.Class3238.class3238_0.method_0));
		}

		// Token: 0x0600FA19 RID: 64025 RVA: 0x005F7A38 File Offset: 0x005F5C38
		public void method_5(GameSetting<NoiseSuppressionLevels> setting, Transform container)
		{
			SoundSettingsTab.Class3239 @class = new SoundSettingsTab.Class3239();
			@class.deviceDropDown = base.CreateControl<SettingDropDown>(this._dropDownPrefab, container);
			@class.deviceDropDown.BindToEnum<NoiseSuppressionLevels>(setting, false, null, null);
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FA1A RID: 64026 RVA: 0x00220BD5 File Offset: 0x0021EDD5
		public void method_6(GameSetting<int> setting)
		{
			base.CreateControl<SettingSelectSlider>(this._selectSliderPrefab, this._slidersSection).BindIndexTo<int>(setting, this.readOnlyCollection_0, new Func<int, string>(SoundSettingsTab.Class3238.class3238_0.method_1));
		}

		// Token: 0x0600FA1B RID: 64027 RVA: 0x00220C14 File Offset: 0x0021EE14
		public void method_7(GameSetting<bool> setting)
		{
			base.CreateControl<SettingToggle>(this._togglePrefab, this._togglesSection).BindTo(setting);
		}

		// Token: 0x0600FA1C RID: 64028 RVA: 0x005F7A84 File Offset: 0x005F5C84
		public void method_8()
		{
			this.settingToggle_0 = base.CreateControl<SettingToggle>(this._togglePrefab, this._voipBanBlocker.Container);
			this.settingToggle_0.transform.SetSiblingIndex(0);
			this.settingToggle_0.BindTo(this.soundSettingsControllerClass.VoipEnabled);
			this.UI.BindState<bool>(this.soundSettingsControllerClass.VoipEnabled, new Action<bool>(this.method_14));
		}

		// Token: 0x0600FA1D RID: 64029 RVA: 0x005F7AF8 File Offset: 0x005F5CF8
		public void method_9()
		{
			this.method_8();
			this.method_2();
			this.method_5(this.soundSettingsControllerClass.DenoiseAmount, this._voipDropDownsSection);
			base.CreateControl<SettingFloatSlider>(this._floatSliderPrefab, this._voipSlidersSection).BindTo(this.soundSettingsControllerClass.MicrophoneSensitivity, 1, 4);
			base.CreateControl<SettingFloatSlider>(this._floatSliderPrefab, this._voipSlidersSection).BindTo(this.soundSettingsControllerClass.VoiceChatVolume, 0, 100);
			string voipDisabledReason = Singleton<SharedGameSettingsClass>.Instance.Sound.Controller.VoipDisabledReason;
			if (!string.IsNullOrEmpty(voipDisabledReason))
			{
				this._voipEnableBlocker.RemoveBlock();
				this._voipBanBlocker.StartBlock(voipDisabledReason + "Tooltip");
				this.method_12(voipDisabledReason.Localized(null));
				return;
			}
			this.infoClass.OnBanChanged += this.method_10;
			this.method_10(EBanType.Voip);
			this.UI.AddDisposable(new Action(this.method_16));
			this.method_14(this.soundSettingsControllerClass.VoipEnabled);
		}

		// Token: 0x0600FA1E RID: 64030 RVA: 0x005F7C08 File Offset: 0x005F5E08
		public void method_10(EBanType banType = EBanType.Voip)
		{
			if (banType != EBanType.Voip)
			{
				return;
			}
			VOIPBanDataClass ban = this.infoClass.GetBan(EBanType.Voip);
			if (ban != null)
			{
				this._voipEnableBlocker.RemoveBlock();
				this._voipBanBlocker.StartBlock("Voip/BlockedMessage");
				this.vOIPBanDataClass = ban;
				this.int_0 = -1;
				this.method_11();
				return;
			}
			this.method_14(this.soundSettingsControllerClass.VoipEnabled);
			this._voipBanBlocker.RemoveBlock();
			this._voipBanMessage.SetActive(false);
			this.vOIPBanDataClass = null;
		}

		// Token: 0x0600FA1F RID: 64031 RVA: 0x005F7C90 File Offset: 0x005F5E90
		public void method_11()
		{
			if (this.vOIPBanDataClass == null)
			{
				return;
			}
			TimeSpan timeLeft = this.vOIPBanDataClass.TimeLeft;
			if (timeLeft.Seconds == this.int_0)
			{
				return;
			}
			this.int_0 = timeLeft.Seconds;
			string text = "Voip/BlockedMessage".Localized(null);
			if (timeLeft.TotalSeconds < 1.0)
			{
				this.method_12(text);
				return;
			}
			this.method_12(text + " (" + timeLeft.TimeLeftShortFormat(' ') + ")");
		}

		// Token: 0x0600FA20 RID: 64032 RVA: 0x00220C2E File Offset: 0x0021EE2E
		public void method_12(string message)
		{
			this._voipBanMessageText.text = message;
			this._voipBanMessage.SetActive(true);
		}

		// Token: 0x0600FA21 RID: 64033 RVA: 0x00220C48 File Offset: 0x0021EE48
		public void method_13()
		{
			this._voipBanMessageText.text = string.Empty;
			this._voipBanMessage.SetActive(false);
		}

		// Token: 0x0600FA22 RID: 64034 RVA: 0x00220C66 File Offset: 0x0021EE66
		public void method_14(bool value)
		{
			this._voipEnableBlocker.SetBlock(!value, "Voip/DisabledNotification");
		}

		// Token: 0x0600FA23 RID: 64035 RVA: 0x005F7D14 File Offset: 0x005F5F14
		public override void Close()
		{
			this.bool_0 = false;
			GClass1072 gclass = this.gclass1072_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			base.Close();
			this.iSession = null;
			this.infoClass = null;
			this.gclass1072_0 = null;
			this.vOIPBanDataClass = null;
			AudioSettings.OnAudioConfigurationChanged -= this.method_1;
		}

		// Token: 0x0600FA25 RID: 64037 RVA: 0x00220CA1 File Offset: 0x0021EEA1
		[CompilerGenerated]
		public void method_15()
		{
			this.settingDropDown_0.Close();
		}

		// Token: 0x0600FA26 RID: 64038 RVA: 0x00220CAE File Offset: 0x0021EEAE
		[CompilerGenerated]
		public void method_16()
		{
			this.infoClass.OnBanChanged -= this.method_10;
		}

		// Token: 0x0400BFE2 RID: 49122
		private const string string_1 = "Error/VoiceChangingFailed";

		// Token: 0x0400BFE3 RID: 49123
		private readonly ReadOnlyCollection<int> readOnlyCollection_0 = Array.AsReadOnly<int>(new int[]
		{
			0,
			10,
			20,
			30,
			40,
			50,
			60,
			70,
			80,
			90,
			100
		});

		// Token: 0x0400BFE4 RID: 49124
		[SerializeField]
		private VoiceSelector _voiceSelector;

		// Token: 0x0400BFE5 RID: 49125
		[SerializeField]
		private Transform _slidersSection;

		// Token: 0x0400BFE6 RID: 49126
		[SerializeField]
		private Transform _togglesSection;

		// Token: 0x0400BFE7 RID: 49127
		[SerializeField]
		[Space]
		private SettingSelectSlider _selectSliderPrefab;

		// Token: 0x0400BFE8 RID: 49128
		[SerializeField]
		private SettingFloatSlider _floatSliderPrefab;

		// Token: 0x0400BFE9 RID: 49129
		[SerializeField]
		private SettingDropDown _dropDownPrefab;

		// Token: 0x0400BFEA RID: 49130
		[SerializeField]
		private SettingToggle _togglePrefab;

		// Token: 0x0400BFEB RID: 49131
		[SerializeField]
		[Space]
		private UiElementBlocker _voipEnableBlocker;

		// Token: 0x0400BFEC RID: 49132
		[SerializeField]
		private UiElementBlocker _voipBanBlocker;

		// Token: 0x0400BFED RID: 49133
		[SerializeField]
		private CustomTextMeshProUGUI _voipBanMessageText;

		// Token: 0x0400BFEE RID: 49134
		[SerializeField]
		private GameObject _voipBanMessage;

		// Token: 0x0400BFEF RID: 49135
		[SerializeField]
		[Space]
		private Transform _voipDropDownsSection;

		// Token: 0x0400BFF0 RID: 49136
		[SerializeField]
		private Transform _voipSlidersSection;

		// Token: 0x0400BFF1 RID: 49137
		private SoundSettingsControllerClass soundSettingsControllerClass;

		// Token: 0x0400BFF2 RID: 49138
		private GClass1072 gclass1072_0;

		// Token: 0x0400BFF3 RID: 49139
		private ISession iSession;

		// Token: 0x0400BFF4 RID: 49140
		private bool bool_0;

		// Token: 0x0400BFF5 RID: 49141
		private InfoClass infoClass;

		// Token: 0x0400BFF6 RID: 49142
		private GClass2197 gclass2197_0;

		// Token: 0x0400BFF7 RID: 49143
		private VOIPBanDataClass vOIPBanDataClass;

		// Token: 0x0400BFF8 RID: 49144
		private int int_0;

		// Token: 0x0400BFF9 RID: 49145
		private bool bool_1;

		// Token: 0x0400BFFA RID: 49146
		private SettingDropDown settingDropDown_0;

		// Token: 0x0400BFFB RID: 49147
		private SettingToggle settingToggle_0;

		// Token: 0x020036CB RID: 14027
		[CompilerGenerated]
		[Serializable]
		public class Class3238
		{
			// Token: 0x06015291 RID: 86673 RVA: 0x0025DF54 File Offset: 0x0025C154
			public string method_0(string x)
			{
				if (!(x == "Default") && !(x == "Settings/UnavailablePressType"))
				{
					return x;
				}
				return x.Localized(null);
			}

			// Token: 0x06015292 RID: 86674 RVA: 0x0025DF79 File Offset: 0x0025C179
			public string method_1(int x)
			{
				return x.ToString();
			}

			// Token: 0x04011E81 RID: 73345
			public static readonly SoundSettingsTab.Class3238 class3238_0 = new SoundSettingsTab.Class3238();

			// Token: 0x04011E82 RID: 73346
			public static Func<string, string> func_0;

			// Token: 0x04011E83 RID: 73347
			public static Func<int, string> func_1;
		}

		// Token: 0x020036CC RID: 14028
		[CompilerGenerated]
		public class Class3239
		{
			// Token: 0x06015294 RID: 86676 RVA: 0x0025DF8A File Offset: 0x0025C18A
			public void method_0()
			{
				this.deviceDropDown.Close();
			}

			// Token: 0x04011E84 RID: 73348
			public SettingDropDown deviceDropDown;
		}
	}
}
