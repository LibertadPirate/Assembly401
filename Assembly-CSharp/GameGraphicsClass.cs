using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Jobs;
using EFT.Settings.Graphics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x0200132B RID: 4907
public class GameGraphicsClass : GClass1071<GraphicsSettingsClass>
{
	// Token: 0x17001754 RID: 5972
	// (get) Token: 0x06009D9A RID: 40346 RVA: 0x001E0AC8 File Offset: 0x001DECC8
	// (set) Token: 0x06009D9B RID: 40347 RVA: 0x001E0ACF File Offset: 0x001DECCF
	public static int SDModeLevel { get; set; }

	// Token: 0x17001755 RID: 5973
	// (get) Token: 0x06009D9C RID: 40348 RVA: 0x001E0AD7 File Offset: 0x001DECD7
	// (set) Token: 0x06009D9D RID: 40349 RVA: 0x001E0ADE File Offset: 0x001DECDE
	public static bool ApplySDModeOnRuntime { get; set; }

	// Token: 0x06009D9E RID: 40350 RVA: 0x001E0AE6 File Offset: 0x001DECE6
	public static void SetFramerateLimits(GClass1706.GClass1708 framerateLimit)
	{
		if (framerateLimit.MinFramerateLimit > 0)
		{
			GameGraphicsClass.MinFramerateLimit = framerateLimit.MinFramerateLimit;
		}
		if (framerateLimit.MaxFramerateGameLimit > 0)
		{
			GameGraphicsClass.MaxFramerateGameLimit = framerateLimit.MaxFramerateGameLimit;
		}
		if (framerateLimit.MaxFramerateLobbyLimit > 0)
		{
			GameGraphicsClass.MaxFramerateLobbyLimit = framerateLimit.MaxFramerateLobbyLimit;
		}
	}

	// Token: 0x06009D9F RID: 40351 RVA: 0x001E0B24 File Offset: 0x001DED24
	public override GraphicsSettingsClass SettingsGroupFactory()
	{
		return new GraphicsSettingsClass(this);
	}

	// Token: 0x06009DA0 RID: 40352 RVA: 0x001E0B2C File Offset: 0x001DED2C
	public override void CreateBindings()
	{
		this.method_3().HandleExceptions();
	}

	// Token: 0x06009DA1 RID: 40353 RVA: 0x004DA520 File Offset: 0x004D8720
	public Task method_3()
	{
		GameGraphicsClass.Struct591 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.GameGraphicsClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct591>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA2 RID: 40354 RVA: 0x004DA564 File Offset: 0x004D8764
	public Task<GStruct293> ApplyDisplaySettings(GStruct293 settings)
	{
		GameGraphicsClass.Struct588 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.GameGraphicsClass = this;
		@struct.settings = settings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct588>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA3 RID: 40355 RVA: 0x004DA5B0 File Offset: 0x004D87B0
	public static Task<GStruct293> smethod_0(GStruct293 settings)
	{
		DisplayInfo displayInfo;
		if (Class1826.smethod_16(settings.Display, out displayInfo))
		{
			return GameGraphicsClass.smethod_1(settings, displayInfo);
		}
		settings = Class1826.smethod_17();
		return Task.FromResult<GStruct293>(settings);
	}

	// Token: 0x06009DA4 RID: 40356 RVA: 0x004DA5E4 File Offset: 0x004D87E4
	public static Task<GStruct293> smethod_1(GStruct293 settings, DisplayInfo displayInfo)
	{
		Display display = Class1826.smethod_11(settings.Display);
		if (settings.Resolution.Width > display.systemWidth)
		{
			settings.Resolution.Width = display.systemWidth;
		}
		if (settings.Resolution.Height > display.systemHeight)
		{
			settings.Resolution.Height = display.systemHeight;
		}
		Task<GStruct293> result;
		switch (settings.FullScreenMode)
		{
		case FullScreenMode.ExclusiveFullScreen:
			result = GameGraphicsClass.smethod_3(settings, displayInfo);
			break;
		case FullScreenMode.FullScreenWindow:
			result = GameGraphicsClass.smethod_4(settings, displayInfo);
			break;
		case FullScreenMode.MaximizedWindow:
			throw new NotSupportedException();
		case FullScreenMode.Windowed:
			result = GameGraphicsClass.smethod_2(settings, displayInfo);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return result;
	}

	// Token: 0x06009DA5 RID: 40357 RVA: 0x004DA690 File Offset: 0x004D8890
	public static Task<GStruct293> smethod_2(GStruct293 settings, DisplayInfo displayInfo)
	{
		GameGraphicsClass.Struct595 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.settings = settings;
		@struct.displayInfo = displayInfo;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct595>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA6 RID: 40358 RVA: 0x004DA6DC File Offset: 0x004D88DC
	public static Task<GStruct293> smethod_3(GStruct293 settings, DisplayInfo displayInfo)
	{
		GameGraphicsClass.Struct593 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.settings = settings;
		@struct.displayInfo = displayInfo;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct593>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA7 RID: 40359 RVA: 0x004DA728 File Offset: 0x004D8928
	public static Task<GStruct293> smethod_4(GStruct293 settings, DisplayInfo displayInfo)
	{
		GameGraphicsClass.Struct594 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.settings = settings;
		@struct.displayInfo = displayInfo;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct594>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA8 RID: 40360 RVA: 0x004DA774 File Offset: 0x004D8974
	public static Task<GStruct293> smethod_5(GStruct293 settings)
	{
		GameGraphicsClass.Struct589 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.settings = settings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct589>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DA9 RID: 40361 RVA: 0x004DA7B8 File Offset: 0x004D89B8
	public static Task<GStruct293> smethod_6(GStruct293 settings)
	{
		GameGraphicsClass.Struct590 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.settings = settings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct590>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DAA RID: 40362 RVA: 0x001E0B39 File Offset: 0x001DED39
	public static void smethod_7(bool isActive)
	{
		GameGraphicsClass.SDModeLevel = (isActive ? 1 : 0);
	}

	// Token: 0x06009DAB RID: 40363 RVA: 0x001E0B47 File Offset: 0x001DED47
	public void method_4(int? quality)
	{
		if (quality == null)
		{
			return;
		}
		GClass2394.GetPreset(quality).Apply(this.Gparam_0);
	}

	// Token: 0x06009DAC RID: 40364 RVA: 0x004DA7FC File Offset: 0x004D89FC
	public static void smethod_8(int value)
	{
		GStruct294.GetPreset(value).Apply();
	}

	// Token: 0x06009DAD RID: 40365 RVA: 0x001E0B64 File Offset: 0x001DED64
	public void method_5(bool value)
	{
		QualitySettings.vSyncCount = ((!value || this.Gparam_0.NVidiaReflex != ENvidiaReflexMode.Off) ? 0 : 1);
	}

	// Token: 0x06009DAE RID: 40366 RVA: 0x001E0B84 File Offset: 0x001DED84
	public void method_6(bool mipStreamingIsOn, int quality)
	{
		QualitySettings.globalTextureMipmapLimit = (mipStreamingIsOn ? 0 : GraphicsSettingsClass.TextureQualityToMipBias(quality));
		this.RefreshStreamingMemoryBudget(1024f * Vector4.one, new int?(quality));
	}

	// Token: 0x06009DAF RID: 40367 RVA: 0x001E0BB2 File Offset: 0x001DEDB2
	public static void smethod_9(float bias)
	{
		QualitySettings.lodBias = bias;
	}

	// Token: 0x06009DB0 RID: 40368 RVA: 0x001E0BBA File Offset: 0x001DEDBA
	public static void smethod_10(AnisotropicFiltering value)
	{
		QualitySettings.anisotropicFiltering = value;
	}

	// Token: 0x06009DB1 RID: 40369 RVA: 0x001E0BC2 File Offset: 0x001DEDC2
	public static void ChangeHighQualityColor(bool value)
	{
		if (value)
		{
			RuntimeUtilities.defaultHDRRenderTextureFormat = RenderTextureFormat.ARGBHalf;
			Graphics.activeTier = GraphicsTier.Tier3;
			return;
		}
		RuntimeUtilities.defaultHDRRenderTextureFormat = RenderTextureFormat.RGB111110Float;
		Graphics.activeTier = GraphicsTier.Tier2;
	}

	// Token: 0x06009DB2 RID: 40370 RVA: 0x001E0BE1 File Offset: 0x001DEDE1
	public static void smethod_11(bool value)
	{
		QualitySettings.streamingMipmapsActive = value;
	}

	// Token: 0x06009DB3 RID: 40371 RVA: 0x004DA818 File Offset: 0x004D8A18
	public void RefreshStreamingMemoryBudget(Vector4 budgets, int? quality = null)
	{
		int num = quality ?? this.Gparam_0.TextureQuality;
		QualitySettings.streamingMipmapsMemoryBudget = budgets[num];
		GameGraphicsClass.Float_1 = QualitySettings.streamingMipmapsMemoryBudget;
		QualitySettings.streamingMipmapsMaxLevelReduction = 4 - num;
		GameGraphicsClass.Int_0 = QualitySettings.streamingMipmapsMaxLevelReduction;
		QualitySettings.streamingMipmapsAddAllCameras = true;
		Texture.streamingTextureDiscardUnusedMips = true;
	}

	// Token: 0x06009DB4 RID: 40372 RVA: 0x001E0BE9 File Offset: 0x001DEDE9
	public static float IncreaseMemoryBudgetForIcon()
	{
		QualitySettings.streamingMipmapsMaxLevelReduction = 4;
		QualitySettings.streamingMipmapsMemoryBudget = GameGraphicsClass.Float_1 + 100f;
		return GameGraphicsClass.Float_1;
	}

	// Token: 0x06009DB5 RID: 40373 RVA: 0x001E0C06 File Offset: 0x001DEE06
	public static void RestoreMemoryBudget()
	{
		QualitySettings.streamingMipmapsMaxLevelReduction = GameGraphicsClass.Int_0;
		QualitySettings.streamingMipmapsMemoryBudget = GameGraphicsClass.Float_1;
	}

	// Token: 0x06009DB6 RID: 40374 RVA: 0x004DA880 File Offset: 0x004D8A80
	public void ChangeFramerate(bool inSession)
	{
		int num;
		if (inSession)
		{
			if (this.Gparam_0.DisableGameFramerateLimit)
			{
				num = -1;
			}
			else
			{
				num = Mathf.Clamp(this.Gparam_0.GameFramerate, GameGraphicsClass.MinFramerateLimit, GameGraphicsClass.MaxFramerateGameLimit);
			}
		}
		else
		{
			num = Mathf.Clamp(this.Gparam_0.LobbyFramerate, GameGraphicsClass.MinFramerateLimit, GameGraphicsClass.MaxFramerateLobbyLimit);
		}
		if (this.Gparam_0.VSync)
		{
			QualitySettings.vSyncCount = ((this.Gparam_0.NVidiaReflex == ENvidiaReflexMode.Off) ? 1 : 0);
			Application.targetFrameRate = ((!inSession || !GClass2340.InRaid) ? num : -1);
		}
		else
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = ((!inSession || !GClass2340.InRaid) ? num : ((this.Gparam_0.NVidiaReflex == ENvidiaReflexMode.Off) ? num : -1));
		}
		if (Singleton<JobScheduler>.Instantiated)
		{
			Singleton<JobScheduler>.Instance.SetTargetFrameRate(num);
		}
	}

	// Token: 0x17001756 RID: 5974
	// (get) Token: 0x06009DB7 RID: 40375 RVA: 0x001E0C1C File Offset: 0x001DEE1C
	public static TimeSpan TimeSpan_0
	{
		get
		{
			return TimeSpan.FromMilliseconds(300.0);
		}
	}

	// Token: 0x06009DB8 RID: 40376 RVA: 0x004DA96C File Offset: 0x004D8B6C
	public void CheckAltTab()
	{
		if (!Application.isFocused)
		{
			return;
		}
		if (this.Gparam_0.InApplyDisplaySettingsProcess)
		{
			return;
		}
		if (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen)
		{
			return;
		}
		GStruct293 gstruct = this.Gparam_0.DisplaySettings.Value;
		if (gstruct.FullScreenMode != FullScreenMode.ExclusiveFullScreen)
		{
			return;
		}
		gstruct = this.Gparam_0.GetStoredDisplaySettings(FullScreenMode.ExclusiveFullScreen);
		this.Gparam_0.DisplaySettings.SetValue(gstruct).ContinueWith(new Action<Task>(TasksExtensions.HandleFinishedTask)).ContinueWith(new Action<Task>(GameGraphicsClass.Class1832.class1832_0.method_0));
	}

	// Token: 0x06009DB9 RID: 40377 RVA: 0x004DAA08 File Offset: 0x004D8C08
	public void CheckAltEnter()
	{
		if (!Application.isFocused)
		{
			return;
		}
		if (this.Gparam_0.InApplyDisplaySettingsProcess)
		{
			return;
		}
		if (!this.Bool_2)
		{
			return;
		}
		bool flag = this.FullScreenMode_0 != Screen.fullScreenMode;
		this.FullScreenMode_0 = Screen.fullScreenMode;
		if (Screen.fullScreenMode == FullScreenMode.Windowed)
		{
			if (flag)
			{
				this.method_8();
				return;
			}
			if (this.method_9())
			{
				this.method_10();
				return;
			}
		}
		else
		{
			if (flag)
			{
				this.method_7();
				return;
			}
			this.method_10();
		}
	}

	// Token: 0x06009DBA RID: 40378 RVA: 0x004DAA84 File Offset: 0x004D8C84
	public void method_7()
	{
		GStruct293 storedDisplaySettings = this.Gparam_0.GetStoredDisplaySettings(Screen.fullScreenMode);
		this.Gparam_0.DisplaySettings.SetValue(storedDisplaySettings).ContinueWith(new Action<Task>(TasksExtensions.HandleFinishedTask)).ContinueWith(new Action<Task>(GameGraphicsClass.Class1832.class1832_0.method_1));
	}

	// Token: 0x06009DBB RID: 40379 RVA: 0x004DAAEC File Offset: 0x004D8CEC
	public void method_8()
	{
		GStruct293 storedDisplaySettings = this.Gparam_0.GetStoredDisplaySettings(FullScreenMode.Windowed);
		EftResolution eftResolution = Class1826.smethod_18();
		if (storedDisplaySettings.Resolution.Width > eftResolution.Width || storedDisplaySettings.Resolution.Height > eftResolution.Height)
		{
			storedDisplaySettings.Resolution = eftResolution;
		}
		this.Gparam_0.DisplaySettings.SetValue(storedDisplaySettings).ContinueWith(new Action<Task>(TasksExtensions.HandleFinishedTask)).ContinueWith(new Action<Task>(GameGraphicsClass.Class1832.class1832_0.method_2));
	}

	// Token: 0x06009DBC RID: 40380 RVA: 0x004DAB84 File Offset: 0x004D8D84
	public bool method_9()
	{
		RectInt workArea = Screen.mainWindowDisplayInfo.workArea;
		GStruct293 value = this.Gparam_0.DisplaySettings.Value;
		EftResolution resolution = value.Resolution;
		if (resolution.Width < workArea.width && resolution.Height < workArea.height)
		{
			if (resolution.Width == Screen.width && resolution.Height == Screen.height)
			{
				byte b = Class1826.smethod_7();
				if (b == value.Display)
				{
					return true;
				}
				value.Display = b;
			}
			else
			{
				GameGraphicsClass.smethod_12(ref value);
			}
		}
		else
		{
			GameGraphicsClass.smethod_12(ref value);
		}
		this.Gparam_0.DisplaySettings.SetValue(value).ContinueWith(new Action<Task>(TasksExtensions.HandleFinishedTask)).ContinueWith(new Action<Task>(GameGraphicsClass.Class1832.class1832_0.method_3));
		return false;
	}

	// Token: 0x06009DBD RID: 40381 RVA: 0x004DAC60 File Offset: 0x004D8E60
	public static void smethod_12(ref GStruct293 settings)
	{
		EftResolution resolution = Class1826.smethod_18();
		AspectRatio aspectRatio = resolution.smethod_0();
		settings.Display = Class1826.smethod_7();
		settings.Resolution = resolution;
		settings.AspectRatio = aspectRatio;
	}

	// Token: 0x06009DBE RID: 40382 RVA: 0x004DAC94 File Offset: 0x004D8E94
	public void method_10()
	{
		if (this.List_1 == null)
		{
			return;
		}
		if (this.Task_0 != null)
		{
			return;
		}
		float time = Time.time;
		if (time - this.Float_0 < 1f)
		{
			return;
		}
		this.Float_0 = time;
		this.List_3.Clear();
		Screen.GetDisplayLayout(this.List_3);
		if (this.List_2.Count == this.List_3.Count)
		{
			return;
		}
		this.Gparam_0.Stored.Clear();
		this.Task_0 = this.method_11();
	}

	// Token: 0x06009DBF RID: 40383 RVA: 0x004DAD1C File Offset: 0x004D8F1C
	public Task method_11()
	{
		GameGraphicsClass.Struct592 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.GameGraphicsClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GameGraphicsClass.Struct592>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DC2 RID: 40386 RVA: 0x001E0C72 File Offset: 0x001DEE72
	[CompilerGenerated]
	public void method_12(int x)
	{
		this.method_6(this.Gparam_0.MipStreaming, x);
	}

	// Token: 0x06009DC3 RID: 40387 RVA: 0x001E0C8B File Offset: 0x001DEE8B
	[CompilerGenerated]
	public void method_13(bool x)
	{
		GameGraphicsClass.smethod_11(x);
		this.method_6(x, this.Gparam_0.TextureQuality);
	}

	// Token: 0x04007FCA RID: 32714
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007FCB RID: 32715
	[NonSerialized]
	public FullScreenMode FullScreenMode_0;

	// Token: 0x04007FCC RID: 32716
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007FCD RID: 32717
	[NonSerialized]
	public Task Task_0;

	// Token: 0x04007FCE RID: 32718
	public static int MinFramerateLimit = 30;

	// Token: 0x04007FCF RID: 32719
	public static int MaxFramerateLobbyLimit = 60;

	// Token: 0x04007FD0 RID: 32720
	public static int MaxFramerateGameLimit = 144;

	// Token: 0x04007FD1 RID: 32721
	public static float MinSharpening = 0f;

	// Token: 0x04007FD2 RID: 32722
	public static float MaxSharpening = 3f;

	// Token: 0x04007FD3 RID: 32723
	[NonSerialized]
	public static float Float_1 = 1024f;

	// Token: 0x04007FD4 RID: 32724
	[NonSerialized]
	public static int Int_0 = 4;

	// Token: 0x04007FD5 RID: 32725
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_1;

	// Token: 0x04007FD6 RID: 32726
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_3;

	// Token: 0x04007FD7 RID: 32727
	[NonSerialized]
	public const float Float_2 = 1f;

	// Token: 0x04007FD8 RID: 32728
	[NonSerialized]
	public List<DisplayInfo> List_1;

	// Token: 0x04007FD9 RID: 32729
	[NonSerialized]
	public List<DisplayInfo> List_2;

	// Token: 0x04007FDA RID: 32730
	[NonSerialized]
	public List<DisplayInfo> List_3;

	// Token: 0x02002CCE RID: 11470
	[CompilerGenerated]
	[Serializable]
	public class Class1832
	{
		// Token: 0x060131E9 RID: 78313 RVA: 0x00247B4B File Offset: 0x00245D4B
		public void method_0(Task _)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
		}

		// Token: 0x060131EA RID: 78314 RVA: 0x00247B61 File Offset: 0x00245D61
		public void method_1(Task _)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
		}

		// Token: 0x060131EB RID: 78315 RVA: 0x00247B77 File Offset: 0x00245D77
		public void method_2(Task _)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
		}

		// Token: 0x060131EC RID: 78316 RVA: 0x00247B8D File Offset: 0x00245D8D
		public void method_3(Task _)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
		}

		// Token: 0x060131ED RID: 78317 RVA: 0x00247BA3 File Offset: 0x00245DA3
		public void method_4(Task _)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Save().HandleExceptions();
		}

		// Token: 0x0400FBB4 RID: 64436
		public static readonly GameGraphicsClass.Class1832 class1832_0 = new GameGraphicsClass.Class1832();

		// Token: 0x0400FBB5 RID: 64437
		public static Action<Task> action_0;

		// Token: 0x0400FBB6 RID: 64438
		public static Action<Task> action_1;

		// Token: 0x0400FBB7 RID: 64439
		public static Action<Task> action_2;

		// Token: 0x0400FBB8 RID: 64440
		public static Action<Task> action_3;

		// Token: 0x0400FBB9 RID: 64441
		public static Action<Task> action_4;
	}
}
