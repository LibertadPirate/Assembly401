using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using EFT.InputSystem;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200131B RID: 4891
public class SharedGameSettingsClass
{
	// Token: 0x06009CE8 RID: 40168 RVA: 0x004D7FE0 File Offset: 0x004D61E0
	static SharedGameSettingsClass()
	{
		SharedGameSettingsClass.Gclass1093_0 = new GClass1093(JsonSerializerSettingsClass.SerializerSettings);
		if (!Directory.Exists(SharedGameSettingsClass.String_1))
		{
			Directory.CreateDirectory(SharedGameSettingsClass.String_1);
		}
	}

	// Token: 0x06009CE9 RID: 40169 RVA: 0x004D8108 File Offset: 0x004D6308
	public SharedGameSettingsClass()
	{
		this.Gclass1090_0 = new GClass1090("DefaultSharedSettings", SharedGameSettingsClass.Gclass1093_0, Array.Empty<GClass1087>());
		GClass1087[] fallbackProviders = new GClass1087[]
		{
			new GClass1089(Path.Combine(SharedGameSettingsClass.String_0, "local.ini"), SharedGameSettingsClass.Gclass1093_0, Array.Empty<GClass1087>())
		};
		GClass1087[] fallbackProviders2 = new GClass1087[]
		{
			new GClass1089(Path.Combine(SharedGameSettingsClass.String_0, "shared.ini"), SharedGameSettingsClass.Gclass1093_0, Array.Empty<GClass1087>()),
			this.Gclass1090_0
		};
		GInterface64 provider = SharedGameSettingsClass.smethod_0<GraphicsSettingsClass>("Graphics", fallbackProviders, GClass2395.Serializer);
		this.Graphics = new SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass>(provider, new GameGraphicsClass(), null);
		GInterface64 provider2 = SharedGameSettingsClass.smethod_0<GClass1085>("Game", fallbackProviders2, GClass2397.Serializer);
		this.Game = new SharedGameSettingsClass.GClass2390<GClass1085, GClass1076>(provider2, new GClass1076(), null);
		GInterface64 provider3 = SharedGameSettingsClass.smethod_0<SoundSettingsControllerClass>("Sound", fallbackProviders2, null);
		this.Sound = new SharedGameSettingsClass.GClass2390<SoundSettingsControllerClass, GClass1072>(provider3, new GClass1072(), null);
		GInterface64 provider4 = SharedGameSettingsClass.smethod_0<GClass1083>("PostFx", fallbackProviders2, null);
		this.PostFx = new SharedGameSettingsClass.GClass2389<GClass1083>(provider4, new GClass2391(), null);
		GInterface64 provider5 = SharedGameSettingsClass.smethod_0<ControlSettingsClass>("Control", fallbackProviders2, GClass2398.Serializer);
		this.Control = new SharedGameSettingsClass.GClass2390<ControlSettingsClass, GClass1077>(provider5, new GClass1077(), new SharedGameSettingsClass.GClass2389<ControlSettingsClass>.GDelegate76(SharedGameSettingsClass.smethod_1));
	}

	// Token: 0x06009CEA RID: 40170 RVA: 0x004D8254 File Offset: 0x004D6454
	public Task method_0()
	{
		SharedGameSettingsClass.Struct583 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.SharedGameSettingsClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.Struct583>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009CEB RID: 40171 RVA: 0x001E0193 File Offset: 0x001DE393
	public static GInterface64 smethod_0<T>(string name, GClass1087[] fallbackProviders, [CanBeNull] GClass1087.GInterface66 jsonSerializer = null) where T : GClass1081<T>
	{
		string path = Path.Combine(SharedGameSettingsClass.String_1, name + ".ini");
		if (jsonSerializer == null)
		{
			jsonSerializer = SharedGameSettingsClass.Gclass1093_0;
		}
		return new GClass1089(path, jsonSerializer, fallbackProviders);
	}

	// Token: 0x06009CEC RID: 40172 RVA: 0x001E01BD File Offset: 0x001DE3BD
	public void method_1(GameSetting<float> setting, string description = null, string additionalKey = null)
	{
		this.method_4<float>(setting, description, additionalKey);
	}

	// Token: 0x06009CED RID: 40173 RVA: 0x001E01C8 File Offset: 0x001DE3C8
	public void method_2(GameSetting<bool> setting, string description = null, string additionalKey = null)
	{
		this.method_4<bool>(setting, description, additionalKey);
	}

	// Token: 0x06009CEE RID: 40174 RVA: 0x001E01D3 File Offset: 0x001DE3D3
	public void method_3<T>(GameSetting<T> setting, string description = null, string additionalKey = null) where T : struct, Enum
	{
		this.method_4<T>(setting, description, additionalKey);
	}

	// Token: 0x06009CEF RID: 40175 RVA: 0x004D8298 File Offset: 0x004D6498
	public void method_4<T>(GameSetting<T> setting, string description = null, string additionalKey = null)
	{
		SharedGameSettingsClass.Class1822<T> @class = new SharedGameSettingsClass.Class1822<T>();
		@class.setting = setting;
		@class.SharedGameSettingsClass = this;
		@class.description = description;
		if (@class.description == null)
		{
			@class.description = @class.setting.Key.Remove(0, @class.setting.Key.LastIndexOf('/') + 1);
		}
		@class.method_0(@class.setting.Key.ToLower());
		if (!string.IsNullOrEmpty(additionalKey))
		{
			@class.method_0(additionalKey);
		}
	}

	// Token: 0x06009CF0 RID: 40176 RVA: 0x004D8318 File Offset: 0x004D6518
	public void method_5()
	{
		foreach (string message in this.List_0)
		{
			UnityEngine.Debug.Log(message);
		}
	}

	// Token: 0x06009CF1 RID: 40177 RVA: 0x004D836C File Offset: 0x004D656C
	public static Task<bool> smethod_1(SharedGameSettingsClass.GClass2389<ControlSettingsClass> loadedSettings)
	{
		if (loadedSettings.Settings.MergeAxisWithDefault(loadedSettings.Default.UserAxisBindings) | loadedSettings.Settings.MergeKeysWithDefault(loadedSettings.Default.UserKeyBindings))
		{
			SharedGameSettingsClass.UpdateMergedControls(loadedSettings.Settings);
			loadedSettings.Settings.UserAxisBindings.ForceApply();
			loadedSettings.Settings.UserKeyBindings.ForceApply();
			return Task.FromResult<bool>(true);
		}
		SharedGameSettingsClass.UpdateMergedControls(loadedSettings.Settings);
		return Task.FromResult<bool>(false);
	}

	// Token: 0x06009CF2 RID: 40178 RVA: 0x004D83F8 File Offset: 0x004D65F8
	public static void UpdateMergedControls(ControlSettingsClass settings)
	{
		foreach (GClass2387 value in SharedGameSettingsClass.Gclass2387_0)
		{
			settings.CreateControlWithAnotherPressType(value);
		}
	}

	// Token: 0x06009CF3 RID: 40179 RVA: 0x004D8424 File Offset: 0x004D6624
	public static Task<SharedGameSettingsClass> InstantiateSingleton()
	{
		SharedGameSettingsClass.Struct582 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<SharedGameSettingsClass>.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.Struct582>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009CF4 RID: 40180 RVA: 0x001E01DE File Offset: 0x001DE3DE
	public static void ClearSettings()
	{
		UnityEngine.Debug.Log("Player prefs have been cleared!");
		PlayerPrefs.DeleteAll();
	}

	// Token: 0x04007F6C RID: 32620
	[NonSerialized]
	public static string String_0 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Escape from Tarkov");

	// Token: 0x04007F6D RID: 32621
	[NonSerialized]
	public static string String_1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Application.companyName, "Escape from Tarkov", "Settings");

	// Token: 0x04007F6E RID: 32622
	[NonSerialized]
	public static GClass1093 Gclass1093_0;

	// Token: 0x04007F6F RID: 32623
	public readonly SharedGameSettingsClass.GClass2390<GClass1085, GClass1076> Game;

	// Token: 0x04007F70 RID: 32624
	public readonly SharedGameSettingsClass.GClass2390<SoundSettingsControllerClass, GClass1072> Sound;

	// Token: 0x04007F71 RID: 32625
	public readonly SharedGameSettingsClass.GClass2389<GClass1083> PostFx;

	// Token: 0x04007F72 RID: 32626
	public readonly SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> Graphics;

	// Token: 0x04007F73 RID: 32627
	public readonly SharedGameSettingsClass.GClass2390<ControlSettingsClass, GClass1077> Control;

	// Token: 0x04007F74 RID: 32628
	[NonSerialized]
	public List<string> List_0 = new List<string>();

	// Token: 0x04007F75 RID: 32629
	[NonSerialized]
	public GClass1090 Gclass1090_0;

	// Token: 0x04007F76 RID: 32630
	[NonSerialized]
	public static GClass2387[] Gclass2387_0 = new GClass2387[]
	{
		new GClass2387(EGameKey.ThrowGrenade, EGameKey.PressThrowGrenade, EPressType.Release, new EPressType[]
		{
			EPressType.Press
		}),
		new GClass2387(EGameKey.Slot4, EGameKey.PressSlot4, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot5, EGameKey.PressSlot5, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot6, EGameKey.PressSlot6, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot7, EGameKey.PressSlot7, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot8, EGameKey.PressSlot8, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot9, EGameKey.PressSlot9, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Slot0, EGameKey.PressSlot0, EPressType.Press, new EPressType[1]),
		new GClass2387(EGameKey.Tactical, EGameKey.ReleaseTactical, EPressType.Release, new EPressType[]
		{
			EPressType.Press
		})
	};

	// Token: 0x02002CBF RID: 11455
	public class GClass2390<T, U> : SharedGameSettingsClass.GClass2389<T> where T : GClass1081<T> where U : GClass1071<T>
	{
		// Token: 0x060131BC RID: 78268 RVA: 0x002479DC File Offset: 0x00245BDC
		public GClass2390([NotNull] GInterface64 provider, [NotNull] U controller, [CanBeNull] SharedGameSettingsClass.GClass2389<T>.GDelegate76 postLoadAction = null) : base(provider, controller, postLoadAction)
		{
			this.Controller = controller;
		}

		// Token: 0x060131BD RID: 78269 RVA: 0x006B3254 File Offset: 0x006B1454
		public override Task Load(GInterface64 defaultProvider = null)
		{
			SharedGameSettingsClass.GClass2390<T, U>.Struct578 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gclass2390_0 = this;
			@struct.defaultProvider = defaultProvider;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.GClass2390<T, U>.Struct578>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060131BE RID: 78270 RVA: 0x002479F3 File Offset: 0x00245BF3
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_0(GInterface64 defaultProvider)
		{
			return base.Load(defaultProvider);
		}

		// Token: 0x0400FB8B RID: 64395
		[NotNull]
		public readonly U Controller;
	}

	// Token: 0x02002CC0 RID: 11456
	public class GClass2389<T> where T : GClass1081<T>
	{
		// Token: 0x060131BF RID: 78271 RVA: 0x002479FC File Offset: 0x00245BFC
		public GClass2389([NotNull] GInterface64 provider, [NotNull] GInterface65<T> groupFactory, [CanBeNull] SharedGameSettingsClass.GClass2389<T>.GDelegate76 postLoadAction = null)
		{
			this.Ginterface64_0 = provider;
			this.Gdelegate76_0 = postLoadAction;
			this.Settings = groupFactory.SettingsGroupFactory();
			this.Default = groupFactory.SettingsGroupFactory();
		}

		// Token: 0x060131C0 RID: 78272 RVA: 0x006B32A0 File Offset: 0x006B14A0
		public Task TakeSettingsFrom(T otherGroup)
		{
			SharedGameSettingsClass.GClass2389<T>.Struct581 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gclass2389_0 = this;
			@struct.otherGroup = otherGroup;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.GClass2389<T>.Struct581>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060131C1 RID: 78273 RVA: 0x00247A2A File Offset: 0x00245C2A
		public Task RevertToDefault()
		{
			return this.TakeSettingsFrom(this.Default);
		}

		// Token: 0x060131C2 RID: 78274 RVA: 0x006B32EC File Offset: 0x006B14EC
		public virtual Task Load([CanBeNull] GInterface64 defaultProvider = null)
		{
			SharedGameSettingsClass.GClass2389<T>.Struct579 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gclass2389_0 = this;
			@struct.defaultProvider = defaultProvider;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.GClass2389<T>.Struct579>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060131C3 RID: 78275 RVA: 0x006B3338 File Offset: 0x006B1538
		public Task Save()
		{
			SharedGameSettingsClass.GClass2389<T>.Struct580 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gclass2389_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SharedGameSettingsClass.GClass2389<T>.Struct580>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060131C4 RID: 78276 RVA: 0x00247A38 File Offset: 0x00245C38
		public static implicit operator T(SharedGameSettingsClass.GClass2389<T> settingsWithProvider)
		{
			return settingsWithProvider.Settings;
		}

		// Token: 0x0400FB8C RID: 64396
		public readonly T Settings;

		// Token: 0x0400FB8D RID: 64397
		public readonly T Default;

		// Token: 0x0400FB8E RID: 64398
		[NonSerialized]
		public GInterface64 Ginterface64_0;

		// Token: 0x0400FB8F RID: 64399
		[NonSerialized]
		public SharedGameSettingsClass.GClass2389<T>.GDelegate76 Gdelegate76_0;

		// Token: 0x02003A7E RID: 14974
		// (Invoke) Token: 0x060160DC RID: 90332
		[CanBeNull]
		public delegate Task<bool> GDelegate76(SharedGameSettingsClass.GClass2389<T> loadedSettings);
	}

	// Token: 0x02002CC1 RID: 11457
	[CompilerGenerated]
	public class Class1822<T>
	{
		// Token: 0x060131C6 RID: 78278 RVA: 0x006B337C File Offset: 0x006B157C
		public void method_0(string key)
		{
			ConsoleScreen.Processor.RegisterCommand<T>(key, new Action<T>(this.method_1), null);
			this.SharedGameSettingsClass.List_0.Add(key + " | <b>" + this.description + "</b>");
		}

		// Token: 0x060131C7 RID: 78279 RVA: 0x00247A48 File Offset: 0x00245C48
		public void method_1(T v)
		{
			this.setting.Value = v;
		}

		// Token: 0x0400FB90 RID: 64400
		public GameSetting<T> setting;

		// Token: 0x0400FB91 RID: 64401
		public SharedGameSettingsClass SharedGameSettingsClass;

		// Token: 0x0400FB92 RID: 64402
		public string description;
	}
}
