using System;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem.AmbientSplineEmitter;
using Audio.AmbientSubsystem.Data;
using Audio.AmbientSubsystem.GameEvents;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B1E RID: 2846
	public class AmbientAudioSystem : MonoBehaviourSingleton<AmbientAudioSystem>, IDisposable
	{
		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06005A3C RID: 23100 RVA: 0x001B4614 File Offset: 0x001B2814
		// (set) Token: 0x06005A3D RID: 23101 RVA: 0x001B461C File Offset: 0x001B281C
		public ESeasonStatus CurrentSeasonStatus { get; set; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06005A3E RID: 23102 RVA: 0x001B4625 File Offset: 0x001B2825
		// (set) Token: 0x06005A3F RID: 23103 RVA: 0x001B462D File Offset: 0x001B282D
		public SeasonAmbientSoundDataSO AmbientSoundData { get; set; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06005A40 RID: 23104 RVA: 0x001B4636 File Offset: 0x001B2836
		public bool UseSimpleUnderRoofCheck
		{
			get
			{
				return this._useSimpleUnderRoofCheck;
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06005A41 RID: 23105 RVA: 0x001B463E File Offset: 0x001B283E
		// (set) Token: 0x06005A42 RID: 23106 RVA: 0x001B4646 File Offset: 0x001B2846
		public bool Initialized { get; set; }

		// Token: 0x06005A43 RID: 23107 RVA: 0x003EE1DC File Offset: 0x003EC3DC
		public override void Awake()
		{
			base.Awake();
			this.method_0();
			this.method_1();
			this.method_3();
			this.audioGameEventsController_0 = base.gameObject.GetOrAddComponent<AudioGameEventsController>();
			this.ginterface101_0 = base.GetComponentsInChildren<GInterface101>();
			this.ambientSoundPlayerGroup_0 = base.GetComponentsInChildren<AmbientSoundPlayerGroup>();
			this.ambientSplineEmitterController_0 = base.GetComponentsInChildren<AmbientSplineEmitterController>();
			this.ginterface98_0 = base.GetComponentsInChildren<GInterface98>();
			this.ginterface97_0 = base.GetComponentsInChildren<GInterface97>();
			this.ginterface99_0 = base.GetComponentsInChildren<GInterface99>();
		}

		// Token: 0x06005A44 RID: 23108 RVA: 0x001B464F File Offset: 0x001B284F
		public void Initialize()
		{
			this.method_7();
		}

		// Token: 0x06005A45 RID: 23109 RVA: 0x001B4657 File Offset: 0x001B2857
		public void method_0()
		{
			this.AmbientSoundData = ((this._ambientData == null) ? ScriptableObject.CreateInstance<SeasonAmbientSoundDataSO>() : this._ambientData);
		}

		// Token: 0x06005A46 RID: 23110 RVA: 0x001B467A File Offset: 0x001B287A
		public void method_1()
		{
			this.audioSourceCulling_0 = base.gameObject.GetOrAddComponent<AudioSourceCulling>();
		}

		// Token: 0x06005A47 RID: 23111 RVA: 0x003EE25C File Offset: 0x003EC45C
		public void method_2()
		{
			AudioListenerConsistencyManager instance = Singleton<AudioListenerConsistencyManager>.Instance;
			if (instance != null)
			{
				this.audioSourceCulling_0.SetListenerTransform(instance.transform);
				return;
			}
			GClass722.Instance.LogError("Listener is null!", Array.Empty<object>());
		}

		// Token: 0x06005A48 RID: 23112 RVA: 0x003EE2A0 File Offset: 0x003EC4A0
		public void method_3()
		{
			GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
			this.action_0 = (Action)Delegate.Combine(this.action_0, instance.SubscribeOnEvent<GClass3543>(new Action<GClass3543>(this.method_4)));
			this.action_0 = (Action)Delegate.Combine(this.action_0, instance.SubscribeOnEvent<GClass3569>(new Action<GClass3569>(this.method_5)));
		}

		// Token: 0x06005A49 RID: 23113 RVA: 0x003EE304 File Offset: 0x003EC504
		public void method_4(GClass3543 rainIntensityChangedEvent)
		{
			GInterface97[] array = this.ginterface97_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ApplyPrecipitationsIntensity(rainIntensityChangedEvent.RainIntensity);
			}
		}

		// Token: 0x06005A4A RID: 23114 RVA: 0x003EE334 File Offset: 0x003EC534
		public void method_5(GClass3569 windSpeedChangedEvent)
		{
			GInterface99[] array = this.ginterface99_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ApplyWindSpeed(windSpeedChangedEvent.WindSpeed);
			}
		}

		// Token: 0x06005A4B RID: 23115 RVA: 0x003EE364 File Offset: 0x003EC564
		public void method_6()
		{
			if (this.ambientSplineEmitterController_0.Length == 0)
			{
				GClass722.Instance.LogInfo("AmbientSplineEmitterControllers not found on location", Array.Empty<object>());
				return;
			}
			try
			{
				Transform transform = Singleton<AudioListenerConsistencyManager>.Instance.transform;
				if (transform != null)
				{
					AmbientSplineEmitterController[] array = this.ambientSplineEmitterController_0;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Init(transform);
					}
				}
			}
			catch (Exception arg)
			{
				GClass722.Instance.LogError(string.Format("Can't handle AudioListener transform for init spline emitter components! : {0}", arg), Array.Empty<object>());
			}
		}

		// Token: 0x06005A4C RID: 23116 RVA: 0x003EE3F4 File Offset: 0x003EC5F4
		public void method_7()
		{
			Class443.OnInitialized -= this.method_8;
			if (Class443.Controller != null)
			{
				this.method_8(Class443.Controller);
				return;
			}
			GClass722.Instance.LogWarn("Ambient system initialization failed, try to subscribe", Array.Empty<object>());
			Class443.OnInitialized += this.method_8;
		}

		// Token: 0x06005A4D RID: 23117 RVA: 0x001B468D File Offset: 0x001B288D
		public void method_8(GInterface29 seasonsController)
		{
			this.CurrentSeasonStatus = seasonsController.Status;
			Class443.OnInitialized -= this.method_8;
			GlobalEventHandlerClass.CreateEvent<SeasonChangedEventClass>().Invoke(this.CurrentSeasonStatus);
			this.method_9();
		}

		// Token: 0x06005A4E RID: 23118 RVA: 0x003EE44C File Offset: 0x003EC64C
		public void method_9()
		{
			try
			{
				this.method_2();
				this.gclass1185_0 = new GClass1185();
				this.gclass1184_0 = new GClass1184(new IEnvironmentMixerParamsHandler[]
				{
					this.EffectsData.effectsSendsMixerData,
					this.EffectsData.delayMixerData,
					this.EffectsData.reverbMixerData,
					this.EffectsData.effectsVolumesMixerData
				});
				GInterface101[] array = this.ginterface101_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Init();
				}
				GInterface98[] array2 = this.ginterface98_0;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].SetSeasonStatus(this.CurrentSeasonStatus);
				}
				this.method_6();
				this.method_11();
				AmbientSoundPlayerGroup[] array3 = this.ambientSoundPlayerGroup_0;
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i].Play();
				}
				GlobalEventHandlerClass.CreateEvent<GClass3566>().Invoke();
				GClass722.Instance.LogInfo("Ambient Audio System successful init", Array.Empty<object>());
				this.Initialized = true;
			}
			catch (Exception arg)
			{
				GClass722.Instance.LogError(string.Format("Ambient Audio System init failed, ambient players don't playing! {0}", arg), Array.Empty<object>());
			}
		}

		// Token: 0x06005A4F RID: 23119 RVA: 0x001B46C2 File Offset: 0x001B28C2
		public void RegisterInAudioCulling(AudioSource source, bool restartSource = false)
		{
			this.audioSourceCulling_0.Register(source, restartSource);
		}

		// Token: 0x06005A50 RID: 23120 RVA: 0x001B46D1 File Offset: 0x001B28D1
		public void RemoveFromAudioCulling(AudioSource source)
		{
			if (this.audioSourceCulling_0 == null)
			{
				return;
			}
			this.audioSourceCulling_0.Remove(source);
		}

		// Token: 0x06005A51 RID: 23121 RVA: 0x003EE574 File Offset: 0x003EC774
		public void Update()
		{
			if (!this.Initialized)
			{
				return;
			}
			if (this.method_10())
			{
				GInterface101[] array = this.ginterface101_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].ManualUpdate(Time.deltaTime);
				}
			}
			AmbientSplineEmitterController[] array2 = this.ambientSplineEmitterController_0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Tick();
			}
		}

		// Token: 0x06005A52 RID: 23122 RVA: 0x003EE5D4 File Offset: 0x003EC7D4
		public void LateUpdate()
		{
			if (!this.Initialized)
			{
				return;
			}
			AmbientSplineEmitterController[] array = this.ambientSplineEmitterController_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LateTick();
			}
		}

		// Token: 0x06005A53 RID: 23123 RVA: 0x001B46EE File Offset: 0x001B28EE
		public bool method_10()
		{
			if (this.bool_0)
			{
				return false;
			}
			if (this.int_0 < this._frameCountUpdateInterval)
			{
				this.int_0++;
				return false;
			}
			this.int_0 = 0;
			return true;
		}

		// Token: 0x06005A54 RID: 23124 RVA: 0x003EE608 File Offset: 0x003EC808
		public void method_11()
		{
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			if (instance != null)
			{
				BackendConfigSettingsClass.SeasonActivity seasonActivityConfig = Singleton<BackendConfigSettingsClass>.Instance.SeasonActivityConfig;
				bool? flag;
				if (seasonActivityConfig == null)
				{
					flag = null;
				}
				else
				{
					BackendConfigSettingsClass.SeasonActivity.InfectionHalloween infectionHalloweenConfig = seasonActivityConfig.InfectionHalloweenConfig;
					flag = ((infectionHalloweenConfig != null) ? new bool?(infectionHalloweenConfig.Enabled) : null);
				}
				bool? flag2 = flag;
				bool valueOrDefault = flag2.GetValueOrDefault();
				this.audioGameEventsController_0.Init();
				if (valueOrDefault)
				{
					this.audioGameEventsController_0.RunEvent(EEventType.Halloween);
					return;
				}
				if (instance.runddansSettings.active)
				{
					this.audioGameEventsController_0.RunEvent(EEventType.Christmas);
				}
			}
		}

		// Token: 0x06005A55 RID: 23125 RVA: 0x001B4720 File Offset: 0x001B2920
		public override void OnDestroy()
		{
			this.Dispose();
			base.OnDestroy();
		}

		// Token: 0x06005A56 RID: 23126 RVA: 0x003EE690 File Offset: 0x003EC890
		public void Dispose()
		{
			if (this.bool_0)
			{
				return;
			}
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			if (this.audioSourceCulling_0 != null)
			{
				this.audioSourceCulling_0.StopWork();
				this.audioSourceCulling_0.CleanRegisteredAudioSources();
				this.audioSourceCulling_0 = null;
			}
			Class443.OnInitialized -= this.method_8;
			foreach (GInterface101 ginterface in this.ginterface101_0)
			{
				if (ginterface != null)
				{
					ginterface.Dispose();
				}
			}
			foreach (AmbientSoundPlayerGroup ambientSoundPlayerGroup in this.ambientSoundPlayerGroup_0)
			{
				if (ambientSoundPlayerGroup != null)
				{
					ambientSoundPlayerGroup.Stop(false);
				}
			}
			GClass1185 gclass = this.gclass1185_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			if (this.audioGameEventsController_0 != null)
			{
				this.audioGameEventsController_0.StopCurrentEvent();
			}
			GClass1184 gclass2 = this.gclass1184_0;
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			this.bool_0 = true;
			this.Initialized = false;
		}

		// Token: 0x04004FF1 RID: 20465
		[SerializeField]
		private SeasonAmbientSoundDataSO _ambientData;

		// Token: 0x04004FF2 RID: 20466
		[SerializeField]
		private MixerEffectsDataSO EffectsData;

		// Token: 0x04004FF3 RID: 20467
		[SerializeField]
		private int _frameCountUpdateInterval = 5;

		// Token: 0x04004FF4 RID: 20468
		[SerializeField]
		private bool _useSimpleUnderRoofCheck;

		// Token: 0x04004FF5 RID: 20469
		private AudioGameEventsController audioGameEventsController_0;

		// Token: 0x04004FF6 RID: 20470
		private GInterface101[] ginterface101_0 = Array.Empty<GInterface101>();

		// Token: 0x04004FF7 RID: 20471
		private AmbientSoundPlayerGroup[] ambientSoundPlayerGroup_0 = Array.Empty<AmbientSoundPlayerGroup>();

		// Token: 0x04004FF8 RID: 20472
		private AmbientSplineEmitterController[] ambientSplineEmitterController_0 = Array.Empty<AmbientSplineEmitterController>();

		// Token: 0x04004FF9 RID: 20473
		private GInterface98[] ginterface98_0 = Array.Empty<GInterface98>();

		// Token: 0x04004FFA RID: 20474
		private GInterface97[] ginterface97_0 = Array.Empty<GInterface97>();

		// Token: 0x04004FFB RID: 20475
		private GInterface99[] ginterface99_0 = Array.Empty<GInterface99>();

		// Token: 0x04004FFC RID: 20476
		private GClass1185 gclass1185_0;

		// Token: 0x04004FFD RID: 20477
		private int int_0;

		// Token: 0x04004FFE RID: 20478
		private bool bool_0;

		// Token: 0x04004FFF RID: 20479
		private AudioSourceCulling audioSourceCulling_0;

		// Token: 0x04005000 RID: 20480
		private GClass1184 gclass1184_0;

		// Token: 0x04005001 RID: 20481
		private Action action_0;

		// Token: 0x04005002 RID: 20482
		[CompilerGenerated]
		private ESeasonStatus eseasonStatus_0;

		// Token: 0x04005003 RID: 20483
		[CompilerGenerated]
		private SeasonAmbientSoundDataSO seasonAmbientSoundDataSO_0;

		// Token: 0x04005004 RID: 20484
		[CompilerGenerated]
		private bool bool_1;
	}
}
