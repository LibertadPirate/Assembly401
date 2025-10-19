using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.Audio.RadioSystem;
using EFT.Bots;
using EFT.GameTriggers;
using EFT.UI;
using EFT.Weather;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001287 RID: 4743
	public class LocalGame : BaseLocalGame<EftGamePlayerOwner>, IBotGame
	{
		// Token: 0x060096F7 RID: 38647 RVA: 0x004C128C File Offset: 0x004BF48C
		public static LocalGame smethod_6(IInputTree inputTree, Profile profile, GameWorld gameWorld, GameDateTime backendDateTime, InsuranceCompanyClass insurance, GameUI gameUI, LocationSettingsClass.Location location, TimeAndWeatherSettings timeAndWeather, WavesSettings wavesSettings, EDateTime dateTime, Callback<ExitStatus, TimeSpan, MetricsClass> callback, float fixedDeltaTime, EUpdateQueue updateQueue, ISession backEndSession, TimeSpan sessionTime, MetricsEventsClass metricsEvents, MetricsCollectorClass metricsCollector, LocalRaidSettings raidSettings)
		{
			LocalGame.Class1643 @class = new LocalGame.Class1643();
			Singleton<SharedGameSettingsClass>.Instance.Sound.Controller.VoipDisabledInLocalGame();
			@class.game = BaseLocalGame<EftGamePlayerOwner>.smethod_0<LocalGame>(inputTree, profile, gameWorld, backendDateTime, insurance, gameUI, location, timeAndWeather, wavesSettings, dateTime, callback, fixedDeltaTime, updateQueue, backEndSession, new TimeSpan?(sessionTime), metricsEvents, metricsCollector, raidSettings);
			WildSpawnWave[] waves = LocalGame.smethod_7(wavesSettings, location.waves);
			@class.game.nonWavesSpawnScenario_0 = NonWavesSpawnScenario.smethod_0(@class.game, location, @class.game.botsController_0);
			@class.game.nonWavesSpawnScenario_0.ImplementWaveSettings(wavesSettings);
			@class.game.wavesSpawnScenario_0 = WavesSpawnScenario.smethod_0(@class.game.gameObject, waves, new Func<BotWaveDataClass, Task>(@class.method_0), location);
			BossLocationSpawn[] bossWaves = LocalGame.smethod_8(raidSettings.mode == ELocalMode.PVE_OFFLINE, wavesSettings, location.BossLocationSpawn);
			@class.game.bossSpawnScenario_0 = BossSpawnScenario.smethod_0(bossWaves, new Action<BossLocationSpawn>(@class.method_1));
			return @class.game;
		}

		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x060096F8 RID: 38648 RVA: 0x001DC43E File Offset: 0x001DA63E
		public BotsController BotsController
		{
			get
			{
				return this.botsController_0;
			}
		}

		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x060096F9 RID: 38649 RVA: 0x001DC446 File Offset: 0x001DA646
		public IWeatherCurve WeatherCurve
		{
			get
			{
				return WeatherController.Instance.WeatherCurve;
			}
		}

		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x060096FA RID: 38650 RVA: 0x001DC452 File Offset: 0x001DA652
		public BossSpawnScenario BossSpawnScenario
		{
			get
			{
				return this.bossSpawnScenario_0;
			}
		}

		// Token: 0x060096FB RID: 38651 RVA: 0x001DC45A File Offset: 0x001DA65A
		public override void LateUpdate()
		{
			base.LateUpdate();
			MetricsCollectorClass metricsCollectorClass = this.metricsCollectorClass;
			if (metricsCollectorClass == null)
			{
				return;
			}
			metricsCollectorClass.LateUpdate();
		}

		// Token: 0x060096FC RID: 38652 RVA: 0x004C1390 File Offset: 0x004BF590
		public override Task vmethod_1(BotControllerSettings controllerSettings, ISpawnSystem spawnSystem)
		{
			LocalGame.Struct538 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.localGame_0 = this;
			@struct.controllerSettings = controllerSettings;
			@struct.spawnSystem = spawnSystem;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LocalGame.Struct538>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096FD RID: 38653 RVA: 0x001DC472 File Offset: 0x001DA672
		public override IEnumerator vmethod_5(Action runCallback)
		{
			LocalGame.Class1644 @class = new LocalGame.Class1644();
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			if (instance != null && instance.EventSettings.EventActive && !instance.EventSettings.LocationsToIgnore.Contains(base.Location_0.Id))
			{
				base.GameWorld_0.HalloweenEventController = new HalloweenEventControllerClass();
				GameObject gameObject = (GameObject)Resources.Load("Prefabs/HALLOWEEN_CONTROLLER");
				if (gameObject != null)
				{
					base.transform.InstantiatePrefab(gameObject);
				}
				else
				{
					UnityEngine.Debug.LogError("Can't find event prefab in resources. Path : Prefabs/HALLOWEEN_CONTROLLER");
				}
			}
			if (WeatherController.Instance != null && this.localRaidSettings_0.mode == ELocalMode.PVE_OFFLINE)
			{
				LocalGame.Class1645 class2 = new LocalGame.Class1645();
				class2.weather = this.iSession.WeatherRequest();
				yield return new WaitUntil(new Func<bool>(class2.method_0));
				WeatherController.Instance.method_0(class2.weather.Result.Weathers);
				class2 = null;
			}
			@class.musicTask = Singleton<GUISounds>.Instance.method_10(false, CancellationToken.None);
			yield return new WaitUntil(new Func<bool>(@class.method_0));
			GClass2313.ResetAudioBuffer();
			Singleton<GameWorld>.Instance.TriggersModule = base.gameObject.AddComponent<LocalClientTriggersModule>();
			Singleton<GameWorld>.Instance.FillLampControllers();
			ESeason season = this.iSession.Season;
			if (base.Location_0.Id == "laboratory")
			{
				season = ESeason.Summer;
			}
			SeasonsSettingsClass seasonsSettings = this.iSession.SeasonsSettings;
			Class444 class3 = new Class444();
			base.GameWorld_0.GInterface29_0 = class3;
			@class.task = class3.Run(season, seasonsSettings);
			yield return new WaitUntil(new Func<bool>(@class.method_1));
			if (MonoBehaviourSingleton<RadioBroadcastController>.Instantiated)
			{
				MonoBehaviourSingleton<RadioBroadcastController>.Instance.StartBroadcast();
			}
			yield return this.method_22(runCallback);
			yield break;
		}

		// Token: 0x060096FE RID: 38654 RVA: 0x001DC488 File Offset: 0x001DA688
		public override IEnumerator vmethod_2()
		{
			LocalGame.Class1646 @class = new LocalGame.Class1646(0);
			@class.localGame_0 = this;
			return @class;
		}

		// Token: 0x060096FF RID: 38655 RVA: 0x001DC497 File Offset: 0x001DA697
		public override void Spawn()
		{
			base.LocalPlayer_0.PlayerHealthController.Start();
			base.Spawn();
		}

		// Token: 0x06009700 RID: 38656 RVA: 0x004C13E4 File Offset: 0x004BF5E4
		public static WildSpawnWave[] smethod_7(WavesSettings wavesSettings, WildSpawnWave[] waves)
		{
			foreach (WildSpawnWave wildSpawnWave in waves)
			{
				wildSpawnWave.slots_min = (wildSpawnWave.slots_max = wavesSettings.BotAmount.ToBotAmountSlots(wildSpawnWave.slots_min, wildSpawnWave.slots_max));
				if (wavesSettings.IsTaggedAndCursed && wildSpawnWave.WildSpawnType == WildSpawnType.assault)
				{
					wildSpawnWave.WildSpawnType = WildSpawnType.cursedAssault;
				}
				wildSpawnWave.BotDifficulty = wavesSettings.BotDifficulty.ToBotDifficulty();
			}
			return waves;
		}

		// Token: 0x06009701 RID: 38657 RVA: 0x004C1458 File Offset: 0x004BF658
		public static BossLocationSpawn[] smethod_8(bool isPVEOffline, WavesSettings wavesSettings, BossLocationSpawn[] bossLocationSpawn)
		{
			if (!wavesSettings.IsBosses && !isPVEOffline)
			{
				return Array.Empty<BossLocationSpawn>();
			}
			int i = 0;
			while (i < bossLocationSpawn.Length)
			{
				BossLocationSpawn bossLocationSpawn2 = bossLocationSpawn[i];
				List<int> source;
				try
				{
					source = bossLocationSpawn2.BossEscortAmount.Split(',', StringSplitOptions.None).Select(new Func<string, int>(int.Parse)).ToList<int>();
					bossLocationSpawn2.ParseMainTypesTypes();
				}
				catch (Exception)
				{
					goto IL_18C;
				}
				goto IL_51;
				IL_18C:
				i++;
				continue;
				IL_51:
				float bossChance = bossLocationSpawn2.BossChance;
				if (!isPVEOffline)
				{
					bossChance = ((bossLocationSpawn2.BossChance > 0f) ? 100f : -1f);
					if (bossLocationSpawn2.BossType.IsDisabledAtLocalGame())
					{
						bossChance = -1f;
					}
				}
				bossLocationSpawn2.BossChance = bossChance;
				switch (wavesSettings.BotAmount)
				{
				case EBotAmount.Low:
					bossLocationSpawn2.BossEscortAmount = source.Min(new Func<int, int>(LocalGame.Class1642.class1642_0.method_0)).ToString();
					goto IL_18C;
				case EBotAmount.Medium:
				{
					int num = source.Max(new Func<int, int>(LocalGame.Class1642.class1642_0.method_1));
					int num2 = source.Min(new Func<int, int>(LocalGame.Class1642.class1642_0.method_2));
					bossLocationSpawn2.BossEscortAmount = ((num - num2) / 2).ToString();
					goto IL_18C;
				}
				case EBotAmount.High:
				case EBotAmount.Horde:
					bossLocationSpawn2.BossEscortAmount = source.Max(new Func<int, int>(LocalGame.Class1642.class1642_0.method_3)).ToString();
					goto IL_18C;
				default:
					goto IL_18C;
				}
			}
			return bossLocationSpawn;
		}

		// Token: 0x06009702 RID: 38658 RVA: 0x004C1610 File Offset: 0x004BF810
		[CanBeNull]
		public Task<LocalPlayer> method_21(GameWorld gw, Profile profile, Vector3 position)
		{
			LocalGame.Struct537 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
			@struct.localGame_0 = this;
			@struct.profile = profile;
			@struct.position = position;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LocalGame.Struct537>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009703 RID: 38659 RVA: 0x001DC4AF File Offset: 0x001DA6AF
		public override void vmethod_0()
		{
			this.localGameLoggerClass = new LocalGameLoggerClass(LoggerMode.None, this.dictionary_0, this.dictionary_2);
		}

		// Token: 0x06009704 RID: 38660 RVA: 0x001DC4C9 File Offset: 0x001DA6C9
		public override void Stop(string profileId, ExitStatus exitStatus, string exitName, float delay = 0f)
		{
			this.bossSpawnScenario_0.Stop();
			this.nonWavesSpawnScenario_0.Stop();
			this.wavesSpawnScenario_0.Stop();
			base.Stop(profileId, exitStatus, exitName, delay);
		}

		// Token: 0x06009705 RID: 38661 RVA: 0x001DC4F7 File Offset: 0x001DA6F7
		public override void CleanUp()
		{
			base.CleanUp();
			BaseLocalGame<EftGamePlayerOwner>.smethod_4(this.dictionary_2);
		}

		// Token: 0x06009707 RID: 38663 RVA: 0x001DC51D File Offset: 0x001DA71D
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerator method_22(Action runCallback)
		{
			return base.vmethod_5(runCallback);
		}

		// Token: 0x04007C5A RID: 31834
		private BossSpawnScenario bossSpawnScenario_0;

		// Token: 0x04007C5B RID: 31835
		private WavesSpawnScenario wavesSpawnScenario_0;

		// Token: 0x04007C5C RID: 31836
		private NonWavesSpawnScenario nonWavesSpawnScenario_0;

		// Token: 0x04007C5D RID: 31837
		private readonly Dictionary<string, Player> dictionary_2 = new Dictionary<string, Player>();

		// Token: 0x02002BE4 RID: 11236
		[CompilerGenerated]
		[Serializable]
		public class Class1642
		{
			// Token: 0x06012EDC RID: 77532 RVA: 0x00245B8D File Offset: 0x00243D8D
			public int method_0(int x)
			{
				return x;
			}

			// Token: 0x06012EDD RID: 77533 RVA: 0x00245B90 File Offset: 0x00243D90
			public int method_1(int x)
			{
				return x;
			}

			// Token: 0x06012EDE RID: 77534 RVA: 0x00245B93 File Offset: 0x00243D93
			public int method_2(int x)
			{
				return x;
			}

			// Token: 0x06012EDF RID: 77535 RVA: 0x00245B96 File Offset: 0x00243D96
			public int method_3(int x)
			{
				return x;
			}

			// Token: 0x06012EE0 RID: 77536 RVA: 0x00245B99 File Offset: 0x00243D99
			public float method_4()
			{
				return 1f;
			}

			// Token: 0x06012EE1 RID: 77537 RVA: 0x00245BA0 File Offset: 0x00243DA0
			public float method_5()
			{
				return 1f;
			}

			// Token: 0x0400F7DF RID: 63455
			public static readonly LocalGame.Class1642 class1642_0 = new LocalGame.Class1642();

			// Token: 0x0400F7E0 RID: 63456
			public static Func<int, int> func_0;

			// Token: 0x0400F7E1 RID: 63457
			public static Func<int, int> func_1;

			// Token: 0x0400F7E2 RID: 63458
			public static Func<int, int> func_2;

			// Token: 0x0400F7E3 RID: 63459
			public static Func<int, int> func_3;

			// Token: 0x0400F7E4 RID: 63460
			public static Func<float> func_4;

			// Token: 0x0400F7E5 RID: 63461
			public static Func<float> func_5;
		}

		// Token: 0x02002BE5 RID: 11237
		[CompilerGenerated]
		public class Class1643
		{
			// Token: 0x06012EE3 RID: 77539 RVA: 0x00245BAF File Offset: 0x00243DAF
			public Task method_0(BotWaveDataClass wave)
			{
				return this.game.botsController_0.ActivateBotsByWave(wave);
			}

			// Token: 0x06012EE4 RID: 77540 RVA: 0x00245BC2 File Offset: 0x00243DC2
			public void method_1(BossLocationSpawn bossWave)
			{
				this.game.botsController_0.ActivateBotsByWave(bossWave);
			}

			// Token: 0x0400F7E6 RID: 63462
			public LocalGame game;
		}

		// Token: 0x02002BE6 RID: 11238
		[CompilerGenerated]
		public class Class1644
		{
			// Token: 0x06012EE6 RID: 77542 RVA: 0x00245BDD File Offset: 0x00243DDD
			public bool method_0()
			{
				return this.musicTask.IsCompleted;
			}

			// Token: 0x06012EE7 RID: 77543 RVA: 0x00245BEA File Offset: 0x00243DEA
			public bool method_1()
			{
				return this.task.IsCompleted;
			}

			// Token: 0x0400F7E7 RID: 63463
			public Task musicTask;

			// Token: 0x0400F7E8 RID: 63464
			public Task task;
		}

		// Token: 0x02002BE7 RID: 11239
		[CompilerGenerated]
		public class Class1645
		{
			// Token: 0x06012EE9 RID: 77545 RVA: 0x00245BFF File Offset: 0x00243DFF
			public bool method_0()
			{
				return this.weather.IsCompleted;
			}

			// Token: 0x0400F7E9 RID: 63465
			public Task<WeatherRequestClass> weather;
		}
	}
}
