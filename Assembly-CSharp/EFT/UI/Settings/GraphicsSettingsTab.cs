using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Comfort.Common;
using EFT.Settings.Graphics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA5 RID: 8101
	public class GraphicsSettingsTab : SettingsTab
	{
		// Token: 0x0600F9C6 RID: 63942 RVA: 0x005F5688 File Offset: 0x005F3888
		public void Show(GraphicsSettingsClass graphicsSettings, bool blockersEnabled)
		{
			GraphicsSettingsTab.Class3225 @class = new GraphicsSettingsTab.Class3225();
			@class.graphicsSettingsTab_0 = this;
			this.list_2 = new List<byte>();
			this.readOnlyCollection_8 = this.list_2.AsReadOnly();
			this.list_3 = new List<EftResolution>();
			this.readOnlyCollection_9 = this.list_3.AsReadOnly();
			this.list_4 = new List<AspectRatio>();
			this.readOnlyCollection_10 = this.list_4.AsReadOnly();
			this.bool_0 = false;
			this._tempSettings = graphicsSettings;
			SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> graphics = Singleton<SharedGameSettingsClass>.Instance.Graphics;
			this.graphicsSettingsClass = graphics.Settings;
			UiElementBlocker[] inRaidBlockers = this._inRaidBlockers;
			for (int i = 0; i < inRaidBlockers.Length; i++)
			{
				inRaidBlockers[i].SetBlock(blockersEnabled, "You cannot modify texture quality in raid.");
			}
			this.method_14();
			this.method_15();
			this.method_1();
			SettingsTab.BindNumberSliderToSetting(this._lobbyFramerate, this._tempSettings.LobbyFramerate, (float)GameGraphicsClass.MinFramerateLimit, (float)GameGraphicsClass.MaxFramerateLobbyLimit);
			SettingsTab.BindNumberSliderToSetting(this._gameFramerate, this._tempSettings.GameFramerate, (float)GameGraphicsClass.MinFramerateLimit, (float)GameGraphicsClass.MaxFramerateGameLimit);
			this.method_16();
			int num = this._superSampling.transform.parent.GetSiblingIndex();
			SettingDropDown settingDropDown = base.CreateControl<SettingDropDown>(this._dropDownPrefab, this._otherSettingsContainer);
			settingDropDown.GetOrCreateTooltip().SetMessageText("Settings/Graphics/CloudsQualityTooltip", false);
			settingDropDown.transform.SetSiblingIndex(num - 1);
			settingDropDown.BindToEnum<CloudsMode>(this._tempSettings.CloudsQuality, true, null, new Action(this.method_17));
			this.UI.SubscribeState<CloudsMode>(this._tempSettings.CloudsQuality, new Action<CloudsMode>(@class.method_0));
			SettingsTab.BindNumberSliderToSetting(this._sharpen, this._tempSettings.Sharpen, GameGraphicsClass.MinSharpening, GameGraphicsClass.MaxSharpening, "F1");
			this.UI.SubscribeState<float>(this._tempSettings.Sharpen, new Action<float>(@class.method_1));
			this.method_22<float>(this._objectLodQuality, this._tempSettings.LodBias, GraphicsSettingsTab.readOnlyCollection_3, new Func<float, string>(GraphicsSettingsTab.Class3216.class3216_0.method_0));
			this.UI.SubscribeState<float>(this._tempSettings.LodBias, new Action<float>(@class.method_2));
			this.method_22<float>(this._overallVisibility, this._tempSettings.OverallVisibility, GraphicsSettingsTab.readOnlyCollection_0, new Func<float, string>(GraphicsSettingsTab.Class3216.class3216_0.method_1));
			this.UI.SubscribeState<float>(this._tempSettings.OverallVisibility, new Action<float>(@class.method_3));
			this.method_22<int>(this._mipStreamingBuffersSize, this._tempSettings.MipStreamingBufferSize, GraphicsSettingsTab.readOnlyCollection_1, new Func<int, string>(GraphicsSettingsTab.Class3216.class3216_0.method_2));
			this.UI.SubscribeState<int>(this._tempSettings.MipStreamingBufferSize, new Action<int>(@class.method_4));
			this.method_22<int>(this._mipStreamingDiskUsageIntensity, this._tempSettings.MipStreamingIOCount, GraphicsSettingsTab.readOnlyCollection_2, new Func<int, string>(GraphicsSettingsTab.Class3216.class3216_0.method_3));
			this.UI.SubscribeState<int>(this._tempSettings.MipStreamingIOCount, new Action<int>(@class.method_5));
			this.method_24<ESSAOMode>(this._ssao, this._tempSettings.Ssao, true);
			this.UI.SubscribeState<ESSAOMode>(this._tempSettings.Ssao, new Action<ESSAOMode>(@class.method_6));
			this.method_24<ESSRMode>(this._screenSpaceReflections, this._tempSettings.SSR, true);
			this.UI.SubscribeState<ESSRMode>(this._tempSettings.SSR, new Action<ESSRMode>(@class.method_7));
			this.method_24<AnisotropicFiltering>(this._anisotropicFiltering, this._tempSettings.AnisotropicFiltering, true);
			this.UI.SubscribeState<AnisotropicFiltering>(this._tempSettings.AnisotropicFiltering, new Action<AnisotropicFiltering>(@class.method_8));
			this.method_24<ESamplingMode>(this._superSampling, this._tempSettings.SuperSampling, true);
			this.UI.SubscribeState<ESamplingMode>(this._tempSettings.SuperSampling, new Action<ESamplingMode>(@class.method_9));
			this.method_24<EAntialiasingMode>(this._antiAliasing, this._tempSettings.AntiAliasing, true);
			this.UI.SubscribeState<EAntialiasingMode>(this._tempSettings.AntiAliasing, new Action<EAntialiasingMode>(@class.method_10));
			this.method_23(this._volumetricLight, this._tempSettings.VolumetricLight);
			this.UI.SubscribeState<bool>(this._tempSettings.VolumetricLight, new Action<bool>(@class.method_11));
			this.method_23(this._grassShadow, this._tempSettings.GrassShadow);
			this.UI.SubscribeState<bool>(this._tempSettings.GrassShadow, new Action<bool>(@class.method_12));
			this.method_23(this._zBlur, this._tempSettings.ZBlur);
			this.UI.SubscribeState<bool>(this._tempSettings.ZBlur, new Action<bool>(@class.method_13));
			this.method_23(this._chromaticAberrations, this._tempSettings.ChromaticAberrations);
			this.UI.SubscribeState<bool>(this._tempSettings.ChromaticAberrations, new Action<bool>(@class.method_14));
			this.method_23(this._noise, this._tempSettings.Noise);
			this.UI.SubscribeState<bool>(this._tempSettings.Noise, new Action<bool>(@class.method_15));
			SettingsTab.ShowFakeToggle(this._multimonitorSupport);
			SettingsTab.ShowFakeToggle(this._bloom);
			SettingsTab.BindToggleToSetting(this._vSync, this._tempSettings.VSync, null);
			this.UI.BindState<bool>(this._tempSettings.VSync, new Action<bool>(this.method_19));
			SettingsTab.BindToggleToSetting(this._raidFpsLimit, this._tempSettings.DisableGameFramerateLimit, null);
			this.UI.BindState<bool>(this._tempSettings.DisableGameFramerateLimit, new Action<bool>(this.method_20));
			this.method_23(this._highQualityColor, this._tempSettings.HighQualityColor);
			this.UI.SubscribeState<bool>(this._tempSettings.HighQualityColor, new Action<bool>(GraphicsSettingsTab.Class3216.class3216_0.method_4));
			this.UI.SubscribeState<bool>(this._tempSettings.HighQualityColor, new Action<bool>(@class.method_16));
			this.method_13();
			this.method_23(this._mipStreaming, this._tempSettings.MipStreaming);
			this.UI.SubscribeState<bool>(this._tempSettings.MipStreaming, new Action<bool>(@class.method_17));
			this.UI.SubscribeState<bool>(this._tempSettings.MipStreaming, new Action<bool>(@class.method_18));
			this.UI.SubscribeState<bool>(this._tempSettings.MipStreaming, new Action<bool>(@class.method_19));
			this.method_23(this._sdTarkovStreets, this._tempSettings.SdTarkovStreets);
			this._sdTarkovStreets.interactable = !GClass2340.InRaid;
			this.method_12();
			this.method_24<ENvidiaReflexMode>(this._nvidiaReflexTypeDropdown, this._tempSettings.NVidiaReflex, false);
			this.UI.BindState<ENvidiaReflexMode>(this._tempSettings.NVidiaReflex, new Action<ENvidiaReflexMode>(this.method_18));
			SettingDropDown settingDropDown2 = base.CreateControl<SettingDropDown>(this._dropDownPrefab, this._otherSettingsContainer);
			settingDropDown2.GetOrCreateTooltip().SetMessageText("Settings/Graphics/DLSSModeTooltip", false);
			settingDropDown2.transform.SetSiblingIndex(++num);
			settingDropDown2.BindToEnum<EDLSSMode>(this._tempSettings.DLSSMode, true, new Func<int, bool>(this.method_9), new Action(this.method_17));
			this.method_28(settingDropDown2);
			@class.dlssPreset = base.CreateControl<SettingDropDown>(this._dropDownPrefab, this._otherSettingsContainer);
			@class.dlssPreset.GetOrCreateTooltip().SetMessageText("Settings/Graphics/DLSSPresetTooltip", false);
			@class.dlssPreset.transform.SetSiblingIndex(++num);
			@class.dlssPreset.BindToEnum<EDLSSPreset>(this._tempSettings.DLSSPreset, true, new Func<int, bool>(this.method_0), null);
			this.UI.BindState<EDLSSMode>(this._tempSettings.DLSSMode, new Action<EDLSSMode>(@class.method_20));
			SettingDropDown settingDropDown3 = base.CreateControl<SettingDropDown>(this._dropDownPrefab, this._otherSettingsContainer);
			settingDropDown3.GetOrCreateTooltip().SetMessageText("Settings/Graphics/FSR2ModeTooltip", false);
			settingDropDown3.transform.SetSiblingIndex(++num);
			settingDropDown3.BindToEnum<EFSR2Mode>(this._tempSettings.FSR2Mode, true, new Func<int, bool>(this.method_10), new Action(this.method_17));
			this.method_29(settingDropDown3);
			SettingDropDown settingDropDown4 = base.CreateControl<SettingDropDown>(this._dropDownPrefab, this._otherSettingsContainer);
			settingDropDown4.GetOrCreateTooltip().SetMessageText("Settings/Graphics/FSR3ModeTooltip", false);
			settingDropDown4.transform.SetSiblingIndex(num + 1);
			settingDropDown4.BindToEnum<EFSR3Mode>(this._tempSettings.FSR3Mode, true, new Func<int, bool>(this.method_11), new Action(this.method_17));
			this.method_30(settingDropDown4);
			this.method_31();
			this.UI.SubscribeState<EDLSSMode>(this._tempSettings.DLSSMode, new Action<EDLSSMode>(@class.method_21));
			this.UI.SubscribeState<EFSR2Mode>(this._tempSettings.FSR2Mode, new Action<EFSR2Mode>(@class.method_22));
			this.UI.SubscribeState<EFSR3Mode>(this._tempSettings.FSR3Mode, new Action<EFSR3Mode>(@class.method_23));
			this.UI.SubscribeState<ESamplingMode>(this._tempSettings.SuperSampling, new Action<ESamplingMode>(@class.method_24));
			this._settingsScroll.verticalNormalizedPosition = 1f;
			this.UpdateRecommendedVRAMLabel();
		}

		// Token: 0x0600F9C7 RID: 63943 RVA: 0x005F606C File Offset: 0x005F426C
		public bool method_0(int modeIndex)
		{
			EDLSSPreset edlsspreset = GClass866<EDLSSPreset>.Values.ElementAt(modeIndex);
			string name = Enum.GetName(typeof(EDLSSPreset), edlsspreset);
			return name != null && !name.ToLowerInvariant().Contains("_reserved");
		}

		// Token: 0x0600F9C8 RID: 63944 RVA: 0x0022090B File Offset: 0x0021EB0B
		public override Task TakeSettingsFrom(SharedGameSettingsClass settingsManager)
		{
			this._tempSettings.TakeSettingsFrom(settingsManager.Graphics.Default);
			return Task.CompletedTask;
		}

		// Token: 0x0600F9C9 RID: 63945 RVA: 0x005F60B4 File Offset: 0x005F42B4
		public void method_1()
		{
			GraphicsSettingsTab.Class3226 @class = new GraphicsSettingsTab.Class3226();
			@class.graphicsSettingsTab_0 = this;
			@class.displayProxy = new GClass1078<GStruct293, byte>(this._tempSettings.DisplaySettings, new Func<GStruct293, byte>(GraphicsSettingsTab.Class3216.class3216_0.method_5), new Func<byte, Task>(this.method_5));
			@class.aspectRatioProxy = new GClass1078<GStruct293, AspectRatio>(this._tempSettings.DisplaySettings, new Func<GStruct293, AspectRatio>(GraphicsSettingsTab.Class3216.class3216_0.method_6), new Func<AspectRatio, Task>(this.method_8));
			@class.resolutionProxy = new GClass1078<GStruct293, EftResolution>(this._tempSettings.DisplaySettings, new Func<GStruct293, EftResolution>(GraphicsSettingsTab.Class3216.class3216_0.method_7), new Func<EftResolution, Task>(this.method_7));
			@class.fullScreenProxy = new GClass1078<GStruct293, FullScreenMode>(this._tempSettings.DisplaySettings, new Func<GStruct293, FullScreenMode>(GraphicsSettingsTab.Class3216.class3216_0.method_8), new Func<FullScreenMode, Task>(this.method_6));
			this.UI.SubscribeState<GStruct293>(this.graphicsSettingsClass.DisplaySettings, new Action<GStruct293>(@class.method_0));
			@class.unsubs = new CompositeDisposableClass();
			this.UI.AddDisposable<CompositeDisposableClass>(@class.unsubs);
			this.UI.AddDisposable(this.graphicsSettingsClass.DisplaySettings.Bind(new Action<GStruct293>(@class.method_1)));
		}

		// Token: 0x0600F9CA RID: 63946 RVA: 0x005F6238 File Offset: 0x005F4438
		public void method_2()
		{
			int num = Class1826.smethod_4();
			this.list_2.Clear();
			byte b = 0;
			while ((int)b < num)
			{
				this.list_2.Add(b);
				b += 1;
			}
			this.list_3.Clear();
			this.list_3.AddRange(Class1826.smethod_20());
			this.list_4.Clear();
			this.list_4.AddRange(Class1824.ReadOnlyCollection_0);
		}

		// Token: 0x0600F9CB RID: 63947 RVA: 0x00220928 File Offset: 0x0021EB28
		public IEnumerator method_3()
		{
			GraphicsSettingsTab.Class3228 @class = new GraphicsSettingsTab.Class3228(0);
			@class.graphicsSettingsTab_0 = this;
			return @class;
		}

		// Token: 0x0600F9CC RID: 63948 RVA: 0x005F62A8 File Offset: 0x005F44A8
		public void LateUpdate()
		{
			if (this.graphicsSettingsClass.InApplyDisplaySettingsProcess)
			{
				return;
			}
			if (Screen.fullScreenMode != FullScreenMode.Windowed)
			{
				return;
			}
			byte b;
			try
			{
				DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
				b = mainWindowDisplayInfo.smethod_9();
			}
			catch (Exception)
			{
				base.StartCoroutine(this.method_3());
				return;
			}
			GStruct293 value = this._tempSettings.DisplaySettings.Value;
			if (value.Display == b)
			{
				return;
			}
			value.Display = b;
			this._tempSettings.DisplaySettings.Value = value;
			value = this._tempSettings.DisplaySettings.Value;
			this.method_2();
			this.graphicsSettingsClass.DisplaySettings.SetValue(value).HandleExceptions();
		}

		// Token: 0x0600F9CD RID: 63949 RVA: 0x005F6360 File Offset: 0x005F4560
		public Task method_4(GStruct293 newSettings)
		{
			GraphicsSettingsTab.Struct1184 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.graphicsSettingsTab_0 = this;
			@struct.newSettings = newSettings;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GraphicsSettingsTab.Struct1184>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F9CE RID: 63950 RVA: 0x005F63AC File Offset: 0x005F45AC
		public Task method_5(byte displayIndex)
		{
			GStruct293 storedDisplaySettings = this.graphicsSettingsClass.GetStoredDisplaySettings(displayIndex);
			return this.method_4(storedDisplaySettings);
		}

		// Token: 0x0600F9CF RID: 63951 RVA: 0x005F63D0 File Offset: 0x005F45D0
		public Task method_6(FullScreenMode mode)
		{
			GStruct293 storedDisplaySettings = this.graphicsSettingsClass.GetStoredDisplaySettings(mode);
			return this.method_4(storedDisplaySettings);
		}

		// Token: 0x0600F9D0 RID: 63952 RVA: 0x005F63F4 File Offset: 0x005F45F4
		public Task method_7(EftResolution resolution)
		{
			GStruct293 value = this.graphicsSettingsClass.DisplaySettings.Value;
			if (value.Resolution == resolution)
			{
				return Task.CompletedTask;
			}
			value.Resolution = resolution;
			return this.method_4(value);
		}

		// Token: 0x0600F9D1 RID: 63953 RVA: 0x005F6438 File Offset: 0x005F4638
		public Task method_8(AspectRatio ratio)
		{
			GStruct293 value = this.graphicsSettingsClass.DisplaySettings.Value;
			if (value.AspectRatio.Equals(ratio))
			{
				return Task.CompletedTask;
			}
			value.AspectRatio = ratio;
			return this.method_4(value);
		}

		// Token: 0x0600F9D2 RID: 63954 RVA: 0x00220937 File Offset: 0x0021EB37
		public bool method_9(int modeIndex)
		{
			return this._tempSettings.IsDLSSModeAllowed(GClass866<EDLSSMode>.Values.ElementAt(modeIndex));
		}

		// Token: 0x0600F9D3 RID: 63955 RVA: 0x0022094F File Offset: 0x0021EB4F
		public bool method_10(int modeIndex)
		{
			return this._tempSettings.IsFSR2ModeAllowed(GClass866<EFSR2Mode>.Values.ElementAt(modeIndex));
		}

		// Token: 0x0600F9D4 RID: 63956 RVA: 0x00220967 File Offset: 0x0021EB67
		public bool method_11(int modeIndex)
		{
			return this._tempSettings.IsFSR3ModeAllowed(GClass866<EFSR3Mode>.Values.ElementAt(modeIndex));
		}

		// Token: 0x0600F9D5 RID: 63957 RVA: 0x005F647C File Offset: 0x005F467C
		public void method_12()
		{
			bool block = !GClass3692.IsReflexAvailable();
			UiElementBlocker[] reflexNotAvailableBlockers = this._reflexNotAvailableBlockers;
			for (int i = 0; i < reflexNotAvailableBlockers.Length; i++)
			{
				reflexNotAvailableBlockers[i].SetBlock(block, "Ui/Settings/NVidiaReflexNotAvailable");
			}
		}

		// Token: 0x0600F9D6 RID: 63958 RVA: 0x005F64B8 File Offset: 0x005F46B8
		public void method_13()
		{
			bool block = !this._tempSettings.MipStreaming.Value;
			UiElementBlocker[] mipStreamingParametersBlockers = this._mipStreamingParametersBlockers;
			for (int i = 0; i < mipStreamingParametersBlockers.Length; i++)
			{
				mipStreamingParametersBlockers[i].SetBlock(block, "Ui/Settings/CantModifyWhenMipStreamingIsOff");
			}
		}

		// Token: 0x0600F9D7 RID: 63959 RVA: 0x005F64FC File Offset: 0x005F46FC
		public void method_14()
		{
			this._graphicsQuality.Show(new Func<string[]>(GraphicsSettingsTab.Class3216.class3216_0.method_14));
			this.UI.AddDisposable<SelectSlider>(this._graphicsQuality);
			int indexFromQuality = GClass2394.GetIndexFromQuality(this._tempSettings.GraphicsQuality);
			this._graphicsQuality.UpdateValue(indexFromQuality, false, null, null);
			this._graphicsQuality.Bind(new Action<int>(this.method_32));
			if (this._tempSettings.GraphicsQuality.Value == null)
			{
				this._graphicsQuality.method_1("custom".Localized(null));
			}
			this.UI.SubscribeState<int?>(this._tempSettings.GraphicsQuality, new Action<int?>(this.ApplyQualitySettings));
		}

		// Token: 0x0600F9D8 RID: 63960 RVA: 0x005F65E4 File Offset: 0x005F47E4
		public virtual void ApplyQualitySettings(int? quality)
		{
			if (quality != null)
			{
				GClass2394.GetPreset(new int?(quality.Value)).Apply(this._tempSettings);
			}
			else
			{
				this._graphicsQuality.UpdateValue(0, false, null, null);
				this._graphicsQuality.method_1("custom".Localized(null));
			}
			this.UpdateRecommendedVRAMLabel();
		}

		// Token: 0x0600F9D9 RID: 63961 RVA: 0x005F6654 File Offset: 0x005F4854
		public void method_15()
		{
			this._textureQuality.Interactable = !GClass2340.InRaid;
			this.method_21(this._textureQuality, this._tempSettings.TextureQuality, GraphicsSettingsTab.readOnlyCollection_6);
			this.UI.SubscribeState<int>(this._tempSettings.TextureQuality, new Action<int>(this.method_33));
		}

		// Token: 0x0600F9DA RID: 63962 RVA: 0x0022097F File Offset: 0x0021EB7F
		public void method_16()
		{
			this.method_21(this._shadowsQuality, this._tempSettings.ShadowsQuality, GraphicsSettingsTab.readOnlyCollection_7);
			this.UI.SubscribeState<int>(this._tempSettings.ShadowsQuality, new Action<int>(this.method_34));
		}

		// Token: 0x0600F9DB RID: 63963 RVA: 0x005F66B4 File Offset: 0x005F48B4
		public void method_17()
		{
			this._tempSettings.GraphicsQuality.Value = null;
		}

		// Token: 0x0600F9DC RID: 63964 RVA: 0x005F66DC File Offset: 0x005F48DC
		public void UpdateRecommendedVRAMLabel()
		{
			int num = 0;
			if (this.vramUsageWrapper_0 == null)
			{
				Camera[] allCameras = Camera.allCameras;
				Camera camera = null;
				Camera[] array = allCameras;
				int i = 0;
				while (i < array.Length)
				{
					Camera camera2 = array[i];
					if (!(camera2.name == "MainMenuCamera"))
					{
						i++;
					}
					else
					{
						camera = camera2;
						IL_42:
						if (!(camera != null))
						{
							goto IL_6F;
						}
						EnvironmentUIRoot componentInParent = camera.gameObject.GetComponentInParent<EnvironmentUIRoot>();
						if (componentInParent != null)
						{
							this.vramUsageWrapper_0 = componentInParent.VRamWrapper;
							goto IL_6F;
						}
						goto IL_6F;
					}
				}
				goto IL_42;
			}
			IL_6F:
			if (this.vramUsageWrapper_0 != null)
			{
				this.vramUsageWrapper_0.Update();
				num = (int)(this.vramUsageWrapper_0.localBudget / 1024UL / 1024UL);
			}
			int recommendedVRAM = GClass2394.GetRecommendedVRAM(this._tempSettings);
			if (recommendedVRAM == -1)
			{
				this._recommendedVRAMValueText.text = " " + "Unknown".Localized(null) + " / " + ((num != 0) ? num.ToString() : "????");
				this._recommendedVRAMValueText.color = Color.gray;
				return;
			}
			this._recommendedVRAMValueText.text = " " + recommendedVRAM.ToString() + " / " + ((num != 0) ? num.ToString() : "????");
			if (num == 0)
			{
				this._recommendedVRAMValueText.color = new Color(0.357f, 0.357f, 0.357f);
				return;
			}
			this._recommendedVRAMValueText.color = ((num < recommendedVRAM) ? new Color(0.451f, 0.243f, 0.235f) : new Color(0.278f, 0.502f, 0.396f));
		}

		// Token: 0x0600F9DD RID: 63965 RVA: 0x005F6874 File Offset: 0x005F4A74
		public void method_18(ENvidiaReflexMode mode)
		{
			bool flag = mode > ENvidiaReflexMode.Off;
			UiElementBlocker[] nvidiaReflexBlockers = this._NVidiaReflexBlockers;
			for (int i = 0; i < nvidiaReflexBlockers.Length; i++)
			{
				nvidiaReflexBlockers[i].SetBlock(flag, "NVidia Reflex is on. Turn it off to change this parameter.");
			}
			if (!flag)
			{
				this.method_19(this._tempSettings.VSync);
			}
		}

		// Token: 0x0600F9DE RID: 63966 RVA: 0x005F68C4 File Offset: 0x005F4AC4
		public void method_19(bool isVSyncOn)
		{
			UiElementBlocker[] vSyncBlockers = this._vSyncBlockers;
			for (int i = 0; i < vSyncBlockers.Length; i++)
			{
				vSyncBlockers[i].SetBlock(isVSyncOn, "VSync is on. Turn it off to change this parameter.");
			}
			if (!isVSyncOn)
			{
				this.method_20(this._tempSettings.DisableGameFramerateLimit);
			}
		}

		// Token: 0x0600F9DF RID: 63967 RVA: 0x005F6910 File Offset: 0x005F4B10
		public void method_20(bool isFrameLimitRemoved)
		{
			UiElementBlocker[] gameFramerateLimitBlockers = this._gameFramerateLimitBlockers;
			for (int i = 0; i < gameFramerateLimitBlockers.Length; i++)
			{
				gameFramerateLimitBlockers[i].SetBlock(isFrameLimitRemoved, "GameFramerateLimitBlockers/Description");
			}
		}

		// Token: 0x0600F9E0 RID: 63968 RVA: 0x005F6940 File Offset: 0x005F4B40
		[Obsolete("Replace this with SettingDropDown")]
		public void method_21(DropDownBox dropdown, GameSetting<int> setting, ReadOnlyCollection<string> labels)
		{
			GraphicsSettingsTab.Class3218 @class = new GraphicsSettingsTab.Class3218();
			@class.labels = labels;
			@class.dropdown = dropdown;
			@class.setting = setting;
			@class.graphicsSettingsTab_0 = this;
			@class.dropdown.Show(new Func<IEnumerable<string>>(@class.method_0), null);
			this.UI.BindState<int>(@class.setting, new Action<int>(@class.method_1));
			this.UI.SubscribeEvent<int>(@class.dropdown.OnValueChanged, new Action<int>(@class.method_2));
			base.RegisterDropDown(@class.dropdown);
		}

		// Token: 0x0600F9E1 RID: 63969 RVA: 0x005F69D4 File Offset: 0x005F4BD4
		[Obsolete("Replace this with SettingSelectSlider")]
		public void method_22<T>(SelectSlider slider, GameSetting<T> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter)
		{
			GraphicsSettingsTab.Class3219<T> @class = new GraphicsSettingsTab.Class3219<T>();
			@class.setting = setting;
			@class.variants = variants;
			@class.graphicsSettingsTab_0 = this;
			@class.slider = slider;
			@class.stringConverter = stringConverter;
			@class.slider.Show(@class.variants.Select(@class.stringConverter).ToArray<string>());
			this.UI.AddDisposable<SelectSlider>(@class.slider);
			this.UI.BindState<T>(@class.setting, new Action<T>(@class.method_1));
			@class.slider.Bind(new Action<int>(@class.method_0));
		}

		// Token: 0x0600F9E2 RID: 63970 RVA: 0x005F6A74 File Offset: 0x005F4C74
		[Obsolete("Replace this with SettingToggle")]
		public void method_23(UpdatableToggle toggle, GameSetting<bool> setting)
		{
			GraphicsSettingsTab.Class3220 @class = new GraphicsSettingsTab.Class3220();
			@class.toggle = toggle;
			@class.setting = setting;
			@class.graphicsSettingsTab_0 = this;
			this.UI.BindState<bool>(@class.setting, new Action<bool>(@class.method_0));
			@class.toggle.Bind(new Action<bool>(@class.method_1));
		}

		// Token: 0x0600F9E3 RID: 63971 RVA: 0x005F6AD0 File Offset: 0x005F4CD0
		[Obsolete("Replace this with SettingDropDown")]
		public void method_24<T>(DropDownBox dropdown, GameSetting<T> setting, bool canSetCustomLabel = true) where T : struct, Enum
		{
			GraphicsSettingsTab.Class3221<T> @class = new GraphicsSettingsTab.Class3221<T>();
			@class.setting = setting;
			@class.canSetCustomLabel = canSetCustomLabel;
			@class.graphicsSettingsTab_0 = this;
			@class.dropdown = dropdown;
			@class.dropdown.Show(new Func<IEnumerable<string>>(GraphicsSettingsTab.Class3217<T>.class3217_0.method_0), null);
			this.UI.BindState<T>(@class.setting, new Action<T>(@class.method_1));
			this.UI.SubscribeEvent<int>(@class.dropdown.OnValueChanged, new Action<int>(@class.method_0));
			base.RegisterDropDown(@class.dropdown);
		}

		// Token: 0x0600F9E4 RID: 63972 RVA: 0x002209BF File Offset: 0x0021EBBF
		public void method_25()
		{
			if (GClass2340.InRaid && ItemUiContext.Instance != null)
			{
				ItemUiContext.Instance.ShowMessageWindow("VolumetricLight setting will be fully applied after the raid restarts".Localized(null), null, null, null, 0f, true, TextAlignmentOptions.Center);
			}
		}

		// Token: 0x0600F9E5 RID: 63973 RVA: 0x002209F9 File Offset: 0x0021EBF9
		public void method_26()
		{
			if (GClass2340.InRaid && ItemUiContext.Instance != null)
			{
				ItemUiContext.Instance.ShowMessageWindow("DLSS Preset setting will be fully applied after the raid restarts".Localized(null), null, null, null, 0f, true, TextAlignmentOptions.Center);
			}
		}

		// Token: 0x0600F9E6 RID: 63974 RVA: 0x00220A33 File Offset: 0x0021EC33
		public static void smethod_0()
		{
			if (GClass2340.InRaid && ItemUiContext.Instance != null)
			{
				ItemUiContext.Instance.ShowMessageWindow("HighQualityColor setting will be fully applied after the raid restarts".Localized(null), null, null, null, 0f, true, TextAlignmentOptions.Center);
			}
		}

		// Token: 0x0600F9E7 RID: 63975 RVA: 0x005F6B78 File Offset: 0x005F4D78
		public void method_27()
		{
			if (!this.bool_0 && !(ItemUiContext.Instance == null))
			{
				ItemUiContext.Instance.ShowMessageWindow("Texture quality settings will be applied after restart.".Localized(null), null, null, null, 0f, true, TextAlignmentOptions.Center);
				this.bool_0 = true;
				return;
			}
		}

		// Token: 0x0600F9E8 RID: 63976 RVA: 0x005F6BC8 File Offset: 0x005F4DC8
		public void method_28(SettingDropDown dlssControl)
		{
			GraphicsSettingsTab.Class3222 @class = new GraphicsSettingsTab.Class3222();
			@class.graphicsSettingsTab_0 = this;
			@class.dlssControl = dlssControl;
			if (!DLSSWrapper.IsDLSSSupported())
			{
				@class.dlssControl.Blocker.StartBlock("Settings/Graphics/DLSSNotSupported");
				return;
			}
			this.UI.SubscribeState<ESamplingMode>(this._tempSettings.SuperSampling, new Action<ESamplingMode>(@class.method_0));
			this.UI.BindState<EFSR2Mode>(this._tempSettings.FSR2Mode, new Action<EFSR2Mode>(@class.method_1));
			this.UI.BindState<EFSR3Mode>(this._tempSettings.FSR3Mode, new Action<EFSR3Mode>(@class.method_2));
		}

		// Token: 0x0600F9E9 RID: 63977 RVA: 0x005F6C6C File Offset: 0x005F4E6C
		public void method_29(SettingDropDown fsr2Control)
		{
			GraphicsSettingsTab.Class3223 @class = new GraphicsSettingsTab.Class3223();
			@class.graphicsSettingsTab_0 = this;
			@class.fsr2Control = fsr2Control;
			this.UI.SubscribeState<ESamplingMode>(this._tempSettings.SuperSampling, new Action<ESamplingMode>(@class.method_0));
			this.UI.SubscribeState<EDLSSMode>(this._tempSettings.DLSSMode, new Action<EDLSSMode>(@class.method_1));
			this.UI.SubscribeState<EFSR3Mode>(this._tempSettings.FSR3Mode, new Action<EFSR3Mode>(@class.method_2));
			this.UI.BindState<GStruct293>(this._tempSettings.DisplaySettings, new Action<GStruct293>(@class.method_3));
		}

		// Token: 0x0600F9EA RID: 63978 RVA: 0x005F6D18 File Offset: 0x005F4F18
		public void method_30(SettingDropDown fsr3Control)
		{
			GraphicsSettingsTab.Class3224 @class = new GraphicsSettingsTab.Class3224();
			@class.graphicsSettingsTab_0 = this;
			@class.fsr3Control = fsr3Control;
			this.UI.SubscribeState<ESamplingMode>(this._tempSettings.SuperSampling, new Action<ESamplingMode>(@class.method_0));
			this.UI.SubscribeState<EDLSSMode>(this._tempSettings.DLSSMode, new Action<EDLSSMode>(@class.method_1));
			this.UI.SubscribeState<EFSR2Mode>(this._tempSettings.FSR2Mode, new Action<EFSR2Mode>(@class.method_2));
			this.UI.BindState<GStruct293>(this._tempSettings.DisplaySettings, new Action<GStruct293>(@class.method_3));
		}

		// Token: 0x0600F9EB RID: 63979 RVA: 0x005F6DC4 File Offset: 0x005F4FC4
		public void method_31()
		{
			this.UI.SubscribeState<EDLSSMode>(this._tempSettings.DLSSMode, new Action<EDLSSMode>(this.method_35));
			this.UI.BindState<EFSR2Mode>(this._tempSettings.FSR2Mode, new Action<EFSR2Mode>(this.method_36));
			this.UI.BindState<EFSR3Mode>(this._tempSettings.FSR3Mode, new Action<EFSR3Mode>(this.method_37));
		}

		// Token: 0x0600F9EE RID: 63982 RVA: 0x00220A75 File Offset: 0x0021EC75
		[CompilerGenerated]
		public void method_32(int index)
		{
			this._tempSettings.GraphicsQuality.Value = new int?(GClass2394.GetQualityFromIndex(index));
		}

		// Token: 0x0600F9EF RID: 63983 RVA: 0x00220A92 File Offset: 0x0021EC92
		[CompilerGenerated]
		public void method_33(int _)
		{
			this.method_27();
			this.UpdateRecommendedVRAMLabel();
		}

		// Token: 0x0600F9F0 RID: 63984 RVA: 0x00220AA0 File Offset: 0x0021ECA0
		[CompilerGenerated]
		public void method_34(int _)
		{
			this.UpdateRecommendedVRAMLabel();
		}

		// Token: 0x0600F9F1 RID: 63985 RVA: 0x00220AA8 File Offset: 0x0021ECA8
		[CompilerGenerated]
		public void method_35(EDLSSMode _)
		{
			this.method_38();
		}

		// Token: 0x0600F9F2 RID: 63986 RVA: 0x00220AB0 File Offset: 0x0021ECB0
		[CompilerGenerated]
		public void method_36(EFSR2Mode _)
		{
			this.method_38();
		}

		// Token: 0x0600F9F3 RID: 63987 RVA: 0x00220AB8 File Offset: 0x0021ECB8
		[CompilerGenerated]
		public void method_37(EFSR3Mode _)
		{
			this.method_38();
		}

		// Token: 0x0600F9F4 RID: 63988 RVA: 0x005F6F7C File Offset: 0x005F517C
		[CompilerGenerated]
		public void method_38()
		{
			string text = string.Empty;
			if (this._tempSettings.DLSSEnabled)
			{
				text = "Settings/Graphics/DLSSLockThis";
			}
			else if (this._tempSettings.FSR2Enabled)
			{
				text = "Settings/Graphics/FSR2LockThis";
			}
			else if (this._tempSettings.FSR3Enabled)
			{
				text = "Settings/Graphics/FSR3LockThis";
			}
			bool block = !string.IsNullOrEmpty(text);
			this._superSamplingBlocker.SetBlock(block, text);
			this._antiAliasingBlocker.SetBlock(block, text);
		}

		// Token: 0x0400BF84 RID: 49028
		private const string string_1 = "Settings/Graphics/Ultra";

		// Token: 0x0400BF85 RID: 49029
		private const string string_2 = "Settings/Graphics/High";

		// Token: 0x0400BF86 RID: 49030
		private const string string_3 = "Settings/Graphics/Medium";

		// Token: 0x0400BF87 RID: 49031
		private const string string_4 = "Settings/Graphics/Low";

		// Token: 0x0400BF88 RID: 49032
		private const string string_5 = "Settings/Graphics/VeryLow";

		// Token: 0x0400BF89 RID: 49033
		private const string string_6 = "Settings/Graphics/Only1xSamplingAllowed";

		// Token: 0x0400BF8A RID: 49034
		private const string string_7 = "Settings/Graphics/OnlyTaaAllowed";

		// Token: 0x0400BF8B RID: 49035
		private const string string_8 = "Settings/Graphics/DLSSLockThis";

		// Token: 0x0400BF8C RID: 49036
		private const string string_9 = "Settings/Graphics/FSRLockThis";

		// Token: 0x0400BF8D RID: 49037
		private const string string_10 = "Settings/Graphics/FSRTooLowResolution";

		// Token: 0x0400BF8E RID: 49038
		private const string string_11 = "Settings/Graphics/FSR2LockThis";

		// Token: 0x0400BF8F RID: 49039
		private const string string_12 = "Settings/Graphics/FSR3LockThis";

		// Token: 0x0400BF90 RID: 49040
		private const long long_0 = 2071680L;

		// Token: 0x0400BF91 RID: 49041
		public static readonly string[] GraphicsQualityPresets = new string[]
		{
			"Settings/Graphics/VeryLow",
			"Settings/Graphics/Low",
			"Settings/Graphics/Medium",
			"Settings/Graphics/High",
			"Settings/Graphics/Ultra"
		};

		// Token: 0x0400BF92 RID: 49042
		private static readonly ReadOnlyCollection<float> readOnlyCollection_0 = Array.AsReadOnly<float>(new float[]
		{
			400f,
			1000f,
			1500f,
			2000f,
			2500f,
			3000f
		});

		// Token: 0x0400BF93 RID: 49043
		private static readonly ReadOnlyCollection<int> readOnlyCollection_1 = Array.AsReadOnly<int>(new int[]
		{
			16,
			32,
			48,
			64
		});

		// Token: 0x0400BF94 RID: 49044
		private static readonly ReadOnlyCollection<int> readOnlyCollection_2 = Array.AsReadOnly<int>(new int[]
		{
			256,
			512,
			768,
			1024
		});

		// Token: 0x0400BF95 RID: 49045
		private static readonly ReadOnlyCollection<float> readOnlyCollection_3 = Array.AsReadOnly<float>(new float[]
		{
			2f,
			2.5f,
			3f,
			3.5f,
			4f
		});

		// Token: 0x0400BF96 RID: 49046
		private static readonly ReadOnlyCollection<FullScreenMode> readOnlyCollection_4 = Array.AsReadOnly<FullScreenMode>(new FullScreenMode[]
		{
			FullScreenMode.ExclusiveFullScreen,
			FullScreenMode.FullScreenWindow,
			FullScreenMode.Windowed
		});

		// Token: 0x0400BF97 RID: 49047
		private static readonly ReadOnlyCollection<string> readOnlyCollection_5 = Array.AsReadOnly<string>(new string[]
		{
			"ExclusiveFullScreen",
			"FullScreenWindow",
			"Windowed"
		});

		// Token: 0x0400BF98 RID: 49048
		private static readonly ReadOnlyCollection<string> readOnlyCollection_6 = Array.AsReadOnly<string>(new string[]
		{
			"Settings/Graphics/Low",
			"Settings/Graphics/Medium",
			"Settings/Graphics/High"
		});

		// Token: 0x0400BF99 RID: 49049
		private static readonly ReadOnlyCollection<string> readOnlyCollection_7 = Array.AsReadOnly<string>(new string[]
		{
			"Settings/Graphics/Low",
			"Settings/Graphics/Medium",
			"Settings/Graphics/High",
			"Settings/Graphics/Ultra"
		});

		// Token: 0x0400BF9A RID: 49050
		[SerializeField]
		private DropDownBox _resolutionBox;

		// Token: 0x0400BF9B RID: 49051
		[SerializeField]
		private UpdatableToggle _multimonitorSupport;

		// Token: 0x0400BF9C RID: 49052
		[SerializeField]
		private DropDownBox _aspectRatio;

		// Token: 0x0400BF9D RID: 49053
		[SerializeField]
		private UpdatableToggle _vSync;

		// Token: 0x0400BF9E RID: 49054
		[SerializeField]
		private DropDownBox _fullscreenDropdown;

		// Token: 0x0400BF9F RID: 49055
		[SerializeField]
		private DropDownBox _displaysDropdown;

		// Token: 0x0400BFA0 RID: 49056
		[SerializeField]
		protected SelectSlider _graphicsQuality;

		// Token: 0x0400BFA1 RID: 49057
		[SerializeField]
		private DropDownBox _textureQuality;

		// Token: 0x0400BFA2 RID: 49058
		[SerializeField]
		private DropDownBox _shadowsQuality;

		// Token: 0x0400BFA3 RID: 49059
		[SerializeField]
		[Space]
		private DropDownBox _superSampling;

		// Token: 0x0400BFA4 RID: 49060
		[SerializeField]
		private UiElementBlocker _superSamplingBlocker;

		// Token: 0x0400BFA5 RID: 49061
		[SerializeField]
		[Space]
		private SelectSlider _objectLodQuality;

		// Token: 0x0400BFA6 RID: 49062
		[SerializeField]
		private SelectSlider _overallVisibility;

		// Token: 0x0400BFA7 RID: 49063
		[SerializeField]
		private SelectSlider _mipStreamingBuffersSize;

		// Token: 0x0400BFA8 RID: 49064
		[SerializeField]
		private SelectSlider _mipStreamingDiskUsageIntensity;

		// Token: 0x0400BFA9 RID: 49065
		[SerializeField]
		private DropDownBox _ssao;

		// Token: 0x0400BFAA RID: 49066
		[SerializeField]
		private NumberSlider _sharpen;

		// Token: 0x0400BFAB RID: 49067
		[SerializeField]
		private DropDownBox _screenSpaceReflections;

		// Token: 0x0400BFAC RID: 49068
		[SerializeField]
		private DropDownBox _anisotropicFiltering;

		// Token: 0x0400BFAD RID: 49069
		[SerializeField]
		[Space]
		private DropDownBox _antiAliasing;

		// Token: 0x0400BFAE RID: 49070
		[SerializeField]
		private UiElementBlocker _antiAliasingBlocker;

		// Token: 0x0400BFAF RID: 49071
		[SerializeField]
		[Space]
		private DropDownBox _nvidiaReflexTypeDropdown;

		// Token: 0x0400BFB0 RID: 49072
		[SerializeField]
		private UiElementBlocker[] _vSyncBlockers;

		// Token: 0x0400BFB1 RID: 49073
		[SerializeField]
		private UiElementBlocker[] _gameFramerateLimitBlockers;

		// Token: 0x0400BFB2 RID: 49074
		[SerializeField]
		private UiElementBlocker[] _inRaidBlockers;

		// Token: 0x0400BFB3 RID: 49075
		[SerializeField]
		private UiElementBlocker[] _NVidiaReflexBlockers;

		// Token: 0x0400BFB4 RID: 49076
		[SerializeField]
		private UiElementBlocker[] _reflexNotAvailableBlockers;

		// Token: 0x0400BFB5 RID: 49077
		[SerializeField]
		private UiElementBlocker[] _mipStreamingParametersBlockers;

		// Token: 0x0400BFB6 RID: 49078
		[SerializeField]
		private NumberSlider _lobbyFramerate;

		// Token: 0x0400BFB7 RID: 49079
		[SerializeField]
		private NumberSlider _gameFramerate;

		// Token: 0x0400BFB8 RID: 49080
		[SerializeField]
		private UpdatableToggle _raidFpsLimit;

		// Token: 0x0400BFB9 RID: 49081
		[SerializeField]
		private UpdatableToggle _bloom;

		// Token: 0x0400BFBA RID: 49082
		[SerializeField]
		private UpdatableToggle _zBlur;

		// Token: 0x0400BFBB RID: 49083
		[SerializeField]
		private UpdatableToggle _highQualityColor;

		// Token: 0x0400BFBC RID: 49084
		[SerializeField]
		private UpdatableToggle _chromaticAberrations;

		// Token: 0x0400BFBD RID: 49085
		[SerializeField]
		private UpdatableToggle _noise;

		// Token: 0x0400BFBE RID: 49086
		[SerializeField]
		private UpdatableToggle _grassShadow;

		// Token: 0x0400BFBF RID: 49087
		[SerializeField]
		private UpdatableToggle _highQualityFog;

		// Token: 0x0400BFC0 RID: 49088
		[SerializeField]
		private UpdatableToggle _mipStreaming;

		// Token: 0x0400BFC1 RID: 49089
		[SerializeField]
		private UpdatableToggle _sdTarkovStreets;

		// Token: 0x0400BFC2 RID: 49090
		[SerializeField]
		private UpdatableToggle _volumetricLight;

		// Token: 0x0400BFC3 RID: 49091
		[SerializeField]
		[Space]
		private Transform _otherSettingsContainer;

		// Token: 0x0400BFC4 RID: 49092
		[SerializeField]
		private SettingDropDown _dropDownPrefab;

		// Token: 0x0400BFC5 RID: 49093
		[SerializeField]
		private ScrollRect _settingsScroll;

		// Token: 0x0400BFC6 RID: 49094
		[SerializeField]
		private TextMeshProUGUI _recommendedVRAMValueText;

		// Token: 0x0400BFC7 RID: 49095
		private VRamUsageWrapper vramUsageWrapper_0;

		// Token: 0x0400BFC8 RID: 49096
		protected GraphicsSettingsClass _tempSettings;

		// Token: 0x0400BFC9 RID: 49097
		private GraphicsSettingsClass graphicsSettingsClass;

		// Token: 0x0400BFCA RID: 49098
		private bool bool_0;

		// Token: 0x0400BFCB RID: 49099
		private List<byte> list_2;

		// Token: 0x0400BFCC RID: 49100
		private ReadOnlyCollection<byte> readOnlyCollection_8;

		// Token: 0x0400BFCD RID: 49101
		private List<EftResolution> list_3;

		// Token: 0x0400BFCE RID: 49102
		private ReadOnlyCollection<EftResolution> readOnlyCollection_9;

		// Token: 0x0400BFCF RID: 49103
		private List<AspectRatio> list_4;

		// Token: 0x0400BFD0 RID: 49104
		private ReadOnlyCollection<AspectRatio> readOnlyCollection_10;

		// Token: 0x020036B3 RID: 14003
		[CompilerGenerated]
		[Serializable]
		public class Class3216
		{
			// Token: 0x0601521C RID: 86556 RVA: 0x0025D968 File Offset: 0x0025BB68
			public string method_0(float x)
			{
				return x.ToString("0.#");
			}

			// Token: 0x0601521D RID: 86557 RVA: 0x0025D976 File Offset: 0x0025BB76
			public string method_1(float x)
			{
				return x.ToString("0.#");
			}

			// Token: 0x0601521E RID: 86558 RVA: 0x0025D984 File Offset: 0x0025BB84
			public string method_2(int x)
			{
				return x.ToString("0.#");
			}

			// Token: 0x0601521F RID: 86559 RVA: 0x0025D992 File Offset: 0x0025BB92
			public string method_3(int x)
			{
				return x.ToString("0.#");
			}

			// Token: 0x06015220 RID: 86560 RVA: 0x0025D9A0 File Offset: 0x0025BBA0
			public void method_4(bool _)
			{
				GraphicsSettingsTab.smethod_0();
			}

			// Token: 0x06015221 RID: 86561 RVA: 0x0025D9A7 File Offset: 0x0025BBA7
			public byte method_5(GStruct293 settings)
			{
				return settings.Display;
			}

			// Token: 0x06015222 RID: 86562 RVA: 0x0025D9AF File Offset: 0x0025BBAF
			public AspectRatio method_6(GStruct293 settings)
			{
				return settings.AspectRatio;
			}

			// Token: 0x06015223 RID: 86563 RVA: 0x0025D9B7 File Offset: 0x0025BBB7
			public EftResolution method_7(GStruct293 settings)
			{
				return settings.Resolution;
			}

			// Token: 0x06015224 RID: 86564 RVA: 0x0025D9BF File Offset: 0x0025BBBF
			public FullScreenMode method_8(GStruct293 settings)
			{
				return settings.FullScreenMode;
			}

			// Token: 0x06015225 RID: 86565 RVA: 0x0070CA5C File Offset: 0x0070AC5C
			public string method_9(byte index)
			{
				DisplayInfo displayInfo;
				if (!Class1826.smethod_16(index, out displayInfo))
				{
					return string.Empty;
				}
				return displayInfo.name;
			}

			// Token: 0x06015226 RID: 86566 RVA: 0x0025D9C7 File Offset: 0x0025BBC7
			public string method_10(AspectRatio x)
			{
				return x.ToString();
			}

			// Token: 0x06015227 RID: 86567 RVA: 0x0025D9D6 File Offset: 0x0025BBD6
			public string method_11(EftResolution x)
			{
				return x.ToString();
			}

			// Token: 0x06015228 RID: 86568 RVA: 0x0025D9E5 File Offset: 0x0025BBE5
			public string method_12(FullScreenMode mode)
			{
				return GraphicsSettingsTab.readOnlyCollection_5[GraphicsSettingsTab.readOnlyCollection_4.IndexOf(mode)].Localized(null);
			}

			// Token: 0x06015229 RID: 86569 RVA: 0x0025DA02 File Offset: 0x0025BC02
			public void method_13()
			{
				Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
			}

			// Token: 0x0601522A RID: 86570 RVA: 0x0025DA18 File Offset: 0x0025BC18
			public string[] method_14()
			{
				return GraphicsSettingsTab.GraphicsQualityPresets.Localized(EStringCase.None);
			}

			// Token: 0x04011E2C RID: 73260
			public static readonly GraphicsSettingsTab.Class3216 class3216_0 = new GraphicsSettingsTab.Class3216();

			// Token: 0x04011E2D RID: 73261
			public static Func<float, string> func_0;

			// Token: 0x04011E2E RID: 73262
			public static Func<float, string> func_1;

			// Token: 0x04011E2F RID: 73263
			public static Func<int, string> func_2;

			// Token: 0x04011E30 RID: 73264
			public static Func<int, string> func_3;

			// Token: 0x04011E31 RID: 73265
			public static Action<bool> action_0;

			// Token: 0x04011E32 RID: 73266
			public static Func<GStruct293, byte> func_4;

			// Token: 0x04011E33 RID: 73267
			public static Func<GStruct293, AspectRatio> func_5;

			// Token: 0x04011E34 RID: 73268
			public static Func<GStruct293, EftResolution> func_6;

			// Token: 0x04011E35 RID: 73269
			public static Func<GStruct293, FullScreenMode> func_7;

			// Token: 0x04011E36 RID: 73270
			public static Func<byte, string> func_8;

			// Token: 0x04011E37 RID: 73271
			public static Func<AspectRatio, string> func_9;

			// Token: 0x04011E38 RID: 73272
			public static Func<EftResolution, string> func_10;

			// Token: 0x04011E39 RID: 73273
			public static Func<FullScreenMode, string> func_11;

			// Token: 0x04011E3A RID: 73274
			public static Action action_1;

			// Token: 0x04011E3B RID: 73275
			public static Func<string[]> func_12;
		}

		// Token: 0x020036B4 RID: 14004
		[CompilerGenerated]
		[Serializable]
		public class Class3217<T> where T : struct, Enum
		{
			// Token: 0x0601522D RID: 86573 RVA: 0x0025DA39 File Offset: 0x0025BC39
			public IEnumerable<string> method_0()
			{
				return GClass866<T>.GetLocalizedNames();
			}

			// Token: 0x04011E3C RID: 73276
			public static readonly GraphicsSettingsTab.Class3217<T> class3217_0 = new GraphicsSettingsTab.Class3217<T>();

			// Token: 0x04011E3D RID: 73277
			public static Func<IEnumerable<string>> func_0;
		}

		// Token: 0x020036B5 RID: 14005
		[CompilerGenerated]
		public class Class3218
		{
			// Token: 0x0601522F RID: 86575 RVA: 0x0025DA48 File Offset: 0x0025BC48
			public IEnumerable<string> method_0()
			{
				return this.labels.Localized(EStringCase.None);
			}

			// Token: 0x06015230 RID: 86576 RVA: 0x0070CA80 File Offset: 0x0070AC80
			public void method_1(int x)
			{
				this.dropdown.UpdateValue(Mathf.Clamp(x, 0, this.labels.Count), false, null, null);
			}

			// Token: 0x06015231 RID: 86577 RVA: 0x0025DA56 File Offset: 0x0025BC56
			public void method_2(int index)
			{
				this.setting.Value = index;
				this.graphicsSettingsTab_0.method_17();
			}

			// Token: 0x04011E3E RID: 73278
			public ReadOnlyCollection<string> labels;

			// Token: 0x04011E3F RID: 73279
			public DropDownBox dropdown;

			// Token: 0x04011E40 RID: 73280
			public GameSetting<int> setting;

			// Token: 0x04011E41 RID: 73281
			public GraphicsSettingsTab graphicsSettingsTab_0;
		}

		// Token: 0x020036B6 RID: 14006
		[CompilerGenerated]
		public class Class3219<T>
		{
			// Token: 0x06015233 RID: 86579 RVA: 0x0025DA77 File Offset: 0x0025BC77
			public void method_0(int index)
			{
				this.setting.Value = this.variants[index];
				this.graphicsSettingsTab_0.method_17();
			}

			// Token: 0x06015234 RID: 86580 RVA: 0x0025DA9B File Offset: 0x0025BC9B
			public void method_1(T newValue)
			{
				if (SettingSelectSlider.UpdateSliderValue<T>(this.slider, newValue, this.variants))
				{
					this.slider.method_1(this.stringConverter(newValue));
				}
			}

			// Token: 0x04011E42 RID: 73282
			public GameSetting<T> setting;

			// Token: 0x04011E43 RID: 73283
			public ReadOnlyCollection<T> variants;

			// Token: 0x04011E44 RID: 73284
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E45 RID: 73285
			public SelectSlider slider;

			// Token: 0x04011E46 RID: 73286
			public Func<T, string> stringConverter;
		}

		// Token: 0x020036B7 RID: 14007
		[CompilerGenerated]
		public class Class3220
		{
			// Token: 0x06015236 RID: 86582 RVA: 0x0070CAC0 File Offset: 0x0070ACC0
			public void method_0(bool x)
			{
				this.toggle.UpdateValue(x, false, null, null);
			}

			// Token: 0x06015237 RID: 86583 RVA: 0x0025DAD0 File Offset: 0x0025BCD0
			public void method_1(bool arg)
			{
				this.setting.Value = arg;
				this.graphicsSettingsTab_0.method_17();
			}

			// Token: 0x04011E47 RID: 73287
			public UpdatableToggle toggle;

			// Token: 0x04011E48 RID: 73288
			public GameSetting<bool> setting;

			// Token: 0x04011E49 RID: 73289
			public GraphicsSettingsTab graphicsSettingsTab_0;
		}

		// Token: 0x020036B8 RID: 14008
		[CompilerGenerated]
		public class Class3221<T> where T : struct, Enum
		{
			// Token: 0x06015239 RID: 86585 RVA: 0x0025DAF1 File Offset: 0x0025BCF1
			public void method_0(int index)
			{
				this.setting.Value = GClass866<T>.Values[index];
				if (this.canSetCustomLabel)
				{
					this.graphicsSettingsTab_0.method_17();
				}
			}

			// Token: 0x0601523A RID: 86586 RVA: 0x0070CAEC File Offset: 0x0070ACEC
			public void method_1(T newValue)
			{
				this.dropdown.UpdateValue(GClass866<T>.IndexOf(this.setting), false, null, null);
			}

			// Token: 0x04011E4A RID: 73290
			public GameSetting<T> setting;

			// Token: 0x04011E4B RID: 73291
			public bool canSetCustomLabel;

			// Token: 0x04011E4C RID: 73292
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E4D RID: 73293
			public DropDownBox dropdown;
		}

		// Token: 0x020036B9 RID: 14009
		[CompilerGenerated]
		public class Class3222
		{
			// Token: 0x0601523C RID: 86588 RVA: 0x0025DB24 File Offset: 0x0025BD24
			public void method_0(ESamplingMode _)
			{
				this.method_3();
			}

			// Token: 0x0601523D RID: 86589 RVA: 0x0025DB2C File Offset: 0x0025BD2C
			public void method_1(EFSR2Mode _)
			{
				this.method_3();
			}

			// Token: 0x0601523E RID: 86590 RVA: 0x0025DB34 File Offset: 0x0025BD34
			public void method_2(EFSR3Mode _)
			{
				this.method_3();
			}

			// Token: 0x0601523F RID: 86591 RVA: 0x0070CB28 File Offset: 0x0070AD28
			public void method_3()
			{
				if (this.graphicsSettingsTab_0._tempSettings.FSR2Enabled)
				{
					this.dlssControl.Blocker.StartBlock("Settings/Graphics/FSR2LockThis");
					return;
				}
				if (this.graphicsSettingsTab_0._tempSettings.FSR3Enabled)
				{
					this.dlssControl.Blocker.StartBlock("Settings/Graphics/FSR3LockThis");
					return;
				}
				this.dlssControl.Blocker.SetBlock(!GraphicsSettingsClass.Is1XSampling(this.graphicsSettingsTab_0._tempSettings.SuperSampling), "Settings/Graphics/Only1xSamplingAllowed");
			}

			// Token: 0x04011E4E RID: 73294
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E4F RID: 73295
			public SettingDropDown dlssControl;
		}

		// Token: 0x020036BA RID: 14010
		[CompilerGenerated]
		public class Class3223
		{
			// Token: 0x06015241 RID: 86593 RVA: 0x0025DB44 File Offset: 0x0025BD44
			public void method_0(ESamplingMode _)
			{
				this.method_4();
			}

			// Token: 0x06015242 RID: 86594 RVA: 0x0025DB4C File Offset: 0x0025BD4C
			public void method_1(EDLSSMode _)
			{
				this.method_4();
			}

			// Token: 0x06015243 RID: 86595 RVA: 0x0025DB54 File Offset: 0x0025BD54
			public void method_2(EFSR3Mode _)
			{
				this.method_4();
			}

			// Token: 0x06015244 RID: 86596 RVA: 0x0025DB5C File Offset: 0x0025BD5C
			public void method_3(GStruct293 _)
			{
				this.method_4();
			}

			// Token: 0x06015245 RID: 86597 RVA: 0x0070CBB8 File Offset: 0x0070ADB8
			public void method_4()
			{
				if (this.graphicsSettingsTab_0._tempSettings.DLSSEnabled)
				{
					this.fsr2Control.Blocker.StartBlock("Settings/Graphics/DLSSLockThis");
					return;
				}
				if (this.graphicsSettingsTab_0._tempSettings.FSR3Enabled)
				{
					this.fsr2Control.Blocker.StartBlock("Settings/Graphics/FSR3LockThis");
					return;
				}
				this.fsr2Control.Blocker.SetBlock(!GraphicsSettingsClass.Is1XSampling(this.graphicsSettingsTab_0._tempSettings.SuperSampling), "Settings/Graphics/Only1xSamplingAllowed");
			}

			// Token: 0x04011E50 RID: 73296
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E51 RID: 73297
			public SettingDropDown fsr2Control;
		}

		// Token: 0x020036BB RID: 14011
		[CompilerGenerated]
		public class Class3224
		{
			// Token: 0x06015247 RID: 86599 RVA: 0x0025DB6C File Offset: 0x0025BD6C
			public void method_0(ESamplingMode _)
			{
				this.method_4();
			}

			// Token: 0x06015248 RID: 86600 RVA: 0x0025DB74 File Offset: 0x0025BD74
			public void method_1(EDLSSMode _)
			{
				this.method_4();
			}

			// Token: 0x06015249 RID: 86601 RVA: 0x0025DB7C File Offset: 0x0025BD7C
			public void method_2(EFSR2Mode _)
			{
				this.method_4();
			}

			// Token: 0x0601524A RID: 86602 RVA: 0x0025DB84 File Offset: 0x0025BD84
			public void method_3(GStruct293 _)
			{
				this.method_4();
			}

			// Token: 0x0601524B RID: 86603 RVA: 0x0070CC48 File Offset: 0x0070AE48
			public void method_4()
			{
				if (this.graphicsSettingsTab_0._tempSettings.DLSSEnabled)
				{
					this.fsr3Control.Blocker.StartBlock("Settings/Graphics/DLSSLockThis");
					return;
				}
				if (this.graphicsSettingsTab_0._tempSettings.FSR2Enabled)
				{
					this.fsr3Control.Blocker.StartBlock("Settings/Graphics/FSR2LockThis");
					return;
				}
				this.fsr3Control.Blocker.SetBlock(!GraphicsSettingsClass.Is1XSampling(this.graphicsSettingsTab_0._tempSettings.SuperSampling), "Settings/Graphics/Only1xSamplingAllowed");
			}

			// Token: 0x04011E52 RID: 73298
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E53 RID: 73299
			public SettingDropDown fsr3Control;
		}

		// Token: 0x020036BC RID: 14012
		[CompilerGenerated]
		public class Class3225
		{
			// Token: 0x0601524D RID: 86605 RVA: 0x0025DB94 File Offset: 0x0025BD94
			public void method_0(CloudsMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601524E RID: 86606 RVA: 0x0025DBA1 File Offset: 0x0025BDA1
			public void method_1(float _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601524F RID: 86607 RVA: 0x0025DBAE File Offset: 0x0025BDAE
			public void method_2(float _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015250 RID: 86608 RVA: 0x0025DBBB File Offset: 0x0025BDBB
			public void method_3(float _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015251 RID: 86609 RVA: 0x0025DBC8 File Offset: 0x0025BDC8
			public void method_4(int _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015252 RID: 86610 RVA: 0x0025DBD5 File Offset: 0x0025BDD5
			public void method_5(int _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015253 RID: 86611 RVA: 0x0025DBE2 File Offset: 0x0025BDE2
			public void method_6(ESSAOMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015254 RID: 86612 RVA: 0x0025DBEF File Offset: 0x0025BDEF
			public void method_7(ESSRMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015255 RID: 86613 RVA: 0x0025DBFC File Offset: 0x0025BDFC
			public void method_8(AnisotropicFiltering _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015256 RID: 86614 RVA: 0x0025DC09 File Offset: 0x0025BE09
			public void method_9(ESamplingMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015257 RID: 86615 RVA: 0x0025DC16 File Offset: 0x0025BE16
			public void method_10(EAntialiasingMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015258 RID: 86616 RVA: 0x0025DC23 File Offset: 0x0025BE23
			public void method_11(bool _)
			{
				this.graphicsSettingsTab_0.method_25();
			}

			// Token: 0x06015259 RID: 86617 RVA: 0x0025DC30 File Offset: 0x0025BE30
			public void method_12(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601525A RID: 86618 RVA: 0x0025DC3D File Offset: 0x0025BE3D
			public void method_13(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601525B RID: 86619 RVA: 0x0025DC4A File Offset: 0x0025BE4A
			public void method_14(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601525C RID: 86620 RVA: 0x0025DC57 File Offset: 0x0025BE57
			public void method_15(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601525D RID: 86621 RVA: 0x0025DC64 File Offset: 0x0025BE64
			public void method_16(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x0601525E RID: 86622 RVA: 0x0025DC71 File Offset: 0x0025BE71
			public void method_17(bool _)
			{
				this.graphicsSettingsTab_0.method_27();
			}

			// Token: 0x0601525F RID: 86623 RVA: 0x0025DC7E File Offset: 0x0025BE7E
			public void method_18(bool _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015260 RID: 86624 RVA: 0x0025DC8B File Offset: 0x0025BE8B
			public void method_19(bool _)
			{
				this.graphicsSettingsTab_0.method_13();
			}

			// Token: 0x06015261 RID: 86625 RVA: 0x0025DC98 File Offset: 0x0025BE98
			public void method_20(EDLSSMode _)
			{
				this.dlssPreset.Blocker.SetBlock(!this.graphicsSettingsTab_0._tempSettings.DLSSEnabled, null);
			}

			// Token: 0x06015262 RID: 86626 RVA: 0x0025DCBE File Offset: 0x0025BEBE
			public void method_21(EDLSSMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015263 RID: 86627 RVA: 0x0025DCCB File Offset: 0x0025BECB
			public void method_22(EFSR2Mode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015264 RID: 86628 RVA: 0x0025DCD8 File Offset: 0x0025BED8
			public void method_23(EFSR3Mode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015265 RID: 86629 RVA: 0x0025DCE5 File Offset: 0x0025BEE5
			public void method_24(ESamplingMode _)
			{
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x04011E54 RID: 73300
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E55 RID: 73301
			public SettingDropDown dlssPreset;
		}

		// Token: 0x020036BD RID: 14013
		[CompilerGenerated]
		public class Class3226
		{
			// Token: 0x06015267 RID: 86631 RVA: 0x0025DCFA File Offset: 0x0025BEFA
			public void method_0(GStruct293 displaySettings)
			{
				this.graphicsSettingsTab_0._tempSettings.DisplaySettings.Value = displaySettings;
				this.graphicsSettingsTab_0.UpdateRecommendedVRAMLabel();
			}

			// Token: 0x06015268 RID: 86632 RVA: 0x0025DD1D File Offset: 0x0025BF1D
			public void method_1(GStruct293 settings)
			{
				this.method_2();
			}

			// Token: 0x06015269 RID: 86633 RVA: 0x0070CCD8 File Offset: 0x0070AED8
			public void method_2()
			{
				this.unsubs.Dispose();
				this.graphicsSettingsTab_0.method_2();
				CompositeDisposableClass disposable = SettingDropDown.BindTwoWaySettingDropDown<byte>(this.graphicsSettingsTab_0._displaysDropdown, this.displayProxy, this.graphicsSettingsTab_0.readOnlyCollection_8, new Func<byte, string>(GraphicsSettingsTab.Class3216.class3216_0.method_9));
				this.unsubs.AddDisposable<CompositeDisposableClass>(disposable);
				disposable = SettingDropDown.BindTwoWaySettingDropDown<AspectRatio>(this.graphicsSettingsTab_0._aspectRatio, this.aspectRatioProxy, this.graphicsSettingsTab_0.readOnlyCollection_10, new Func<AspectRatio, string>(GraphicsSettingsTab.Class3216.class3216_0.method_10));
				this.unsubs.AddDisposable<CompositeDisposableClass>(disposable);
				disposable = SettingDropDown.BindTwoWaySettingDropDown<EftResolution>(this.graphicsSettingsTab_0._resolutionBox, this.resolutionProxy, this.graphicsSettingsTab_0.readOnlyCollection_9, new Func<EftResolution, string>(GraphicsSettingsTab.Class3216.class3216_0.method_11));
				this.unsubs.AddDisposable<CompositeDisposableClass>(disposable);
				disposable = SettingDropDown.BindTwoWaySettingDropDown<FullScreenMode>(this.graphicsSettingsTab_0._fullscreenDropdown, this.fullScreenProxy, GraphicsSettingsTab.readOnlyCollection_4, new Func<FullScreenMode, string>(GraphicsSettingsTab.Class3216.class3216_0.method_12));
				this.unsubs.AddDisposable<CompositeDisposableClass>(disposable);
			}

			// Token: 0x04011E56 RID: 73302
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E57 RID: 73303
			public CompositeDisposableClass unsubs;

			// Token: 0x04011E58 RID: 73304
			public GClass1078<GStruct293, byte> displayProxy;

			// Token: 0x04011E59 RID: 73305
			public GClass1078<GStruct293, AspectRatio> aspectRatioProxy;

			// Token: 0x04011E5A RID: 73306
			public GClass1078<GStruct293, EftResolution> resolutionProxy;

			// Token: 0x04011E5B RID: 73307
			public GClass1078<GStruct293, FullScreenMode> fullScreenProxy;
		}

		// Token: 0x020036BE RID: 14014
		[CompilerGenerated]
		public class Class3227
		{
			// Token: 0x0601526B RID: 86635 RVA: 0x0025DD2D File Offset: 0x0025BF2D
			public void method_0()
			{
				this.method_1().HandleExceptions();
			}

			// Token: 0x0601526C RID: 86636 RVA: 0x0070CE30 File Offset: 0x0070B030
			public Task method_1()
			{
				GraphicsSettingsTab.Class3227.Struct1183 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class3227_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<GraphicsSettingsTab.Class3227.Struct1183>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x04011E5C RID: 73308
			public GameSetting<GStruct293> displaySettings;

			// Token: 0x04011E5D RID: 73309
			public GStruct293 oldSettings;

			// Token: 0x04011E5E RID: 73310
			public GraphicsSettingsTab graphicsSettingsTab_0;

			// Token: 0x04011E5F RID: 73311
			public EDLSSMode oldDlssMode;

			// Token: 0x02003AE1 RID: 15073
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1183 : IAsyncStateMachine
			{
				// Token: 0x06016209 RID: 90633 RVA: 0x0073C43C File Offset: 0x0073A63C
				public void MoveNext()
				{
					int num = this.int_0;
					GraphicsSettingsTab.Class3227 @class = this.class3227_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							MonoBehaviourSingleton<PreloaderUI>.Instance.CloseErrorScreen();
							taskAwaiter_ = @class.displaySettings.SetValue(@class.oldSettings).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, GraphicsSettingsTab.Class3227.Struct1183>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							this.int_0 = -1;
						}
						taskAwaiter_.GetResult();
						@class.graphicsSettingsTab_0.graphicsSettingsClass.DLSSMode.Value = @class.oldDlssMode;
						@class.graphicsSettingsTab_0._tempSettings.DLSSMode.TakeValueFrom(@class.graphicsSettingsTab_0.graphicsSettingsClass.DLSSMode);
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x0601620A RID: 90634 RVA: 0x00269E08 File Offset: 0x00268008
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012CC6 RID: 76998
				public int int_0;

				// Token: 0x04012CC7 RID: 76999
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012CC8 RID: 77000
				public GraphicsSettingsTab.Class3227 class3227_0;

				// Token: 0x04012CC9 RID: 77001
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}
	}
}
