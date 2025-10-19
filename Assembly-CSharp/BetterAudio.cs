using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Audio;
using Audio.BackendSettings;
using Audio.Effects;
using Audio.ReverbSubsystem;
using Audio.SpatialSystem;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using EFT;
using EFT.DataProviding;
using EFT.Interactive;
using EFT.ItemGameSounds;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000718 RID: 1816
public class BetterAudio : MonoBehaviourSingleton<BetterAudio>
{
	// Token: 0x06003BB1 RID: 15281 RVA: 0x0019F1C9 File Offset: 0x0019D3C9
	public void ApplyHeadphonesTemplate(HeadphonesTemplateClass template)
	{
		this.gclass2587_0.ApplyTemplate(template);
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x0019F1D7 File Offset: 0x0019D3D7
	public void ApplyCurrentHeadphonesTemplate()
	{
		this.gclass2587_0.ApplyTemplate(this.CurrentHeadphonesTemplate);
	}

	// Token: 0x140000B8 RID: 184
	// (add) Token: 0x06003BB3 RID: 15283 RVA: 0x0035F450 File Offset: 0x0035D650
	// (remove) Token: 0x06003BB4 RID: 15284 RVA: 0x0035F488 File Offset: 0x0035D688
	public event Action AudioControllerInitialized
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000978 RID: 2424
	// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x0019F1EA File Offset: 0x0019D3EA
	// (set) Token: 0x06003BB6 RID: 15286 RVA: 0x0019F1F2 File Offset: 0x0019D3F2
	public AudioListener AudioListener { get; set; }

	// Token: 0x17000979 RID: 2425
	// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x0019F1FB File Offset: 0x0019D3FB
	public float ProtagonistHearing
	{
		get
		{
			return this.skillBuffClass;
		}
	}

	// Token: 0x140000B9 RID: 185
	// (add) Token: 0x06003BB8 RID: 15288 RVA: 0x0035F4C0 File Offset: 0x0035D6C0
	// (remove) Token: 0x06003BB9 RID: 15289 RVA: 0x0035F4F8 File Offset: 0x0035D6F8
	public event Action ProtagonistHearingChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000BA RID: 186
	// (add) Token: 0x06003BBA RID: 15290 RVA: 0x0035F530 File Offset: 0x0035D730
	// (remove) Token: 0x06003BBB RID: 15291 RVA: 0x0035F568 File Offset: 0x0035D768
	public event Action<Player> ListenerSpawned
	{
		[CompilerGenerated]
		add
		{
			Action<Player> action = this.action_2;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Player> action = this.action_2;
			Action<Player> action2;
			do
			{
				action2 = action;
				Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700097A RID: 2426
	// (get) Token: 0x06003BBC RID: 15292 RVA: 0x0019F208 File Offset: 0x0019D408
	// (set) Token: 0x06003BBD RID: 15293 RVA: 0x0019F210 File Offset: 0x0019D410
	public GClass1174 AudioMixerData { get; set; }

	// Token: 0x1700097B RID: 2427
	// (get) Token: 0x06003BBE RID: 15294 RVA: 0x0019F219 File Offset: 0x0019D419
	// (set) Token: 0x06003BBF RID: 15295 RVA: 0x0019F221 File Offset: 0x0019D421
	public Player ListenerPlayer { get; set; }

	// Token: 0x1700097C RID: 2428
	// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x0019F22A File Offset: 0x0019D42A
	// (set) Token: 0x06003BC1 RID: 15297 RVA: 0x0019F232 File Offset: 0x0019D432
	public Transform ListenerTransform { get; set; }

	// Token: 0x1700097D RID: 2429
	// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x0019F23B File Offset: 0x0019D43B
	public HeadphonesTemplateClass CurrentHeadphonesTemplate
	{
		get
		{
			return this.gclass2587_0.CurrentTemplate ?? new HeadphonesTemplateClass();
		}
	}

	// Token: 0x06003BC3 RID: 15299 RVA: 0x0035F5A0 File Offset: 0x0035D7A0
	public void Update()
	{
		this.gclass952_0.Update();
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].Update();
		}
	}

	// Token: 0x06003BC4 RID: 15300 RVA: 0x0035F5E0 File Offset: 0x0035D7E0
	public override void OnDestroy()
	{
		if (this.SourceGroups != null)
		{
			foreach (BetterAudio.IAudioSourceGroups audioSourceGroups in this.SourceGroups)
			{
				if (audioSourceGroups != null)
				{
					audioSourceGroups.SetSpatialize(false);
				}
			}
		}
		Singleton<GClass1125>.Release(Singleton<GClass1125>.Instance);
		CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Cancel();
		}
		this.MiscCollisionSounds = null;
		this.ItemDropSounds = null;
		if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}
		this.action_3 = null;
		BetterAudio.dictionary_0.Clear();
		GClass2587 gclass = this.gclass2587_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		Action action = this.action_5;
		if (action != null)
		{
			action();
		}
		this.action_5 = null;
		if (this.metaXRPluginErrorChecker_0 != null)
		{
			this.metaXRPluginErrorChecker_0.SetActive(false);
		}
		base.OnDestroy();
	}

	// Token: 0x06003BC5 RID: 15301 RVA: 0x0035F6B8 File Offset: 0x0035D8B8
	public void Preload()
	{
		BetterAudio.Struct97 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.betterAudio_0 = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<BetterAudio.Struct97>(ref @struct);
	}

	// Token: 0x06003BC6 RID: 15302 RVA: 0x0035F6F0 File Offset: 0x0035D8F0
	public Task PreloadCoroutine()
	{
		BetterAudio.Struct98 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.betterAudio_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BetterAudio.Struct98>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003BC7 RID: 15303 RVA: 0x0035F734 File Offset: 0x0035D934
	public Task<T> method_0<T>(string path, CancellationTokenSource tokenSource) where T : UnityEngine.Object
	{
		BetterAudio.Struct96<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.path = path;
		@struct.tokenSource = tokenSource;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BetterAudio.Struct96<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003BC8 RID: 15304 RVA: 0x0035F780 File Offset: 0x0035D980
	public void ResetWorldMixerValues()
	{
		GClass1174 gclass;
		if (!GClass3670.TryGetData<GClass1174>(out gclass))
		{
			return;
		}
		this.Master.SetFloat(gclass.WorldMixerVolume, 0f);
		this.Master.SetFloat(gclass.WorldMixerReverbLevel, -10000f);
		this.Master.SetFloat(gclass.WorldMixerLowpassFreq, (float)AudioSettings.outputSampleRate / 2f);
	}

	// Token: 0x06003BC9 RID: 15305 RVA: 0x0035F7E4 File Offset: 0x0035D9E4
	public void ApplySpatialSettingsFromBackend(ClientAudioOcclusionSettings audioOcclusionSettings)
	{
		foreach (KeyValuePair<BetterAudio.AudioSourceGroupType, AudioGroupPreset> keyValuePair in BetterAudio.dictionary_0)
		{
			BetterAudio.AudioSourceGroupType audioSourceGroupType;
			AudioGroupPreset audioGroupPreset;
			keyValuePair.Deconstruct(out audioSourceGroupType, out audioGroupPreset);
			BetterAudio.AudioSourceGroupType groupType = audioSourceGroupType;
			AudioGroupPreset audioGroupPreset2 = audioGroupPreset;
			string json;
			if (audioOcclusionSettings.TryGetSettingsForGroup(groupType, out json))
			{
				audioGroupPreset2.occlusionSettings.ApplyFromJson(json);
			}
		}
	}

	// Token: 0x06003BCA RID: 15306 RVA: 0x0035F85C File Offset: 0x0035DA5C
	public void method_1()
	{
		GClass1096.GClass1107 headphonesSettings = Singleton<GClass1706>.Instance.AudioSettings.HeadphonesSettings;
		GClass3670.CreateData<GClass2596>(EDataLifeTime.Raid);
		HeadphonesTemplateClass @default = GClass3670.GetData<GClass2596>().Default;
		GClass1179 mixerFader = new GClass1179(this, this.Master);
		this.gclass2587_0 = new GClass2587(@default, new GClass2588(), this.Master, mixerFader, headphonesSettings);
		this.action_5 = (Action)Delegate.Combine(this.action_5, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3566>(new Action<GClass3566>(this.method_2)));
	}

	// Token: 0x06003BCB RID: 15307 RVA: 0x0035F8E0 File Offset: 0x0035DAE0
	public void method_2(GClass3566 initializedEvent)
	{
		this.ApplyCurrentHeadphonesTemplate();
		if (Singleton<BackendConfigSettingsClass>.Instantiated)
		{
			GClass1096.GClass1106 metaXRPluginSettings = Singleton<GClass1706>.Instance.AudioSettings.MetaXRPluginSettings;
			this.metaXRPluginErrorChecker_0.checkCooldown = metaXRPluginSettings.OutputVolumeCheckCooldown;
			this.metaXRPluginErrorChecker_0.SetActive(metaXRPluginSettings.EnabledPluginErrorChecker);
		}
	}

	// Token: 0x06003BCC RID: 15308 RVA: 0x0019F251 File Offset: 0x0019D451
	public void method_3()
	{
		if (!Singleton<GClass1125>.Instantiated)
		{
			Singleton<GClass1125>.Create(new GClass1125());
		}
		this.action_0();
	}

	// Token: 0x06003BCD RID: 15309 RVA: 0x0035F92C File Offset: 0x0035DB2C
	public void ResetMasterValues()
	{
		GClass1174 gclass;
		if (!GClass3670.TryGetData<GClass1174>(out gclass))
		{
			return;
		}
		this.Master.SetFloat(gclass.GunsMixerVolume, 0f);
		this.Master.SetFloat(gclass.MainMixerVolume, (float)(BetterAudio.IsInHideout ? 0 : -80));
		this.Master.SetFloat(gclass.GunsMixerTinnitusSendLevel, -80f);
		this.Master.SetFloat(gclass.MainMixerTinnitusSendLevel, -80f);
		this.Master.SetFloat(gclass.InGameVolumeMixer, -80f);
		this.Master.SetFloat(gclass.AmbientInMixerVolume, -80f);
		this.Master.SetFloat(gclass.AmbientOutMixerVolume, -80f);
	}

	// Token: 0x06003BCE RID: 15310 RVA: 0x0035F9EC File Offset: 0x0035DBEC
	public void method_4()
	{
		this.MasterMixerGroup = this.FindMixerGroup("Master");
		this.GunshotOccludedMixerGroup = this.FindMixerGroup("Guns/Occluded");
		this.GunshotMixerGroup = this.FindMixerGroup("Guns/Gunshots");
		this.GunsInstrumentalMixer = this.FindMixerGroup("Guns/Instrumental");
		this.MutedGroup = this.FindMixerGroup("Main/Mute");
		this.VeryStandartMixerGroup = this.FindMixerGroup("Main/Environment/CommonSounds");
		this.SimpleOccludedMixerGroup = this.FindMixerGroup("Occlusion/SimpleOccluded");
		this.UpperOccluded = this.FindMixerGroup("UpperOccluded");
		this.LowerOccluded = this.FindMixerGroup("LowerOccluded");
		this.SelfSpeechReverb = this.FindMixerGroup("ClientPlayer/ClientPlayerSelfSpeechReverb");
		this.OutEnvironment = this.FindMixerGroup("OutEnvironment");
		this.VoipMixer = this.FindMixerGroup("Voip");
		this.NonSpatialBypassMixer = this.FindMixerGroup("NonspatialBypass");
		this.VehicleInSpeechMixer = this.FindMixerGroup("NPC/VehicleInSpeech");
		this.AmbientInMixer = this.FindMixerGroup("AmbientIn");
		this.AmbientOutMixer = this.FindMixerGroup("AmbientOut");
		this.CommonAmbientInEffectsMixer = this.FindMixerGroup("AmbientIn/CommonAmbInEffects");
		this.CommonAmbientOutEffectsMixer = this.FindMixerGroup("AmbientOut/CommonAmbOutEffects");
		this.CommonAmbientEffectsMixer = this.FindMixerGroup("Ambient/AmbCommonEffects");
		this.ClientPlayerSpeechMixer = this.FindMixerGroup("ClientPlayer/ClientPlayerSpeech");
		this.ClientPlayerMovementMixer = this.FindMixerGroup("ClientPlayer/ClientPlayerMovement");
		this.ObservedPlayerSpeechMixer = this.FindMixerGroup("ObservedPlayer/ObservedPlayerSpeech");
		this.ObservedPlayerMovementMixer = this.FindMixerGroup("ObservedPlayer/ObservedPlayerMovement");
		this.EnvNatureSoundsGroup = this.FindMixerGroup("Main/Environment/NatureSounds");
		this.EnvTechnicalSoundsGroup = this.FindMixerGroup("Main/Environment/TechnicalSounds");
		this.VehicleOutMixer = this.FindMixerGroup("Main/Environment/TechnicalSounds/Vehicles/VehicleOut");
		this.VehicleInMixer = this.FindMixerGroup("Main/Environment/TechnicalSounds/Vehicles/VehicleIn");
		this.WorldMixer = this.FindMixerGroup("World");
	}

	// Token: 0x06003BCF RID: 15311 RVA: 0x0035FBD8 File Offset: 0x0035DDD8
	public void method_5()
	{
		AudioGroupPreset preset = BetterAudio.smethod_0("Character");
		AudioGroupPreset preset2 = BetterAudio.smethod_0("Collisions");
		AudioGroupPreset preset3 = BetterAudio.smethod_0("Distant");
		AudioGroupPreset preset4 = BetterAudio.smethod_0("Environment");
		AudioGroupPreset preset5 = BetterAudio.smethod_0("Gunshots");
		AudioGroupPreset preset6 = BetterAudio.smethod_0("Grenades");
		AudioGroupPreset preset7 = BetterAudio.smethod_0("Impacts");
		AudioGroupPreset preset8 = BetterAudio.smethod_0("Speech");
		AudioGroupPreset preset9 = BetterAudio.smethod_0("Weaponary");
		AudioGroupPreset preset10 = BetterAudio.smethod_0("NonspatialBypass");
		AudioGroupPreset preset11 = BetterAudio.smethod_0("Nonspatial");
		AudioGroupPreset preset12 = BetterAudio.smethod_0("Voip");
		AudioGroupPreset preset13 = BetterAudio.smethod_0("Windows");
		AudioGroupPreset preset14 = BetterAudio.smethod_0("Lamp");
		AudioGroupPreset preset15 = BetterAudio.smethod_0("InteractiveObjects");
		AudioGroupPreset preset16 = BetterAudio.smethod_0("PropagatedExclusive");
		AudioGroupPreset preset17 = BetterAudio.smethod_0("LightOcclusion");
		this.SourceGroups = new BetterAudio.IAudioSourceGroups[Enum.GetValues(typeof(BetterAudio.AudioSourceGroupType)).Length];
		AudioMixerGroup veryStandartMixerGroup = this.VeryStandartMixerGroup;
		this.SourceGroups[0] = this.method_6<ReverbSuperSource>(this.GunshotMixerGroup, this.gameObject_6, preset5);
		this.SourceGroups[11] = this.method_6<SuperSourceDistant>(this.GunshotMixerGroup, this.gameObject_5, preset6);
		this.SourceGroups[1] = this.method_6<ReverbSimpleSource>(this.GunsInstrumentalMixer, this.gameObject_3, preset9);
		this.SourceGroups[2] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset7);
		this.SourceGroups[3] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset);
		this.SourceGroups[4] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset4);
		this.SourceGroups[5] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset2);
		this.SourceGroups[6] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset8);
		this.SourceGroups[7] = this.method_6<SuperSourceDistant>(veryStandartMixerGroup, this.gameObject_5, preset3);
		this.SourceGroups[8] = new BetterAudio.GClass886<SimpleSource>(this.NonSpatialBypassMixer, this.gameObject_1, preset10);
		this.SourceGroups[9] = new BetterAudio.GClass887<SimpleSource>(veryStandartMixerGroup, this.gameObject_1, preset11, false);
		this.SourceGroups[10] = this.method_6<SimpleSource>(this.VoipMixer, this.gameObject_3, preset12);
		this.SourceGroups[12] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset13);
		this.SourceGroups[13] = this.method_6<ReverbSimpleSource>(this.VehicleInSpeechMixer, this.gameObject_3, preset8);
		this.SourceGroups[14] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset14);
		this.SourceGroups[15] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset15);
		this.SourceGroups[16] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset4);
		this.SourceGroups[17] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset16);
		this.SourceGroups[18] = this.method_6<ReverbSimpleSource>(veryStandartMixerGroup, this.gameObject_3, preset17);
	}

	// Token: 0x06003BD0 RID: 15312 RVA: 0x0035FEB8 File Offset: 0x0035E0B8
	public static AudioGroupPreset smethod_0(string groupName)
	{
		AudioGroupPreset audioGroupPreset = GClass861.Load<AudioGroupPreset>("Audio/AudioGroupPresets/" + groupName);
		audioGroupPreset.DirectBinaural = true;
		try
		{
			GClass1096 audioSettings = Singleton<GClass1706>.Instance.AudioSettings;
			GClass1096.GClass1098 gclass;
			if (audioSettings.TryGetPreset((int)audioGroupPreset.Type, out gclass))
			{
				audioGroupPreset.OverallVolume = gclass.OverallVolume;
				audioGroupPreset.DisableBinauralByDist = gclass.DisabledBinauralByDistance;
				audioGroupPreset.HeightDiffToAllowBinaural = gclass.HeightToAllowBinaural;
				audioGroupPreset.AngleToAllowBinaural = gclass.AngleToAllowBinaural;
				audioGroupPreset.EnableBinauralDist = gclass.DistanceToAllowBinaural;
			}
			string json;
			if (audioSettings.MetaXRPluginSettings.TryGetSettingsForGroup(audioGroupPreset.Type, out json))
			{
				audioGroupPreset.acousticSettings.ApplyFromJson(json);
			}
		}
		catch (Exception arg)
		{
			GClass722.Instance.LogError(string.Format("Failed to load settings from backend for : {0}, load default values? ex: {1}", groupName, arg), Array.Empty<object>());
		}
		BetterAudio.dictionary_0[audioGroupPreset.Type] = audioGroupPreset;
		return audioGroupPreset;
	}

	// Token: 0x06003BD1 RID: 15313 RVA: 0x0019F26F File Offset: 0x0019D46F
	public BetterAudio.IAudioSourceGroups method_6<T>(AudioMixerGroup mixerGroup, GameObject sourcePrefab, AudioGroupPreset preset) where T : BetterSource
	{
		return new BetterAudio.Class510<T>(mixerGroup, sourcePrefab, preset);
	}

	// Token: 0x06003BD2 RID: 15314 RVA: 0x0019F279 File Offset: 0x0019D479
	public AudioMixerGroup FindMixerGroup(string groupName)
	{
		return this.Master.FindMatchingGroups(groupName).First<AudioMixerGroup>();
	}

	// Token: 0x06003BD3 RID: 15315 RVA: 0x0035FF98 File Offset: 0x0035E198
	public void EnableAllSpatialization(bool val)
	{
		if (this.SourceGroups == null)
		{
			return;
		}
		foreach (BetterAudio.IAudioSourceGroups audioSourceGroups in this.SourceGroups)
		{
			if (audioSourceGroups == null || audioSourceGroups.Preset == null)
			{
				return;
			}
			audioSourceGroups.Preset.SteamSpatialize = val;
			audioSourceGroups.RefreshSourceSettings();
		}
	}

	// Token: 0x06003BD4 RID: 15316 RVA: 0x0035FFEC File Offset: 0x0035E1EC
	public void EnableAllBinaural(bool val)
	{
		if (this.SourceGroups == null)
		{
			return;
		}
		foreach (BetterAudio.IAudioSourceGroups audioSourceGroups in this.SourceGroups)
		{
			if (audioSourceGroups == null || audioSourceGroups.Preset == null)
			{
				return;
			}
			if (!audioSourceGroups.Preset.DirectBinaural || val)
			{
				audioSourceGroups.Preset.DirectBinaural = val;
				audioSourceGroups.RefreshSourceSettings();
			}
		}
	}

	// Token: 0x06003BD5 RID: 15317 RVA: 0x0019F28C File Offset: 0x0019D48C
	public void LoadSoundBundles()
	{
		this.MiscCollisionSounds = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/audio/prefabs/shells/weaponsounds.bundle");
		this.ItemDropSounds = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/audio/prefabs/items/itemdropsounds.bundle");
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x00360050 File Offset: 0x0035E250
	public void SetProtagonist(Player player)
	{
		this.ListenerPlayer = player;
		this.skillBuffClass = player.Skills.PerceptionHearing;
		this.skillClass = player.Skills.Perception;
		this.action_4 = this.skillClass.SkillLevelChanged.Subscribe(new Action(this.InvokeProtagonistAction));
		Action<Player> action = this.action_2;
		if (action != null)
		{
			action(player);
		}
		this.ListenerTransform = Singleton<AudioListenerConsistencyManager>.Instance.transform;
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x0019F2B8 File Offset: 0x0019D4B8
	public void UnsubscribeProtagonist()
	{
		if (this.skillClass != null)
		{
			this.action_4();
			this.skillClass = null;
			this.action_1 = null;
			this.ListenerPlayer = null;
		}
	}

	// Token: 0x06003BD8 RID: 15320 RVA: 0x0019F2E2 File Offset: 0x0019D4E2
	public void InvokeProtagonistAction()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x003600CC File Offset: 0x0035E2CC
	[CanBeNull]
	public GClass890 BorrowWeaponAudioQueue(BetterAudio.AudioSourceGroupType groupType)
	{
		BetterAudio.GClass887<ReverbSuperSource> gclass = this.SourceGroups[(int)groupType] as BetterAudio.GClass887<ReverbSuperSource>;
		BetterSource betterSource = (gclass != null) ? gclass.BorrowSource(true, true) : null;
		if (betterSource == null)
		{
			return null;
		}
		BetterSource betterSource2 = gclass.BorrowSource(true, true);
		if (betterSource2 == null)
		{
			betterSource.Release();
			return null;
		}
		GClass890 @object = this.gclass944_0.GetObject();
		@object.Initialize(betterSource as ReverbSuperSource, betterSource2 as ReverbSuperSource);
		this.list_0.Add(@object);
		return @object;
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x00360148 File Offset: 0x0035E348
	public void ReleaseQueue(GClass888 queue)
	{
		foreach (BetterSource betterSource in queue.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.Release();
			}
		}
		if (queue is GClass890)
		{
			this.gclass944_0.PutObject(queue as GClass890);
		}
		this.list_0.Remove(queue);
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x0019F2F4 File Offset: 0x0019D4F4
	public void ReleaseQueueDelayed(GClass888 queue, double delay)
	{
		if (delay <= 0.0)
		{
			this.ReleaseQueue(queue);
			return;
		}
		base.StartCoroutine(this.method_7(queue, delay));
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x0019F319 File Offset: 0x0019D519
	public IEnumerator method_7(GClass888 queue, double delay)
	{
		BetterAudio.Class515 @class = new BetterAudio.Class515(0);
		@class.betterAudio_0 = this;
		@class.queue = queue;
		@class.delay = delay;
		return @class;
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x003601A4 File Offset: 0x0035E3A4
	public void TransitToEnvironment(EnvironmentType environment)
	{
		int num = (environment == EnvironmentType.Outdoor) ? 0 : 1;
		float timeToReach = (environment == EnvironmentType.Outdoor) ? 0.5f : 0.1f;
		this.Snapshots[num].TransitionTo(timeToReach);
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x0019F336 File Offset: 0x0019D536
	public void TransitToEnvironment(EnvironmentType environment, float transitionTime)
	{
		this.Snapshots[(environment == EnvironmentType.Outdoor) ? 0 : 1].TransitionTo(transitionTime);
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x0019F34C File Offset: 0x0019D54C
	public void RegisterVolume(BetterPropagationVolume volume)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.RegisterVolume(volume);
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x0019F35E File Offset: 0x0019D55E
	public void RemoveVolume(BetterPropagationVolume volume)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.RemoveVolume(volume);
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x0019F370 File Offset: 0x0019D570
	public void RegisterGroup(BetterPropagationGroups group)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.RegisterGroup(group);
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x003601D8 File Offset: 0x0035E3D8
	[ContextMenu("погнали ёбанарот")]
	public void RegisterAllVolumes()
	{
		foreach (BetterPropagationVolume volume in UnityEngine.Object.FindObjectsOfType<BetterPropagationVolume>())
		{
			GClass1125 instance = Singleton<GClass1125>.Instance;
			if (instance != null)
			{
				instance.RegisterVolume(volume);
			}
		}
	}

	// Token: 0x06003BE3 RID: 15331 RVA: 0x0019F382 File Offset: 0x0019D582
	public List<BetterPropagationVolume> GetVolumesByPosition(Vector3 position)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return null;
		}
		return instance.GetVolumesByPosition(position);
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x0019F395 File Offset: 0x0019D595
	public BetterPropagationVolume GetVolumeByPosition(Vector3 position)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return null;
		}
		return instance.GetVolumeByPosition(position);
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
	public List<BetterPropagationVolume> GetAdjustedAndIsolatedVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
	{
		GClass1125 instance = Singleton<GClass1125>.Instance;
		if (instance == null)
		{
			return null;
		}
		return instance.GetAdjustedAndIsolatedVolumes(position, volumesBuffer);
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x0019F3BC File Offset: 0x0019D5BC
	public bool IsSourcesInDifferentVolume(Vector3 firstSourcePos, Vector3 secondSourcePos)
	{
		return Singleton<GClass1125>.Instance.IsPositionsInDifferentVolume(firstSourcePos, secondSourcePos);
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x00360210 File Offset: 0x0035E410
	public void StartTinnitusEffect(float time, AudioClip clip = null)
	{
		bool flag = this.float_2 > Time.time;
		this.float_1 = Mathf.Max(15f, time * 2f);
		this.float_2 = this.float_1 + Time.time;
		if (!flag)
		{
			base.StartCoroutine(this.method_8(clip));
		}
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x0019F3CA File Offset: 0x0019D5CA
	public void TogglePauseTinnitusEffect(bool pause)
	{
		this.bool_0 = pause;
		if (!pause && this.action_3 != null)
		{
			this.action_3();
			this.action_3 = null;
		}
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x0019F3F0 File Offset: 0x0019D5F0
	public IEnumerator method_8(AudioClip clip)
	{
		BetterSource source = this.GetSource(BetterAudio.AudioSourceGroupType.Speech, true, true);
		AudioMixerGroup outputAudioMixerGroup = source.source1.outputAudioMixerGroup;
		source.source1.outputAudioMixerGroup = this.MasterMixerGroup;
		bool enableSpatialization = source.EnableSpatialization;
		source.EnableSpatialization = false;
		source.source1.spatialBlend = 0f;
		source.source1.clip = clip;
		source.source1.loop = true;
		float num;
		this.Master.GetFloat(this.AudioMixerData.MainMixerVolume, out num);
		float tinnitusEffectSpeedMultiplier = EFTHardSettings.Instance.TinnitusEffectSpeedMultiplier;
		source.source1.Play();
		while (Time.time < this.float_2)
		{
			float num2 = 1f - (this.float_2 - Time.time) / this.float_1;
			float value = EFTHardSettings.Instance.TinnitusLowpas.Evaluate(tinnitusEffectSpeedMultiplier * num2);
			float num3 = EFTHardSettings.Instance.MainChannelLevel.Evaluate(tinnitusEffectSpeedMultiplier * num2);
			float value2 = this.CurrentHeadphonesTemplate.DryVolume + num3;
			float value3 = num + num3;
			source.source1.volume = EFTHardSettings.Instance.TinnitusSound.Evaluate(num2);
			this.Master.SetFloat(this.AudioMixerData.GunsMixerVolume, value2);
			this.Master.SetFloat(this.AudioMixerData.GunsMixerTinnitusSendLevel, value);
			this.Master.SetFloat(this.AudioMixerData.MainMixerTinnitusSendLevel, value);
			this.Master.SetFloat(this.AudioMixerData.MainMixerVolume, value3);
			yield return null;
		}
		source.source1.loop = false;
		this.Master.SetFloat(this.AudioMixerData.GunsMixerVolume, this.CurrentHeadphonesTemplate.DryVolume);
		this.Master.SetFloat(this.AudioMixerData.MainMixerVolume, 0f);
		this.Master.SetFloat(this.AudioMixerData.GunsMixerTinnitusSendLevel, -80f);
		this.Master.SetFloat(this.AudioMixerData.MainMixerTinnitusSendLevel, -80f);
		source.source1.outputAudioMixerGroup = outputAudioMixerGroup;
		source.EnableSpatialization = enableSpatialization;
		source.source1.Stop();
		source.Release();
		yield return null;
		yield break;
	}

	// Token: 0x06003BEA RID: 15338 RVA: 0x00360264 File Offset: 0x0035E464
	public void PlayNonspatial(AudioClip clip, BetterAudio.AudioSourceGroupType sourceGroup, float panStereo = 0f, float volume = 1f, AudioMixerGroup forcedGroup = null)
	{
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)sourceGroup];
		BetterSource betterSource = audioSourceGroups.BorrowSource(true, true);
		if (betterSource == null)
		{
			return;
		}
		betterSource.Position = this.ListenerTransform.position;
		AudioMixerGroup mixerGroup = (forcedGroup == null) ? audioSourceGroups.MixerGroup : forcedGroup;
		betterSource.EnableStereo(true);
		betterSource.SetMixerGroup(mixerGroup);
		betterSource.SetBaseVolume(volume);
		betterSource.SetRolloff(audioSourceGroups.Preset.DefaultMaxDistance);
		betterSource.source1.panStereo = panStereo;
		betterSource.Play(clip, null, 1f, volume, true, true);
		double dspTime = AudioSettings.dspTime;
		this.gclass952_0.Add(dspTime, dspTime + (double)clip.length, betterSource);
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x00360314 File Offset: 0x0035E514
	public BetterSource PlayAtPoint(Vector3 position, AudioClip clip, float distance, BetterAudio.AudioSourceGroupType sourceGroup, int rolloff, float volume = 1f, EOcclusionTest occlusionTest = EOcclusionTest.None, AudioMixerGroup forceMixerGroup = null, bool forceStereo = false)
	{
		if (distance > (float)rolloff)
		{
			return null;
		}
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)sourceGroup];
		BetterSource betterSource = audioSourceGroups.BorrowSource(true, true);
		if (betterSource == null)
		{
			return null;
		}
		betterSource.Position = position;
		betterSource.SetRolloff((float)rolloff);
		betterSource.SetPriority(Mathf.Clamp((int)distance * 2, 64, 128));
		betterSource.ResetOcclusion();
		AudioMixerGroup mixerGroup = (forceMixerGroup != null) ? forceMixerGroup : audioSourceGroups.MixerGroup;
		betterSource.SetMixerGroup(mixerGroup);
		betterSource.Play(clip, null, 1f, volume, forceStereo, true);
		if (occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(betterSource, occlusionTest, default(Vector3));
		}
		double dspTime = AudioSettings.dspTime;
		float num = Math.Max(clip.length, 1f);
		this.gclass952_0.Add(dspTime, dspTime + (double)num, betterSource);
		return betterSource;
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x003603F0 File Offset: 0x0035E5F0
	public bool TryPlayAtPoint(out BetterSource source, Vector3 position, AudioClip clip, BetterAudio.AudioSourceGroupType sourceGroup, int rolloff, float volume = 1f, EOcclusionTest occlusionTest = EOcclusionTest.None, AudioMixerGroup forceMixerGroup = null, bool spatialize = true, bool oneShot = true, bool autoReleaseSource = true, bool enabledHighPassFilter = true)
	{
		source = this.PlayAtPoint(position, clip, sourceGroup, rolloff, volume, occlusionTest, forceMixerGroup, spatialize, oneShot, autoReleaseSource, enabledHighPassFilter);
		return source != null;
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x00360424 File Offset: 0x0035E624
	public BetterSource PlayAtPoint(Vector3 position, AudioClip clip, BetterAudio.AudioSourceGroupType sourceGroup, int rolloff, float volume = 1f, EOcclusionTest occlusionTest = EOcclusionTest.None, AudioMixerGroup forceMixerGroup = null, bool spatialize = true, bool oneShot = true, bool autoReleaseSource = true, bool enabledHighPassFilter = true)
	{
		float sqrDistanceToListener = GClass2313.GetSqrDistanceToListener(position);
		if (!GClass2313.IsInRange(sqrDistanceToListener, (float)rolloff))
		{
			return null;
		}
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)sourceGroup];
		BetterSource betterSource = audioSourceGroups.BorrowSource(true, true);
		if (betterSource == null)
		{
			return null;
		}
		int priority = this.gclass1180_0.CalculatePriority(sqrDistanceToListener, (float)rolloff);
		betterSource.SetPriority(priority);
		betterSource.Position = position;
		betterSource.SetRolloff((float)rolloff);
		betterSource.ResetOcclusion();
		AudioMixerGroup mixerGroup = (forceMixerGroup != null) ? forceMixerGroup : audioSourceGroups.MixerGroup;
		betterSource.SetMixerGroup(mixerGroup);
		betterSource.EnabledHighPassFilter(enabledHighPassFilter);
		betterSource.Play(clip, null, 1f, volume, !spatialize, oneShot);
		if (occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(betterSource, occlusionTest, default(Vector3));
		}
		if (autoReleaseSource)
		{
			float num = Math.Max(clip.length, 1f);
			double dspTime = AudioSettings.dspTime;
			this.gclass952_0.Add(dspTime, dspTime + (double)num, betterSource);
		}
		return betterSource;
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x00360520 File Offset: 0x0035E720
	public BetterSource PlayAtPointDelayed(Vector3 position, AudioClip clip, BetterAudio.AudioSourceGroupType sourceGroup, int rolloff, float volume = 1f, float delay = 0f, EOcclusionTest occlusionTest = EOcclusionTest.None, AudioMixerGroup forceMixerGroup = null, bool spatialize = true, bool oneShot = true)
	{
		BetterAudio.Class512 @class = new BetterAudio.Class512();
		@class.clip = clip;
		@class.volume = volume;
		@class.spatialize = spatialize;
		@class.oneShot = oneShot;
		@class.occlusionTest = occlusionTest;
		float sqrDistanceToListener = GClass2313.GetSqrDistanceToListener(position);
		if (!GClass2313.IsInRange(sqrDistanceToListener, (float)rolloff))
		{
			return null;
		}
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)sourceGroup];
		@class.source = audioSourceGroups.BorrowSource(true, true);
		if (@class.source == null)
		{
			return null;
		}
		int priority = this.gclass1180_0.CalculatePriority(sqrDistanceToListener, (float)rolloff);
		@class.source.SetPriority(priority);
		@class.source.Position = position;
		@class.source.SetRolloff((float)rolloff);
		@class.source.ResetOcclusion();
		AudioMixerGroup mixerGroup = (forceMixerGroup != null) ? forceMixerGroup : audioSourceGroups.MixerGroup;
		@class.source.SetMixerGroup(mixerGroup);
		if (delay > 0f)
		{
			@class.source.WaitSeconds(delay, new Action(@class.method_0));
		}
		else
		{
			@class.method_0();
		}
		double dspTime = AudioSettings.dspTime;
		this.gclass952_0.Add(dspTime, dspTime + (double)@class.clip.length + (double)delay, @class.source);
		return @class.source;
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x00360658 File Offset: 0x0035E858
	public BetterSource PlayAtPointDelayed(Vector3 position, SoundBank bank, BetterAudio.AudioSourceGroupType outputGroup, float distance, float delay, float volume = 1f, float bankBlendValue = -1f, EnvironmentType env = EnvironmentType.Outdoor, EOcclusionTest occlusionTest = EOcclusionTest.None, bool spatialize = false, AudioMixerGroup forceMixerGroup = null)
	{
		BetterAudio.Class513 @class = new BetterAudio.Class513();
		@class.spatialize = spatialize;
		@class.bank = bank;
		@class.occlusionTest = occlusionTest;
		if (distance > @class.bank.Rolloff)
		{
			return null;
		}
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)outputGroup];
		@class.clip1 = null;
		@class.clip2 = null;
		@class.balance = 1f;
		distance = ((bankBlendValue < 0f) ? distance : bankBlendValue);
		float num = @class.bank.PickClips(distance, ref @class.clip1, ref @class.clip2, ref @class.balance, env);
		@class.source = null;
		if (num > 0f)
		{
			@class.source = audioSourceGroups.BorrowSource(true, true);
			if (@class.source == null)
			{
				return null;
			}
			int priority = this.gclass1180_0.CalculatePriority(distance, @class.bank.Rolloff);
			@class.source.Position = position;
			@class.source.SetRolloff(@class.bank.Rolloff);
			@class.source.SetPriority(priority);
			@class.source.ResetOcclusion();
			AudioMixerGroup mixerGroup = (forceMixerGroup == null) ? audioSourceGroups.MixerGroup : forceMixerGroup;
			@class.source.SetMixerGroup(mixerGroup);
			@class.targetVolume = volume * @class.bank.RandomVolume;
			float randomPitch = @class.bank.RandomPitch;
			@class.source.SetPitch(randomPitch);
			num /= randomPitch;
			if (delay > 0f)
			{
				@class.source.WaitSeconds(delay, new Action(@class.method_0));
			}
			else
			{
				@class.method_0();
			}
			double dspTime = AudioSettings.dspTime;
			this.gclass952_0.Add(dspTime, dspTime + (double)num + (double)delay, @class.source);
		}
		return @class.source;
	}

	// Token: 0x06003BF0 RID: 15344 RVA: 0x00360818 File Offset: 0x0035EA18
	public BetterSource PlayAtPoint(Vector3 position, SoundBank bank, int outputGroup, float distance, float volume = 1f, float bankBlendValue = -1f, EnvironmentType env = EnvironmentType.Outdoor, EOcclusionTest occlusionTest = EOcclusionTest.None, bool oneShot = true, bool needUpdate = true, bool forceStereo = false)
	{
		if (distance > bank.Rolloff)
		{
			return null;
		}
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[outputGroup];
		AudioClip clip = null;
		AudioClip clip2 = null;
		float balance = 1f;
		float num = bank.PickClips((bankBlendValue < 0f) ? distance : bankBlendValue, ref clip, ref clip2, ref balance, env);
		BetterSource betterSource = null;
		if (num > 0f)
		{
			betterSource = audioSourceGroups.BorrowSource(true, needUpdate);
			if (betterSource == null)
			{
				return null;
			}
			betterSource.Position = position;
			betterSource.SetRolloff(bank.Rolloff);
			int priority = this.gclass1180_0.CalculatePriority(distance, bank.Rolloff);
			betterSource.SetPriority(priority);
			betterSource.ResetOcclusion();
			betterSource.SetMixerGroup(audioSourceGroups.MixerGroup);
			float volume2 = volume * bank.RandomVolume;
			float randomPitch = bank.RandomPitch;
			betterSource.SetPitch(randomPitch);
			num /= randomPitch;
			betterSource.Play(clip, clip2, balance, volume2, forceStereo, oneShot);
			if (!bank.IgnoreOcclusion && occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(betterSource, occlusionTest, default(Vector3));
			}
			double dspTime = AudioSettings.dspTime;
			float num2 = Math.Max(num, 1f);
			this.gclass952_0.Add(dspTime, dspTime + (double)num2, betterSource);
		}
		return betterSource;
	}

	// Token: 0x06003BF1 RID: 15345 RVA: 0x00360960 File Offset: 0x0035EB60
	public BetterSource PlayAtPoint(Vector3 position, SoundBank bank, float distance, float volume = 1f, float bankBlendValue = -1f, EnvironmentType env = EnvironmentType.Outdoor, EOcclusionTest occlusionTest = EOcclusionTest.None, bool oneShot = true, bool needUpdate = false)
	{
		return this.PlayAtPoint(position, bank, (int)bank.SourceType, distance, volume, bankBlendValue, env, occlusionTest, oneShot, needUpdate, false);
	}

	// Token: 0x06003BF2 RID: 15346 RVA: 0x0036098C File Offset: 0x0035EB8C
	public BetterSource PlayAtPointDistant(Vector3 position, SoundBank bank, float distance, float volume = 1f, float spatialBlend = 1f, EnvironmentType env = EnvironmentType.Outdoor, EOcclusionTest occlusionTest = EOcclusionTest.None, AudioMixerGroup forceGroup = null, bool needUpdate = true)
	{
		if (distance > bank.Rolloff)
		{
			return null;
		}
		BetterAudio.AudioSourceGroupType audioSourceGroupType = (bank.SourceType == BetterAudio.AudioSourceGroupType.Distant || bank.SourceType == BetterAudio.AudioSourceGroupType.Grenades) ? bank.SourceType : BetterAudio.AudioSourceGroupType.Distant;
		BetterAudio.IAudioSourceGroups audioSourceGroups = this.SourceGroups[(int)audioSourceGroupType];
		AudioClip clip = null;
		AudioClip clip2 = null;
		float balance = 1f;
		float num = bank.PickClips(distance, ref clip, ref clip2, ref balance, env);
		if (num <= 0f)
		{
			return null;
		}
		SuperSourceDistant superSourceDistant = (SuperSourceDistant)audioSourceGroups.BorrowSource(true, needUpdate);
		if (superSourceDistant == null)
		{
			return null;
		}
		superSourceDistant.ResetOcclusion();
		AudioMixerGroup mixerGroup = (forceGroup != null) ? forceGroup : this.SourceGroups[(int)bank.SourceType].MixerGroup;
		if (volume <= 0f)
		{
			superSourceDistant.Release();
			return null;
		}
		superSourceDistant.SetMixerGroup(mixerGroup);
		superSourceDistant.SetRolloff(bank.Rolloff);
		superSourceDistant.Position = position;
		float num2 = distance / 340f;
		superSourceDistant.Delay = num2;
		superSourceDistant.SpatialBlend = spatialBlend;
		float volume2 = volume * bank.RandomVolume;
		float randomPitch = bank.RandomPitch;
		num /= randomPitch;
		superSourceDistant.SetPitch(randomPitch);
		superSourceDistant.Play(clip, clip2, balance, volume2, false, true);
		if (occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(superSourceDistant, occlusionTest, default(Vector3));
		}
		double dspTime = AudioSettings.dspTime;
		float num3 = Math.Max(num, 1f);
		this.gclass952_0.Add(dspTime, dspTime + (double)num3 + (double)num2, superSourceDistant);
		return superSourceDistant;
	}

	// Token: 0x06003BF3 RID: 15347 RVA: 0x00360B08 File Offset: 0x0035ED08
	public bool LimitedPlay(out BetterSource source, Vector3 position, SoundBank bank, float distance, Vector2 gagRadius, float chokeTime, float volume = 1f, float bankBlendValue = -1f, EnvironmentType env = EnvironmentType.Outdoor, EOcclusionTest occlusionTest = EOcclusionTest.None, string key = "", bool needUpdate = true, bool oneShot = true)
	{
		source = null;
		if (distance > bank.Rolloff)
		{
			return false;
		}
		key = (key.IsNullOrEmpty<char>() ? bank.name : key);
		if (!this.gclass896_0.CheckGagsLimit(position, this.ListenerTransform.position, distance * distance, key))
		{
			return false;
		}
		this.gclass896_0.InitGag(position, bank.ClipLength, bank.Rolloff, chokeTime, gagRadius, key);
		source = this.PlayAtPoint(position, bank, distance, volume, bankBlendValue, env, occlusionTest, oneShot, needUpdate);
		return source != null;
	}

	// Token: 0x06003BF4 RID: 15348 RVA: 0x00360BA0 File Offset: 0x0035EDA0
	public void LimitedPlayNonSpatial(AudioClip clip, Vector2 gagRadius, float chokeTime, BetterAudio.AudioSourceGroupType sourceGroup, float volume = 1f, float panStereo = 0f, string key = "")
	{
		Vector3 position = this.ListenerTransform.position;
		if (!this.gclass896_0.CheckGagsLimit(position, position, 0f, key))
		{
			return;
		}
		this.gclass896_0.InitGag(position, clip.length, 0f, chokeTime, gagRadius, key);
		this.PlayNonspatial(clip, sourceGroup, panStereo, volume, null);
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x00360BFC File Offset: 0x0035EDFC
	public void PlayDropItem(BaseBallistic.ESurfaceSound surfaceSound, EItemDropSoundType dropSoundType, Vector3 position, float energy)
	{
		SoundBank soundBank = this.ItemDropSounds.GetSoundBank(surfaceSound, dropSoundType);
		if (soundBank != null)
		{
			float volume = (float)Math.Round((double)this.ItemDropSounds.EnergyToVolumeCurve.Evaluate(energy), 2);
			float distance = CameraClass.Instance.Distance(position);
			this.PlayAtPoint(position, soundBank, distance, volume, -1f, EnvironmentType.Outdoor, EOcclusionTest.OneShotPropagation, true, false);
		}
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x00360C5C File Offset: 0x0035EE5C
	public void PlayDropItem(SoundBank bank, Vector3 position, float energy)
	{
		if (bank != null)
		{
			float volume = (float)Math.Round((double)this.ItemDropSounds.EnergyToVolumeCurve.Evaluate(energy), 2);
			float distance = CameraClass.Instance.Distance(position);
			this.PlayAtPoint(position, bank, distance, volume, -1f, EnvironmentType.Outdoor, EOcclusionTest.OneShotPropagation, true, false);
		}
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x0019F406 File Offset: 0x0019D606
	public void PrecacheGag(string chokeKey)
	{
		this.gclass896_0.PrecacheGag(chokeKey);
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x0019F414 File Offset: 0x0019D614
	public bool TryGetGroupPreset(BetterAudio.AudioSourceGroupType groupType, out AudioGroupPreset preset)
	{
		return BetterAudio.dictionary_0.TryGetValue(groupType, out preset);
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x00360CAC File Offset: 0x0035EEAC
	[CanBeNull]
	public T CreateBetterSource<T>(AudioSource parentSource, BetterAudio.AudioSourceGroupType groupType, bool enabledLowpass = true, bool enabledHighpass = true) where T : BetterSource
	{
		AudioGroupPreset audioGroupPreset;
		if (!this.TryGetGroupPreset(groupType, out audioGroupPreset))
		{
			Debug.LogError(string.Format("Failed to initialize source with type : {0}, preset not found", groupType));
			return default(T);
		}
		parentSource.gameObject.GetOrAddComponent<AudioLowPassFilter>().enabled = enabledLowpass;
		parentSource.gameObject.GetOrAddComponent<AudioHighPassFilter>().enabled = enabledHighpass;
		parentSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, audioGroupPreset.SoundRolloff);
		parentSource.SetCustomCurve(AudioSourceCurveType.Spread, audioGroupPreset.SpreadCurve);
		parentSource.gameObject.GetOrAddComponent<AudioBuiltinEQFilter>();
		T orAddComponent = parentSource.gameObject.GetOrAddComponent<T>();
		orAddComponent.Init();
		orAddComponent.SetPreset(audioGroupPreset);
		orAddComponent.SetBaseVolume(1f);
		orAddComponent.SetMixerGroup(this.SourceGroups[(int)groupType].MixerGroup);
		orAddComponent.ReleaseListener = this.gclass894_0;
		return orAddComponent;
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x00360D88 File Offset: 0x0035EF88
	[CanBeNull]
	public T CreateBetterSourceWithParentSettings<T>(AudioSource parentSource, BetterAudio.AudioSourceGroupType groupType, bool enabledLowpass = true, bool enabledHighpass = true) where T : BetterSource
	{
		bool spatialize = parentSource.spatialize;
		float maxDistance = parentSource.maxDistance;
		AnimationCurve customCurve = parentSource.GetCustomCurve(AudioSourceCurveType.CustomRolloff);
		AnimationCurve customCurve2 = parentSource.GetCustomCurve(AudioSourceCurveType.Spread);
		float volume = parentSource.volume;
		T t = this.CreateBetterSource<T>(parentSource, groupType, enabledLowpass, enabledHighpass);
		parentSource.rolloffMode = AudioRolloffMode.Custom;
		parentSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, customCurve);
		parentSource.SetCustomCurve(AudioSourceCurveType.Spread, customCurve2);
		t.SetMixerGroup(parentSource.outputAudioMixerGroup);
		t.SetRolloff(maxDistance);
		t.SetBaseVolume(volume);
		t.EnableSpatialization = spatialize;
		return t;
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x0019F422 File Offset: 0x0019D622
	public BetterSource GetSource(SoundBank bank, bool activateSource = true)
	{
		return this.GetSource(bank.SourceType, activateSource, true);
	}

	// Token: 0x06003BFC RID: 15356 RVA: 0x0019F432 File Offset: 0x0019D632
	public void AddToAudioSourceQueue(GClass952.GInterface48 queueItem, double endTime)
	{
		this.gclass952_0.Add(AudioSettings.dspTime, endTime, queueItem);
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x0019F446 File Offset: 0x0019D646
	public void RemoveFromAudioSourceQueue(GClass952.GInterface48 queueItem)
	{
		this.gclass952_0.Remove(queueItem);
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x0019F455 File Offset: 0x0019D655
	[CanBeNull]
	public BetterSource GetSource(BetterAudio.AudioSourceGroupType sourceType, bool activateSource = true, bool needUpdate = true)
	{
		return this.SourceGroups[(int)sourceType].BorrowSource(activateSource, needUpdate);
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x00360E14 File Offset: 0x0035F014
	public void FadeMixerVolume(string mixerKey, float endValDb, float seconds, bool force = false)
	{
		BetterAudio.Class514 @class = new BetterAudio.Class514();
		@class.betterAudio_0 = this;
		@class.mixerKey = mixerKey;
		float num;
		if (!this.Master.GetFloat(@class.mixerKey, out num))
		{
			Debug.LogError(@class.mixerKey + " is not found");
			return;
		}
		if (force)
		{
			Tweener tweener = BetterAudio.tweener_0;
			if (tweener != null)
			{
				tweener.Kill(false);
			}
		}
		else
		{
			Tweener tweener2 = BetterAudio.tweener_0;
			if (tweener2 != null)
			{
				tweener2.WaitForKill();
			}
		}
		BetterAudio.tweener_0 = DOTween.To(new DOGetter<float>(@class.method_0), new DOSetter<float>(@class.method_1), endValDb, seconds);
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x00360EAC File Offset: 0x0035F0AC
	public void FadeInVolumeBeforeRaid(float seconds)
	{
		this.FadeMixerVolume(this.AudioMixerData.MainMixerVolume, 0f, seconds, false);
		this.FadeMixerVolume(this.AudioMixerData.InGameVolumeMixer, 0f, seconds, false);
		this.FadeMixerVolume(this.AudioMixerData.MusicVolumeMixer, -80f, seconds, false);
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x00360F04 File Offset: 0x0035F104
	public void FadeOutVolumeAfterRaid()
	{
		int musicVolumeValue = Singleton<SharedGameSettingsClass>.Instance.Sound.Settings.MusicVolumeValue;
		this.FadeMixerVolume(this.AudioMixerData.MainMixerVolume, -80f, 0f, false);
		this.FadeMixerVolume(this.AudioMixerData.InGameVolumeMixer, -80f, 0f, false);
		this.FadeMixerVolume(this.AudioMixerData.MusicVolumeMixer, (float)musicVolumeValue, 0f, false);
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x00360F78 File Offset: 0x0035F178
	public void ToggleNarrate(bool inScene, float seconds = 1f)
	{
		int musicVolumeValue = Singleton<SharedGameSettingsClass>.Instance.Sound.Settings.MusicVolumeValue;
		this.FadeMixerVolume(this.AudioMixerData.MainMixerVolume, inScene ? 0f : -80f, seconds, false);
		this.FadeMixerVolume(this.AudioMixerData.InGameVolumeMixer, inScene ? 0f : -80f, seconds, false);
		this.FadeMixerVolume(this.AudioMixerData.MusicVolumeMixer, inScene ? -80f : ((float)musicVolumeValue), seconds, false);
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x0019F466 File Offset: 0x0019D666
	public void ForceSetCommonVolume(float valDb)
	{
		Tweener tweener = BetterAudio.tweener_0;
		if (tweener != null)
		{
			tweener.Kill(false);
		}
		this.Master.SetFloat(this.AudioMixerData.MainMixerVolume, valDb);
	}

	// Token: 0x06003C06 RID: 15366 RVA: 0x0019F4A8 File Offset: 0x0019D6A8
	[CompilerGenerated]
	public AudioMixerSnapshot method_9(string x)
	{
		return this.Master.FindSnapshot(x);
	}

	// Token: 0x0400313D RID: 12605
	public static bool IsInHideout;

	// Token: 0x0400313E RID: 12606
	[CompilerGenerated]
	private Action action_0 = new Action(BetterAudio.Class511.class511_0.method_0);

	// Token: 0x0400313F RID: 12607
	public const float FROM_OUT_TO_IN_TRANSITION_TIME = 0.1f;

	// Token: 0x04003140 RID: 12608
	public const float FROM_IN_TO_OUT_TRANSITION_TIME = 0.5f;

	// Token: 0x04003141 RID: 12609
	public const float SOUND_SPEED = 340f;

	// Token: 0x04003142 RID: 12610
	public const float MIN_RELEASE_TIME = 1f;

	// Token: 0x04003143 RID: 12611
	[CompilerGenerated]
	private AudioListener audioListener_0;

	// Token: 0x04003144 RID: 12612
	public WeaponSounds MiscCollisionSounds;

	// Token: 0x04003145 RID: 12613
	public ItemDropSounds ItemDropSounds;

	// Token: 0x04003146 RID: 12614
	private SkillManager.SkillBuffClass skillBuffClass = new SkillManager.SkillBuffClass
	{
		Value = 0f
	};

	// Token: 0x04003147 RID: 12615
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04003148 RID: 12616
	[CompilerGenerated]
	private Action<Player> action_2 = new Action<Player>(BetterAudio.Class511.class511_0.method_1);

	// Token: 0x04003149 RID: 12617
	private SkillClass skillClass;

	// Token: 0x0400314A RID: 12618
	private float float_0;

	// Token: 0x0400314B RID: 12619
	private GameObject gameObject_0;

	// Token: 0x0400314C RID: 12620
	private GameObject gameObject_1;

	// Token: 0x0400314D RID: 12621
	private GameObject gameObject_2;

	// Token: 0x0400314E RID: 12622
	private GameObject gameObject_3;

	// Token: 0x0400314F RID: 12623
	private GameObject gameObject_4;

	// Token: 0x04003150 RID: 12624
	private GameObject gameObject_5;

	// Token: 0x04003151 RID: 12625
	private GameObject gameObject_6;

	// Token: 0x04003152 RID: 12626
	private Coroutine coroutine_0;

	// Token: 0x04003153 RID: 12627
	private bool bool_0;

	// Token: 0x04003154 RID: 12628
	private Action action_3;

	// Token: 0x04003155 RID: 12629
	private readonly GClass952 gclass952_0 = new GClass952();

	// Token: 0x04003156 RID: 12630
	public BetterAudio.IAudioSourceGroups[] SourceGroups;

	// Token: 0x04003157 RID: 12631
	public AudioMixer Master;

	// Token: 0x04003158 RID: 12632
	public AudioMixerSnapshot[] Snapshots;

	// Token: 0x04003159 RID: 12633
	public AudioMixerGroup MasterMixerGroup;

	// Token: 0x0400315A RID: 12634
	public AudioMixerGroup GunshotOccludedMixerGroup;

	// Token: 0x0400315B RID: 12635
	public AudioMixerGroup SimpleOccludedMixerGroup;

	// Token: 0x0400315C RID: 12636
	public AudioMixerGroup MutedGroup;

	// Token: 0x0400315D RID: 12637
	public AudioMixerGroup UpperOccluded;

	// Token: 0x0400315E RID: 12638
	public AudioMixerGroup LowerOccluded;

	// Token: 0x0400315F RID: 12639
	public AudioMixerGroup GunshotMixerGroup;

	// Token: 0x04003160 RID: 12640
	public AudioMixerGroup GunsInstrumentalMixer;

	// Token: 0x04003161 RID: 12641
	public AudioMixerGroup VeryStandartMixerGroup;

	// Token: 0x04003162 RID: 12642
	public AudioMixerGroup SelfSpeechReverb;

	// Token: 0x04003163 RID: 12643
	public AudioMixerGroup OutEnvironment;

	// Token: 0x04003164 RID: 12644
	public AudioMixerGroup VoipMixer;

	// Token: 0x04003165 RID: 12645
	public AudioMixerGroup NonSpatialBypassMixer;

	// Token: 0x04003166 RID: 12646
	public AudioMixerGroup VehicleInSpeechMixer;

	// Token: 0x04003167 RID: 12647
	public AudioMixerGroup AmbientInMixer;

	// Token: 0x04003168 RID: 12648
	public AudioMixerGroup AmbientOutMixer;

	// Token: 0x04003169 RID: 12649
	public AudioMixerGroup CommonAmbientInEffectsMixer;

	// Token: 0x0400316A RID: 12650
	public AudioMixerGroup CommonAmbientOutEffectsMixer;

	// Token: 0x0400316B RID: 12651
	public AudioMixerGroup CommonAmbientEffectsMixer;

	// Token: 0x0400316C RID: 12652
	public AudioMixerGroup ClientPlayerMovementMixer;

	// Token: 0x0400316D RID: 12653
	public AudioMixerGroup ClientPlayerSpeechMixer;

	// Token: 0x0400316E RID: 12654
	public AudioMixerGroup ObservedPlayerMovementMixer;

	// Token: 0x0400316F RID: 12655
	public AudioMixerGroup ObservedPlayerSpeechMixer;

	// Token: 0x04003170 RID: 12656
	public AudioMixerGroup EnvNatureSoundsGroup;

	// Token: 0x04003171 RID: 12657
	public AudioMixerGroup EnvTechnicalSoundsGroup;

	// Token: 0x04003172 RID: 12658
	public AudioMixerGroup VehicleInMixer;

	// Token: 0x04003173 RID: 12659
	public AudioMixerGroup VehicleOutMixer;

	// Token: 0x04003174 RID: 12660
	public AudioMixerGroup WorldMixer;

	// Token: 0x04003175 RID: 12661
	private float float_1;

	// Token: 0x04003176 RID: 12662
	private float float_2;

	// Token: 0x04003177 RID: 12663
	private float float_3;

	// Token: 0x04003178 RID: 12664
	public int OcclusionMask;

	// Token: 0x04003179 RID: 12665
	public int OcclusionHighPolyMask;

	// Token: 0x0400317A RID: 12666
	private CancellationTokenSource cancellationTokenSource_0;

	// Token: 0x0400317B RID: 12667
	private readonly List<GClass888> list_0 = new List<GClass888>(15);

	// Token: 0x0400317C RID: 12668
	private readonly GClass944<GClass890> gclass944_0 = new GClass944<GClass890>(15, 3);

	// Token: 0x0400317D RID: 12669
	private static readonly Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupPreset> dictionary_0 = new Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupPreset>(GClass866<BetterAudio.AudioSourceGroupType>.Count);

	// Token: 0x0400317E RID: 12670
	private static Tweener tweener_0 = null;

	// Token: 0x0400317F RID: 12671
	private Action action_4;

	// Token: 0x04003180 RID: 12672
	private RaycastHit raycastHit_0;

	// Token: 0x04003181 RID: 12673
	private GClass2587 gclass2587_0;

	// Token: 0x04003182 RID: 12674
	private GClass1180 gclass1180_0 = new GClass1180(256, 128, 64);

	// Token: 0x04003183 RID: 12675
	private GClass894 gclass894_0 = new GClass894();

	// Token: 0x04003184 RID: 12676
	private GClass896 gclass896_0 = new GClass896();

	// Token: 0x04003185 RID: 12677
	private MetaXRPluginErrorChecker metaXRPluginErrorChecker_0;

	// Token: 0x04003186 RID: 12678
	private Action action_5;

	// Token: 0x04003187 RID: 12679
	[CompilerGenerated]
	private GClass1174 gclass1174_0;

	// Token: 0x04003188 RID: 12680
	[CompilerGenerated]
	private Player player_0;

	// Token: 0x04003189 RID: 12681
	[CompilerGenerated]
	private Transform transform_0;

	// Token: 0x0200246E RID: 9326
	public enum AudioSourceGroupType
	{
		// Token: 0x0400D7CD RID: 55245
		Gunshots,
		// Token: 0x0400D7CE RID: 55246
		Weaponry,
		// Token: 0x0400D7CF RID: 55247
		Impacts,
		// Token: 0x0400D7D0 RID: 55248
		Character,
		// Token: 0x0400D7D1 RID: 55249
		Environment,
		// Token: 0x0400D7D2 RID: 55250
		Collisions,
		// Token: 0x0400D7D3 RID: 55251
		Speech,
		// Token: 0x0400D7D4 RID: 55252
		Distant,
		// Token: 0x0400D7D5 RID: 55253
		NonspatialBypass,
		// Token: 0x0400D7D6 RID: 55254
		Nonspatial,
		// Token: 0x0400D7D7 RID: 55255
		Voip,
		// Token: 0x0400D7D8 RID: 55256
		Grenades,
		// Token: 0x0400D7D9 RID: 55257
		Windows,
		// Token: 0x0400D7DA RID: 55258
		VehicleInSpeech,
		// Token: 0x0400D7DB RID: 55259
		Lamp,
		// Token: 0x0400D7DC RID: 55260
		InteractiveObjects,
		// Token: 0x0400D7DD RID: 55261
		OutEnvironment,
		// Token: 0x0400D7DE RID: 55262
		PropagatedExclusive,
		// Token: 0x0400D7DF RID: 55263
		LightOcclusion
	}

	// Token: 0x0200246F RID: 9327
	public interface IAudioSourceGroups
	{
		// Token: 0x17002D40 RID: 11584
		// (get) Token: 0x06011405 RID: 70661
		AudioGroupPreset Preset { get; }

		// Token: 0x06011406 RID: 70662
		[CanBeNull]
		BetterSource BorrowSource(bool activateSource = true, bool needUpdate = true);

		// Token: 0x17002D41 RID: 11585
		// (get) Token: 0x06011407 RID: 70663
		// (set) Token: 0x06011408 RID: 70664
		AudioMixerGroup MixerGroup { get; set; }

		// Token: 0x06011409 RID: 70665
		void RefreshSourceSettings();

		// Token: 0x0601140A RID: 70666
		void SetSpatialize(bool val);
	}

	// Token: 0x02002470 RID: 9328
	public class GClass886<T> : BetterSource.GInterface35, BetterAudio.IAudioSourceGroups where T : BetterSource
	{
		// Token: 0x17002D42 RID: 11586
		// (get) Token: 0x0601140B RID: 70667 RVA: 0x0023353E File Offset: 0x0023173E
		// (set) Token: 0x0601140C RID: 70668 RVA: 0x00233546 File Offset: 0x00231746
		public AudioGroupPreset Preset { get; set; }

		// Token: 0x17002D43 RID: 11587
		// (get) Token: 0x0601140D RID: 70669 RVA: 0x0023354F File Offset: 0x0023174F
		// (set) Token: 0x0601140E RID: 70670 RVA: 0x00233557 File Offset: 0x00231757
		public AudioMixerGroup MixerGroup { get; set; }

		// Token: 0x0601140F RID: 70671 RVA: 0x006559A8 File Offset: 0x00653BA8
		public GClass886(AudioMixerGroup mixerGroup, GameObject prefab, AudioGroupPreset preset)
		{
			this.MixerGroup = mixerGroup;
			this.Preset = preset;
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.rolloffMode = AudioRolloffMode.Custom;
			component.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.Preset.SoundRolloff);
			component.spatialBlend = 0f;
			component.reverbZoneMix = 0f;
			component.SetCustomCurve(AudioSourceCurveType.Spread, this.Preset.SpreadCurve);
			component.outputAudioMixerGroup = this.MixerGroup;
			T t = gameObject.AddComponent<T>();
			t.Init();
			t.SetPreset(this.Preset);
			t.SetParent(MonoBehaviourSingleton<BetterAudio>.Instance.transform, false);
			t.SetPitch(1f);
			t.SetPriority(this.Preset.AudioSourcePriority);
			t.source1.loop = false;
			t.SetActive(false);
			this.Gparam_0 = t;
		}

		// Token: 0x06011410 RID: 70672 RVA: 0x00655AA4 File Offset: 0x00653CA4
		public BetterSource BorrowSource(bool activateSource = true, bool needUpdate = true)
		{
			this.Gparam_0.EnabledUpdate(needUpdate);
			this.Gparam_0.SetActive(activateSource);
			this.Gparam_0.ResetOcclusion();
			this.Gparam_0.ReleaseListener = this;
			return this.Gparam_0;
		}

		// Token: 0x06011411 RID: 70673 RVA: 0x00233560 File Offset: 0x00231760
		public void Release(BetterSource source)
		{
			this.Gparam_0.ReleaseListener = null;
			if (this.Gparam_0.source1.isPlaying)
			{
				return;
			}
			this.Gparam_0.SetActive(false);
		}

		// Token: 0x06011412 RID: 70674 RVA: 0x0023359C File Offset: 0x0023179C
		public void RefreshSourceSettings()
		{
		}

		// Token: 0x06011413 RID: 70675 RVA: 0x0023359E File Offset: 0x0023179E
		public void SetSpatialize(bool val)
		{
		}

		// Token: 0x0400D7E0 RID: 55264
		[NonSerialized]
		public T Gparam_0;

		// Token: 0x0400D7E1 RID: 55265
		[CompilerGenerated]
		[NonSerialized]
		public AudioGroupPreset AudioGroupPreset_0;

		// Token: 0x0400D7E2 RID: 55266
		[CompilerGenerated]
		[NonSerialized]
		public AudioMixerGroup AudioMixerGroup_0;
	}

	// Token: 0x02002471 RID: 9329
	public class GClass887<T> : BetterSource.GInterface35, BetterAudio.IAudioSourceGroups where T : BetterSource
	{
		// Token: 0x17002D44 RID: 11588
		// (get) Token: 0x06011414 RID: 70676 RVA: 0x002335A0 File Offset: 0x002317A0
		// (set) Token: 0x06011415 RID: 70677 RVA: 0x002335A8 File Offset: 0x002317A8
		public AudioGroupPreset Preset { get; set; }

		// Token: 0x17002D45 RID: 11589
		// (get) Token: 0x06011416 RID: 70678 RVA: 0x002335B1 File Offset: 0x002317B1
		// (set) Token: 0x06011417 RID: 70679 RVA: 0x002335B9 File Offset: 0x002317B9
		public AudioMixerGroup MixerGroup { get; set; }

		// Token: 0x17002D46 RID: 11590
		// (get) Token: 0x06011418 RID: 70680 RVA: 0x002335C2 File Offset: 0x002317C2
		public float Single_0
		{
			get
			{
				return this.Preset.SpatialBlend;
			}
		}

		// Token: 0x06011419 RID: 70681 RVA: 0x00655B00 File Offset: 0x00653D00
		public GClass887(AudioMixerGroup mixerGroup, GameObject prefab, AudioGroupPreset preset, bool spatialization = false)
		{
			this.MixerGroup = mixerGroup;
			this.Preset = preset;
			this.GameObject_0 = prefab;
			for (int i = 0; i < preset.PreCachedSourcesCount; i++)
			{
				T item = this.InstantiateNewSource(spatialization);
				this.Stack_0.Push(item);
			}
		}

		// Token: 0x0601141A RID: 70682 RVA: 0x00655B5C File Offset: 0x00653D5C
		public virtual T InstantiateNewSource(bool spatialization = false)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.GameObject_0);
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.rolloffMode = AudioRolloffMode.Custom;
			component.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.Preset.SoundRolloff);
			component.spatialBlend = this.Single_0;
			component.SetCustomCurve(AudioSourceCurveType.Spread, this.Preset.SpreadCurve);
			component.outputAudioMixerGroup = this.MixerGroup;
			T orAddComponent = gameObject.GetOrAddComponent<T>();
			orAddComponent.Init();
			orAddComponent.SetPreset(this.Preset);
			orAddComponent.SetParent(MonoBehaviourSingleton<BetterAudio>.Instance.transform, false);
			orAddComponent.SetPitch(1f);
			orAddComponent.SetPriority(this.Preset.AudioSourcePriority);
			orAddComponent.SetRolloff(this.Preset.DefaultMaxDistance);
			orAddComponent.SetMixerGroup(this.MixerGroup);
			orAddComponent.EnableSpatialization = spatialization;
			orAddComponent.SetActive(false);
			return orAddComponent;
		}

		// Token: 0x0601141B RID: 70683 RVA: 0x00655C58 File Offset: 0x00653E58
		public BetterSource BorrowSource(bool activateSource = true, bool needUpdate = true)
		{
			BetterSource betterSource;
			if (this.Stack_0.Count > 0)
			{
				betterSource = this.Stack_0.Pop();
			}
			else
			{
				if (this.Int_0 > this.Preset.SourcesCountLimit)
				{
					GClass722.Instance.LogWarn(string.Format("Instances of {0} over limit: {1}, instantiate new, total count: {2}", this.Preset.name, this.Preset.SourcesCountLimit, this.Int_0), Array.Empty<object>());
				}
				betterSource = this.InstantiateNewSource(false);
			}
			betterSource.ReleaseListener = this;
			betterSource.SetActive(activateSource);
			betterSource.SetBaseVolume(1f);
			betterSource.ResetOcclusion();
			betterSource.EnabledUpdate(needUpdate);
			return betterSource;
		}

		// Token: 0x0601141C RID: 70684 RVA: 0x002335CF File Offset: 0x002317CF
		public virtual void RefreshSourceSettings()
		{
		}

		// Token: 0x0601141D RID: 70685 RVA: 0x002335D1 File Offset: 0x002317D1
		public virtual void SetSpatialize(bool val)
		{
		}

		// Token: 0x0601141E RID: 70686 RVA: 0x00655D10 File Offset: 0x00653F10
		public virtual void Release(BetterSource source)
		{
			if (source == null)
			{
				Debug.Log("source == null");
				return;
			}
			if (!Singleton<BetterAudio>.Instantiated)
			{
				UnityEngine.Object.Destroy(source.gameObject);
				return;
			}
			source.ReleaseListener = null;
			source.Clear(this.Single_0, 1f);
			source.SetParent(MonoBehaviourSingleton<BetterAudio>.Instance.transform, false);
			source.SetActive(false);
			source.EnabledUpdate(true);
			this.Stack_0.Push(source as T);
		}

		// Token: 0x0400D7E3 RID: 55267
		[NonSerialized]
		public Stack<T> Stack_0 = new Stack<T>();

		// Token: 0x0400D7E4 RID: 55268
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D7E5 RID: 55269
		[NonSerialized]
		public GameObject GameObject_0;

		// Token: 0x0400D7E6 RID: 55270
		[CompilerGenerated]
		[NonSerialized]
		public AudioGroupPreset AudioGroupPreset_0;

		// Token: 0x0400D7E7 RID: 55271
		[CompilerGenerated]
		[NonSerialized]
		public AudioMixerGroup AudioMixerGroup_0;
	}

	// Token: 0x02002472 RID: 9330
	public class Class510<T> : BetterAudio.GClass887<T> where T : BetterSource
	{
		// Token: 0x0601141F RID: 70687 RVA: 0x002335D3 File Offset: 0x002317D3
		public Class510(AudioMixerGroup mixerGroup, GameObject prefab, AudioGroupPreset preset) : base(mixerGroup, prefab, preset, true)
		{
		}

		// Token: 0x06011420 RID: 70688 RVA: 0x00655D94 File Offset: 0x00653F94
		public override T InstantiateNewSource(bool spatialization = false)
		{
			T t = base.InstantiateNewSource(true);
			foreach (BaseSpatialAudioSource baseSpatialAudioSource in t.GetComponentsInChildren<BaseSpatialAudioSource>())
			{
				AudioSource component = baseSpatialAudioSource.GetComponent<AudioSource>();
				component.dopplerLevel = 0f;
				this.method_0(baseSpatialAudioSource, component);
				t.SetPreset(base.Preset);
				this.List_0.Add(baseSpatialAudioSource);
			}
			return t;
		}

		// Token: 0x06011421 RID: 70689 RVA: 0x00655E04 File Offset: 0x00654004
		public override void RefreshSourceSettings()
		{
			base.RefreshSourceSettings();
			foreach (BaseSpatialAudioSource baseSpatialAudioSource in this.List_0)
			{
				if (!(baseSpatialAudioSource == null))
				{
					this.method_0(baseSpatialAudioSource, baseSpatialAudioSource.GetComponent<AudioSource>());
				}
			}
		}

		// Token: 0x06011422 RID: 70690 RVA: 0x00655E70 File Offset: 0x00654070
		public override void SetSpatialize(bool val)
		{
			foreach (BaseSpatialAudioSource baseSpatialAudioSource in this.List_0)
			{
				if (!(baseSpatialAudioSource == null))
				{
					baseSpatialAudioSource.EnableSpatialization = val;
				}
			}
		}

		// Token: 0x06011423 RID: 70691 RVA: 0x002335EA File Offset: 0x002317EA
		public void method_0(BaseSpatialAudioSource spatialAudioSource, AudioSource audioSource)
		{
			audioSource.spatializePostEffects = false;
			audioSource.spatialBlend = base.Preset.SpatialBlend;
			spatialAudioSource.SetParameters(base.Preset);
		}

		// Token: 0x0400D7E8 RID: 55272
		[NonSerialized]
		public List<BaseSpatialAudioSource> List_0 = new List<BaseSpatialAudioSource>();
	}

	// Token: 0x02002473 RID: 9331
	[CompilerGenerated]
	[Serializable]
	public class Class511
	{
		// Token: 0x06011426 RID: 70694 RVA: 0x00233624 File Offset: 0x00231824
		public void method_0()
		{
		}

		// Token: 0x06011427 RID: 70695 RVA: 0x00233626 File Offset: 0x00231826
		public void method_1(Player player)
		{
		}

		// Token: 0x0400D7E9 RID: 55273
		public static readonly BetterAudio.Class511 class511_0 = new BetterAudio.Class511();

		// Token: 0x0400D7EA RID: 55274
		public static Action action_0;

		// Token: 0x0400D7EB RID: 55275
		public static Action<Player> action_1;
	}

	// Token: 0x02002474 RID: 9332
	[CompilerGenerated]
	public class Class512
	{
		// Token: 0x06011429 RID: 70697 RVA: 0x00655ED0 File Offset: 0x006540D0
		public void method_0()
		{
			this.source.Play(this.clip, null, 1f, this.volume, !this.spatialize, this.oneShot);
			if (this.occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.source, this.occlusionTest, default(Vector3));
			}
		}

		// Token: 0x0400D7EC RID: 55276
		public BetterSource source;

		// Token: 0x0400D7ED RID: 55277
		public AudioClip clip;

		// Token: 0x0400D7EE RID: 55278
		public float volume;

		// Token: 0x0400D7EF RID: 55279
		public bool spatialize;

		// Token: 0x0400D7F0 RID: 55280
		public bool oneShot;

		// Token: 0x0400D7F1 RID: 55281
		public EOcclusionTest occlusionTest;
	}

	// Token: 0x02002475 RID: 9333
	[CompilerGenerated]
	public class Class513
	{
		// Token: 0x0601142B RID: 70699 RVA: 0x00655F38 File Offset: 0x00654138
		public void method_0()
		{
			this.source.Play(this.clip1, this.clip2, this.balance, this.targetVolume, !this.spatialize, true);
			if (!this.bank.IgnoreOcclusion && this.occlusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.source, this.occlusionTest, default(Vector3));
			}
		}

		// Token: 0x0400D7F2 RID: 55282
		public BetterSource source;

		// Token: 0x0400D7F3 RID: 55283
		public AudioClip clip1;

		// Token: 0x0400D7F4 RID: 55284
		public AudioClip clip2;

		// Token: 0x0400D7F5 RID: 55285
		public float balance;

		// Token: 0x0400D7F6 RID: 55286
		public bool spatialize;

		// Token: 0x0400D7F7 RID: 55287
		public SoundBank bank;

		// Token: 0x0400D7F8 RID: 55288
		public EOcclusionTest occlusionTest;

		// Token: 0x0400D7F9 RID: 55289
		public float targetVolume;
	}

	// Token: 0x02002476 RID: 9334
	[CompilerGenerated]
	public class Class514
	{
		// Token: 0x0601142D RID: 70701 RVA: 0x00655FB0 File Offset: 0x006541B0
		public float method_0()
		{
			float result;
			this.betterAudio_0.Master.GetFloat(this.mixerKey, out result);
			return result;
		}

		// Token: 0x0601142E RID: 70702 RVA: 0x00233640 File Offset: 0x00231840
		public void method_1(float x)
		{
			this.betterAudio_0.Master.SetFloat(this.mixerKey, x);
		}

		// Token: 0x0400D7FA RID: 55290
		public BetterAudio betterAudio_0;

		// Token: 0x0400D7FB RID: 55291
		public string mixerKey;
	}
}
