using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.Game;
using EFT.AssetsManager;
using EFT.Bots;
using EFT.EnvironmentEffect;
using EFT.Game.Spawning;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using EFT.Utilities;
using EFT.Weather;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.LowLevel;

namespace EFT
{
	// Token: 0x02001282 RID: 4738
	public abstract class BaseLocalGame<TPlayerOwner> : AbstractGame, EndByExitTrigerScenario.GInterface146, IGame, EndByTimerScenario.Interface8 where TPlayerOwner : EftGamePlayerOwner
	{
		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06009691 RID: 38545 RVA: 0x001DC063 File Offset: 0x001DA263
		// (set) Token: 0x06009692 RID: 38546 RVA: 0x001DC06B File Offset: 0x001DA26B
		public GameDateTime GameDateTime { get; set; }

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06009693 RID: 38547 RVA: 0x001DC074 File Offset: 0x001DA274
		// (set) Token: 0x06009694 RID: 38548 RVA: 0x001DC07C File Offset: 0x001DA27C
		public GameWorld GameWorld_0 { get; set; }

		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06009695 RID: 38549 RVA: 0x001DC085 File Offset: 0x001DA285
		// (set) Token: 0x06009696 RID: 38550 RVA: 0x001DC08D File Offset: 0x001DA28D
		public LocalPlayer LocalPlayer_0 { get; set; }

		// Token: 0x06009697 RID: 38551 RVA: 0x004BF780 File Offset: 0x004BD980
		public static T smethod_0<T>(IInputTree inputTree, Profile profile, GameWorld gameWorld, GameDateTime backendDateTime, InsuranceCompanyClass insurance, GameUI gameUI, LocationSettingsClass.Location location, TimeAndWeatherSettings timeAndWeather, WavesSettings wavesSettings, EDateTime dateTime, Callback<ExitStatus, TimeSpan, MetricsClass> callback, float fixedDeltaTime, EUpdateQueue updateQueue, ISession backEndSession, TimeSpan? sessionTime, MetricsEventsClass metricsEvents, MetricsCollectorClass metricsCollector, LocalRaidSettings raidSettings) where T : BaseLocalGame<TPlayerOwner>
		{
			BaseLocalGame<TPlayerOwner>.Class1632<T> @class = new BaseLocalGame<TPlayerOwner>.Class1632<T>();
			@class.inputTree = inputTree;
			@class.insurance = insurance;
			@class.backEndSession = backEndSession;
			@class.gameUI = gameUI;
			@class.location = location;
			float num = 1.5f;
			foreach (WildSpawnWave wildSpawnWave in @class.location.waves)
			{
				wildSpawnWave.slots_min = (int)((float)wildSpawnWave.slots_min * num);
				wildSpawnWave.slots_max = (int)((float)wildSpawnWave.slots_max * num);
			}
			@class.game = AbstractGame.Create<T>(updateQueue, sessionTime, "GAME");
			@class.game.GameWorld_0 = gameWorld;
			@class.game.bool_2 = BackendConfigAbstractClass.Config.UseSpiritPlayer;
			BackendConfigAbstractClass.Config.UseSpiritPlayer = false;
			@class.game.iSession = @class.backEndSession;
			@class.game.gameUI_0 = @class.gameUI;
			@class.game.callback_0 = callback;
			@class.game.Profile_0 = profile;
			@class.game.Location_0 = @class.location;
			@class.game.edateTime_0 = dateTime;
			@class.game.FixedDeltaTime = fixedDeltaTime;
			BaseLocalGame<TPlayerOwner>.smethod_1<T>(@class.location, wavesSettings);
			if (!Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Create(new BotEventHandler());
			}
			@class.game.endByExitTrigerScenario_0 = EndByExitTrigerScenario.Create(@class.game);
			@class.game.endByTimerScenario_0 = EndByTimerScenario.smethod_0(@class.game);
			@class.game.gameDateTime_1 = backendDateTime;
			@class.game.metricsEventsClass = metricsEvents;
			@class.game.metricsCollectorClass = metricsCollector;
			@class.game.localRaidSettings_0 = raidSettings;
			@class.game.method_3(timeAndWeather);
			@class.game.func_1 = new Func<LocalPlayer, TPlayerOwner>(@class.method_0);
			WorldInteractiveObject.InteractionShouldBeConfirmed = false;
			@class.game.vmethod_0();
			return @class.game;
		}

		// Token: 0x06009698 RID: 38552 RVA: 0x004BF9C0 File Offset: 0x004BDBC0
		public static void smethod_1<T>(LocationSettingsClass.Location location, WavesSettings wavesSettings) where T : BaseLocalGame<TPlayerOwner>
		{
			location.OldSpawn = location.OfflineOldSpawn;
			location.NewSpawn = location.OfflineNewSpawn;
			float num = 1f;
			switch (wavesSettings.BotAmount)
			{
			case EBotAmount.NoBots:
			case EBotAmount.Low:
				num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_LOW : LocalBotSettingsProviderClass.Core.WAVE_COEF_LOW);
				break;
			case EBotAmount.Medium:
				num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_MID : LocalBotSettingsProviderClass.Core.WAVE_COEF_MID);
				break;
			case EBotAmount.High:
				num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_HIGH : LocalBotSettingsProviderClass.Core.WAVE_COEF_HIGH);
				break;
			case EBotAmount.Horde:
				num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_HORDE : LocalBotSettingsProviderClass.Core.WAVE_COEF_HORDE);
				break;
			}
			location.BotMax = (int)((float)location.BotMax * num);
		}

		// Token: 0x06009699 RID: 38553 RVA: 0x001DC096 File Offset: 0x001DA296
		public void Update()
		{
			Action action = this.action_3;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600969A RID: 38554 RVA: 0x001DC0A8 File Offset: 0x001DA2A8
		public virtual void vmethod_0()
		{
		}

		// Token: 0x0600969B RID: 38555 RVA: 0x004BFAA0 File Offset: 0x004BDCA0
		public void method_3(TimeAndWeatherSettings timeAndWeather)
		{
			System.Random random = new System.Random();
			if (timeAndWeather.IsRandomTime)
			{
				this.dateTime_1 = new DateTime(2016, 4, 30, random.Next(1, 24), random.Next(1, 59), 0, DateTimeKind.Utc);
			}
			else if (!this.dictionary_1.TryGetValue(this.Location_0.Id, out this.dateTime_1))
			{
				this.dateTime_1 = ((this.edateTime_0 == EDateTime.CURR) ? this.gameDateTime_1.Calculate() : this.gameDateTime_1.Calculate().AddHours(12.0));
			}
			this.GameDateTime = new GameDateTime(this.gameDateTime_1.DateTime_0, this.dateTime_1, this.gameDateTime_1.TimeFactor, this.gameDateTime_1.Boolean_0);
			this.GameWorld_0.GameDateTime = this.GameDateTime;
			if (WeatherController.Instance != null || MonoBehaviourSingleton<TODSkySimple>.Instance != null)
			{
				GClass4.Instance.CurrentTime.GameDateTime = this.GameDateTime;
				WeatherClass[] randomTestWeatherNodes = WeatherClass.GetRandomTestWeatherNodes(600, 12);
				if (!timeAndWeather.IsRandomWeather)
				{
					long time = randomTestWeatherNodes[0].Time;
					randomTestWeatherNodes[0] = this.iSession.Weather;
					randomTestWeatherNodes[0].Time = time;
				}
				if (WeatherController.Instance != null)
				{
					WeatherController.Instance.method_0(randomTestWeatherNodes);
				}
			}
		}

		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x0600969C RID: 38556 RVA: 0x001DC0AA File Offset: 0x001DA2AA
		public TPlayerOwner PlayerOwner
		{
			get
			{
				return this.gparam_0;
			}
		}

		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x0600969D RID: 38557 RVA: 0x001DC0B2 File Offset: 0x001DA2B2
		// (set) Token: 0x0600969E RID: 38558 RVA: 0x001DC0BA File Offset: 0x001DA2BA
		public Profile Profile_0 { get; set; }

		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x0600969F RID: 38559 RVA: 0x001DC0C3 File Offset: 0x001DA2C3
		// (set) Token: 0x060096A0 RID: 38560 RVA: 0x001DC0CB File Offset: 0x001DA2CB
		public LocationSettingsClass.Location Location_0 { get; set; }

		// Token: 0x170016AD RID: 5805
		// (get) Token: 0x060096A1 RID: 38561 RVA: 0x001DC0D4 File Offset: 0x001DA2D4
		public override string LocationObjectId
		{
			get
			{
				return this.Location_0._Id;
			}
		}

		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x060096A2 RID: 38562 RVA: 0x001DC0E1 File Offset: 0x001DA2E1
		public override GameUI GameUi
		{
			get
			{
				return this.gameUI_0;
			}
		}

		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x060096A3 RID: 38563 RVA: 0x001DC0E9 File Offset: 0x001DA2E9
		public override string ProfileId
		{
			get
			{
				return this.Profile_0.Id;
			}
		}

		// Token: 0x060096A4 RID: 38564 RVA: 0x004BFBF8 File Offset: 0x004BDDF8
		public Task method_4(BotControllerSettings botsSettings, string backendUrl, InventoryController inventoryController)
		{
			BaseLocalGame<TPlayerOwner>.Struct532 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.baseLocalGame_0 = this;
			@struct.botsSettings = botsSettings;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<TPlayerOwner>.Struct532>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096A5 RID: 38565 RVA: 0x004BFC44 File Offset: 0x004BDE44
		public void method_5(Item item, AmmoItemClass ammo)
		{
			Weapon weapon = item as Weapon;
			if (weapon != null)
			{
				this.gparam_0.Player.StatisticsManager.OnShot(weapon, ammo);
			}
		}

		// Token: 0x060096A6 RID: 38566 RVA: 0x004BFC78 File Offset: 0x004BDE78
		public void method_6(Profile profile, string keyId)
		{
			BaseLocalGame<TPlayerOwner>.Class1635 @class = new BaseLocalGame<TPlayerOwner>.Class1635();
			@class.keyId = keyId;
			if (string.IsNullOrEmpty(@class.keyId))
			{
				return;
			}
			Item item = null;
			Item item2 = profile.Inventory.GetPlayerItems(EPlayerItems.Equipment).FirstOrDefault(new Func<Item, bool>(@class.method_0));
			if (item2 != null)
			{
				KeyComponent itemComponent = item2.GetItemComponent<KeyComponent>();
				if (itemComponent != null)
				{
					if (itemComponent.Template.MaximumNumberOfUsage != 0)
					{
						KeyComponent keyComponent = itemComponent;
						int num = keyComponent.NumberOfUsages + 1;
						keyComponent.NumberOfUsages = num;
						if (num == itemComponent.Template.MaximumNumberOfUsage)
						{
							item = item2;
						}
					}
				}
				else
				{
					item = item2;
				}
			}
			if (item != null)
			{
				StashGridClass stashGridClass = item.Parent.Container as StashGridClass;
				if (stashGridClass != null)
				{
					GStruct154<GClass3413> gstruct = stashGridClass.Remove(item, false);
					if (gstruct.Failed)
					{
						UnityEngine.Debug.LogError(gstruct.Error);
					}
				}
			}
		}

		// Token: 0x060096A7 RID: 38567 RVA: 0x004BFD3C File Offset: 0x004BDF3C
		public virtual Task vmethod_1(BotControllerSettings controllerSettings, ISpawnSystem spawnSystem)
		{
			BaseLocalGame<TPlayerOwner>.Struct530 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<TPlayerOwner>.Struct530>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096A8 RID: 38568 RVA: 0x004BFD78 File Offset: 0x004BDF78
		public Task method_7()
		{
			MemoryControllerClass.RunHeapPreAllocation();
			MemoryControllerClass.Collect(true);
			if (MemoryControllerClass.Settings.OverrideRamCleanerSettings ? MemoryControllerClass.Settings.RamCleanerEnabled : Singleton<SharedGameSettingsClass>.Instance.Game.Settings.AutoEmptyWorkingSet)
			{
				MemoryControllerClass.EmptyWorkingSet();
			}
			MemoryControllerClass.GCEnabled = false;
			Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
			CameraClass.Instance.IsActive = true;
			TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
			base.StartCoroutine(this.vmethod_5(new Action(taskCompletionSource.Complete)));
			return taskCompletionSource.Task;
		}

		// Token: 0x060096A9 RID: 38569
		public abstract IEnumerator vmethod_2();

		// Token: 0x060096AA RID: 38570 RVA: 0x004BFE10 File Offset: 0x004BE010
		public virtual Task<LocalPlayer> vmethod_3(GameWorld gameWorld, int playerId, Vector3 position, Quaternion rotation, string layerName, string prefix, EPointOfView pointOfView, Profile profile, bool aiControl, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, IStatisticsManager statisticsManager, ISession session, ELocalMode localMode)
		{
			BaseLocalGame<TPlayerOwner>.Struct531 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
			@struct.baseLocalGame_0 = this;
			@struct.gameWorld = gameWorld;
			@struct.playerId = playerId;
			@struct.position = position;
			@struct.rotation = rotation;
			@struct.profile = profile;
			@struct.armsUpdateMode = armsUpdateMode;
			@struct.session = session;
			@struct.localMode = localMode;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<TPlayerOwner>.Struct531>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096AB RID: 38571 RVA: 0x004BFE98 File Offset: 0x004BE098
		public void method_8(string backendUrl, string locationId, int variantId)
		{
			GInterface17 cache = this.iSession.Cache;
			if (cache == null)
			{
				return;
			}
			string text = backendUrl + string.Format("/client/location/getLocalloot?locationId={0}&variantId={1}", locationId, variantId);
			if (cache.Exists(text))
			{
				return;
			}
			string path = "LocalLoot/" + this.Location_0.Id + variantId.ToString();
			LocationSettingsClass.GClass1419 gclass;
			try
			{
				gclass = GClass861.Load<TextAsset>(path).text.ParseJsonTo(Array.Empty<JsonConverter>());
				if (gclass.BackendUrl != backendUrl)
				{
					return;
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				return;
			}
			GClass648 obj = new GClass648
			{
				data = gclass.Location,
				crc = gclass.crc
			};
			try
			{
				string data = obj.ToPrettyJson(Array.Empty<JsonConverter>());
				cache.Save(text, data);
				UnityEngine.Debug.Log(string.Format("location {0} variantId:{1} crc:{2} uploaded to backend cache url:{3}", new object[]
				{
					locationId,
					variantId,
					gclass.crc,
					text
				}));
			}
			catch (Exception exception2)
			{
				UnityEngine.Debug.LogException(exception2);
			}
		}

		// Token: 0x060096AC RID: 38572 RVA: 0x004BFFB4 File Offset: 0x004BE1B4
		public Task<LocationSettingsClass.Location> method_9(string backendUrl)
		{
			int num = UnityEngine.Random.Range(1, 6);
			return BaseLocalGame<TPlayerOwner>.smethod_5(GClass861.Load<TextAsset>("LocalLoot/" + this.Location_0.Id + num.ToString()).text.ParseJsonTo(Array.Empty<JsonConverter>()).Location);
		}

		// Token: 0x060096AD RID: 38573 RVA: 0x001DC0F6 File Offset: 0x001DA2F6
		public void method_10(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
		{
			base.UpdateExfiltrationUi(point, point.Entered.Any(new Func<Player, bool>(this.method_17)), false);
		}

		// Token: 0x060096AE RID: 38574 RVA: 0x001DC117 File Offset: 0x001DA317
		public virtual void vmethod_4()
		{
			ReconnectionScreen.GClass3885 gclass = new ReconnectionScreen.GClass3885(this.Profile_0, this.Location_0, ESideType.Pmc, true, false, this.iSession);
			gclass.OnLeave += this.method_18;
			gclass.ShowScreen(EScreenState.Queued);
		}

		// Token: 0x060096AF RID: 38575 RVA: 0x001DC14B File Offset: 0x001DA34B
		public virtual IEnumerator vmethod_5(Action runCallback)
		{
			BaseLocalGame<TPlayerOwner>.Class1638 @class = new BaseLocalGame<TPlayerOwner>.Class1638(0);
			@class.baseLocalGame_0 = this;
			@class.runCallback = runCallback;
			return @class;
		}

		// Token: 0x14000237 RID: 567
		// (add) Token: 0x060096B0 RID: 38576 RVA: 0x004C0004 File Offset: 0x004BE204
		// (remove) Token: 0x060096B1 RID: 38577 RVA: 0x004C003C File Offset: 0x004BE23C
		public event Action UpdateByUnity
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_3;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_3;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x060096B2 RID: 38578 RVA: 0x004C0074 File Offset: 0x004BE274
		public List<Player> AllPlayers
		{
			get
			{
				if (this.gparam_0 != null && this.gparam_0.Player != null)
				{
					return new List<Player>
					{
						this.gparam_0.Player
					};
				}
				return new List<Player>();
			}
		}

		// Token: 0x060096B3 RID: 38579 RVA: 0x004C00D0 File Offset: 0x004BE2D0
		public virtual void vmethod_6()
		{
			base.GameTimer.Start(null, null);
			this.Spawn();
			SkillClass[] skills = this.Profile_0.Skills.Skills;
			for (int i = 0; i < skills.Length; i++)
			{
				skills[i].SetPointsEarnedInSession(0f, true);
			}
			if (this.string_0 != null)
			{
				this.Profile_0.Info.EntryPoint = this.string_0;
				ExfiltrationControllerClass.Instance.InitAllExfiltrationPoints(this.Location_0._Id, this.Location_0.exits, this.Location_0.SecretExits, false, this.Location_0.DisabledScavExits, true);
				ExfiltrationControllerClass.Instance.InitSecretExfils(this.gparam_0.Player);
				ExfiltrationPoint[] array = ExfiltrationControllerClass.Instance.EligiblePoints(this.Profile_0);
				SecretExfiltrationPoint[] array2 = ExfiltrationControllerClass.Instance.SecretEligiblePoints();
				this.gameUI_0.TimerPanel.SetTime(EFTDateTimeClass.UtcNow, this.Profile_0.Info.Side, (float)base.GameTimer.SessionSeconds(), array, array2);
				foreach (ExfiltrationPoint exfiltrationPoint in array)
				{
					exfiltrationPoint.OnStatusChanged += this.method_10;
					base.UpdateExfiltrationUi(exfiltrationPoint, false, true);
				}
				foreach (SecretExfiltrationPoint secretExfiltrationPoint in array2)
				{
					secretExfiltrationPoint.OnStatusChanged += this.method_10;
					secretExfiltrationPoint.OnStatusChanged += base.ShowNewSecretExit;
					base.UpdateExfiltrationUi(secretExfiltrationPoint, false, true);
				}
				LocalGameTransitControllerClass localGameTransitControllerClass;
				if (TransitControllerAbstractClass.Exist<LocalGameTransitControllerClass>(out localGameTransitControllerClass))
				{
					localGameTransitControllerClass.EnablePoints(true);
					localGameTransitControllerClass.UpdateTimers();
					localGameTransitControllerClass.HandleExits();
				}
			}
			this.endByExitTrigerScenario_0.Run();
			if (this.Location_0.EventTrapsData != null)
			{
				LabyrinthSyncableTrapClass.InitLabyrinthSyncableTraps(this.Location_0.EventTrapsData);
			}
			this.dateTime_0 = EFTDateTimeClass.Now;
			base.Status = GameStatus.Started;
			if (Singleton<IBotGame>.Instantiated)
			{
				Singleton<IBotGame>.Instance.BotsController.Bots.CheckActivation();
			}
			ConsoleScreen.ApplyStartCommands();
		}

		// Token: 0x060096B4 RID: 38580 RVA: 0x001DC161 File Offset: 0x001DA361
		public virtual void Spawn()
		{
			this.LocalPlayer_0.HealthController.DiedEvent += this.method_19;
			this.gparam_0.vmethod_0();
		}

		// Token: 0x060096B5 RID: 38581 RVA: 0x004C02F0 File Offset: 0x004BE4F0
		public void method_11()
		{
			this.gameUI_0.BattleUiPanelDeath.Show(this.Profile_0, ExitStatus.Killed, EFTDateTimeClass.Now - this.dateTime_0);
			this.Stop(this.Profile_0.Id, ExitStatus.Killed, null, 5f);
		}

		// Token: 0x060096B6 RID: 38582 RVA: 0x004C033C File Offset: 0x004BE53C
		public static bool smethod_2<T>(ref PlayerLoopSystem system, PlayerLoopSystem replacement)
		{
			if (system.type == typeof(T))
			{
				system = replacement;
				return true;
			}
			if (system.subSystemList != null)
			{
				for (int i = 0; i < system.subSystemList.Length; i++)
				{
					if (BaseLocalGame<TPlayerOwner>.smethod_2<T>(ref system.subSystemList[i], replacement))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060096B7 RID: 38583 RVA: 0x001DC18F File Offset: 0x001DA38F
		public static void smethod_3()
		{
		}

		// Token: 0x060096B8 RID: 38584 RVA: 0x004C03A0 File Offset: 0x004BE5A0
		public Task method_12(LocationSettingsClass.Location location)
		{
			BaseLocalGame<TPlayerOwner>.Struct533 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.baseLocalGame_0 = this;
			@struct.location = location;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<TPlayerOwner>.Struct533>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096B9 RID: 38585 RVA: 0x001DC191 File Offset: 0x001DA391
		public void StopGame()
		{
			this.Stop(this.Profile_0.Id, ExitStatus.MissingInAction, null, 0f);
		}

		// Token: 0x060096BA RID: 38586 RVA: 0x001DC1AB File Offset: 0x001DA3AB
		public void ItemPlaced(GClass2185 droppedItem, string profileId)
		{
		}

		// Token: 0x060096BB RID: 38587 RVA: 0x004C03EC File Offset: 0x004BE5EC
		public void BotDespawn(BotOwner botOwner)
		{
			Player getPlayer = botOwner.GetPlayer;
			this.botsController_0.BotDied(botOwner);
			this.botsController_0.DestroyInfo(getPlayer);
			AssetPoolObject.ReturnToPool(botOwner.gameObject, true);
		}

		// Token: 0x060096BC RID: 38588 RVA: 0x001DC1AD File Offset: 0x001DA3AD
		public void ItemRemoved(GClass2185 droppedItem)
		{
		}

		// Token: 0x060096BD RID: 38589 RVA: 0x001DC1AF File Offset: 0x001DA3AF
		public void StopSession(string profileId, ExitStatus exitStatus, string exitName)
		{
			this.Stop(profileId, exitStatus, exitName, 0f);
		}

		// Token: 0x060096BE RID: 38590 RVA: 0x004C0424 File Offset: 0x004BE624
		public virtual void Stop(string profileId, ExitStatus exitStatus, string exitName, float delay = 0f)
		{
			BaseLocalGame<TPlayerOwner>.Class1636 @class = new BaseLocalGame<TPlayerOwner>.Class1636();
			@class.baseLocalGame_0 = this;
			@class.profileId = profileId;
			@class.exitStatus = exitStatus;
			@class.exitName = exitName;
			@class.delay = delay;
			if (!(@class.profileId != this.Profile_0.Id) && base.Status != GameStatus.Stopped)
			{
				if (base.Status != GameStatus.Stopping)
				{
					if (base.Status == GameStatus.Starting || base.Status == GameStatus.Started)
					{
						this.endByTimerScenario_0.GameStatus_0 = GameStatus.SoftStopping;
					}
					base.Status = GameStatus.Stopping;
					base.GameTimer.TryStop();
					this.endByExitTrigerScenario_0.Stop();
					this.gameUI_0.TimerPanel.Close();
					this.botsController_0.StopGettingInfo();
					this.botsController_0.DestroyInfo(this.gparam_0.Player);
					if (EnvironmentManager.Instance != null)
					{
						EnvironmentManager.Instance.Stop();
					}
					MonoBehaviourSingleton<PreloaderUI>.Instance.StartBlackScreenShow(1f, 1f, new Action(@class.method_0));
					BackendConfigAbstractClass.Config.UseSpiritPlayer = this.bool_2;
					return;
				}
			}
		}

		// Token: 0x060096BF RID: 38591 RVA: 0x004C0548 File Offset: 0x004BE748
		public FlatItemsDataClass[] method_13()
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			Item[] array = instance.LootList.OfType<LootItem>().Select(new Func<LootItem, Item>(BaseLocalGame<TPlayerOwner>.Class1631.class1631_0.method_9)).Concat(instance.LootList.OfType<LootableContainer>().Select(new Func<LootableContainer, Item>(BaseLocalGame<TPlayerOwner>.Class1631.class1631_0.method_10))).ToArray<Item>();
			Item item = Singleton<ItemFactoryClass>.Instance.CreateItem("FakeStash", "566abbc34bdc2d92178b4576", null);
			TraderControllerClass itemController = new TraderControllerClass(item, item.Name, item.Name, true, EOwnerType.Profile);
			foreach (Corpse corpse in instance.LootList.OfType<Corpse>())
			{
				Slot[] slots = ((InventoryEquipment)corpse.ItemOwner.RootItem).Slots;
				for (int i = 0; i < slots.Length; i++)
				{
					Item containedItem = slots[i].ContainedItem;
					if (containedItem != null && !containedItem.Template.NotShownInSlot && InteractionsHandlerClass.Remove(containedItem, itemController, true).Failed)
					{
						InteractionsHandlerClass.RemoveWithoutRestrictions(containedItem, corpse.ItemOwner);
					}
				}
			}
			Item[] second = array.OfType<GClass3248>().GetAllItemsFromCollections().ToArray<Item>();
			FlatItemsDataClass[] array2 = Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(array.Concat(second).Distinct<Item>());
			HashSet<string> hashSet = new HashSet<string>(this.Profile_0.InsuredItems.Select(new Func<InsuredItemClass, string>(BaseLocalGame<TPlayerOwner>.Class1631.class1631_0.method_11)));
			Dictionary<string, FlatItemsDataClass> dictionary = new Dictionary<string, FlatItemsDataClass>();
			foreach (FlatItemsDataClass flatItemsDataClass in array2)
			{
				MongoID id = flatItemsDataClass._id;
				if (hashSet.Contains(id))
				{
					FlatItemsDataClass flatItemsDataClass2;
					if (dictionary.TryGetValue(id, out flatItemsDataClass2))
					{
						MongoID? parentId = flatItemsDataClass2.parentId;
						if (!string.IsNullOrEmpty((parentId != null) ? parentId.GetValueOrDefault() : null))
						{
							goto IL_212;
						}
					}
					dictionary[id] = flatItemsDataClass;
				}
				IL_212:;
			}
			return dictionary.Values.ToArray<FlatItemsDataClass>();
		}

		// Token: 0x060096C0 RID: 38592 RVA: 0x004C0794 File Offset: 0x004BE994
		public Dictionary<string, FlatItemsDataClass[]> method_14()
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			Dictionary<string, FlatItemsDataClass[]> dictionary = new Dictionary<string, FlatItemsDataClass[]>();
			BTRControllerClass btrController = instance.BtrController;
			if (((btrController != null) ? btrController.TransferItemsController.Stash : null) != null)
			{
				StashItemClass stash = btrController.TransferItemsController.Stash;
				dictionary.Add(stash.Id + "_btr", Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(new Item[]
				{
					stash
				}));
			}
			LocalGameTransitControllerClass localGameTransitControllerClass;
			if (TransitControllerAbstractClass.Exist<LocalGameTransitControllerClass>(out localGameTransitControllerClass))
			{
				bool flag;
				if (localGameTransitControllerClass == null)
				{
					flag = (null != null);
				}
				else
				{
					TransferItemsControllerAbstractClass transferItemsController = localGameTransitControllerClass.TransferItemsController;
					flag = (((transferItemsController != null) ? transferItemsController.Stash : null) != null);
				}
				if (flag)
				{
					StashItemClass stash2 = localGameTransitControllerClass.TransferItemsController.Stash;
					dictionary.Add(stash2.Id + "_transit", Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(new Item[]
					{
						stash2
					}));
				}
			}
			return dictionary;
		}

		// Token: 0x060096C1 RID: 38593 RVA: 0x004C0858 File Offset: 0x004BEA58
		public Task method_15(string profileId, ExitStatus exitStatus, string exitName, float delay)
		{
			BaseLocalGame<TPlayerOwner>.Struct529 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.baseLocalGame_0 = this;
			@struct.exitStatus = exitStatus;
			@struct.exitName = exitName;
			@struct.delay = delay;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<TPlayerOwner>.Struct529>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060096C2 RID: 38594 RVA: 0x004C08B4 File Offset: 0x004BEAB4
		public virtual MetricsClass vmethod_7()
		{
			MetricsClass result;
			using (CounterCreatorAbstractClass.StartWithToken("CollectMetrics"))
			{
				this.metricsCollectorClass.Stop();
				MetricsClass metricsClass = new MetricsClass();
				GClass2611 metrics = this.metricsCollectorClass.Metrics;
				if (metrics != null)
				{
					metricsClass.sid = this.localRaidSettings_0.serverId;
					metricsClass.HardwareDescription = Class1467.smethod_1();
					metricsClass.Location = this.localRaidSettings_0.selectedLocation.Name;
					metricsClass.Metrics = metrics;
					metricsClass.ClientEvents = this.metricsEventsClass;
					metricsClass.mode = ((this.localRaidSettings_0.mode == ELocalMode.PVE_OFFLINE) ? EClientMetrics.OfflinePVE : EClientMetrics.Training);
					if (Singleton<SharedGameSettingsClass>.Instantiated)
					{
						SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
						metricsClass.Settings = instance.Graphics.Settings.Clone();
						metricsClass.SharedSettings = new GClass2639(instance.Game);
					}
				}
				if (this.gclass24_0 != null)
				{
					metricsClass.SpikeSamples = this.gclass24_0.SpikeSamples;
				}
				result = metricsClass;
			}
			return result;
		}

		// Token: 0x060096C3 RID: 38595 RVA: 0x001DC1BF File Offset: 0x001DA3BF
		public override void SetMatchmakerStatus(string status, float? progress = null)
		{
			base.InvokeMatchingStatusChanged(status, progress);
		}

		// Token: 0x060096C4 RID: 38596 RVA: 0x001DC1C9 File Offset: 0x001DA3C9
		public virtual void CleanUp()
		{
			BaseLocalGame<TPlayerOwner>.smethod_4(this.dictionary_0);
		}

		// Token: 0x060096C5 RID: 38597 RVA: 0x004C09C4 File Offset: 0x004BEBC4
		public static void smethod_4(IDictionary<string, Player> players)
		{
			foreach (Player player in players.Values)
			{
				try
				{
					player.Dispose();
					AssetPoolObject.ReturnToPool(player.gameObject, true);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}
			players.Clear();
		}

		// Token: 0x060096C6 RID: 38598 RVA: 0x001DC1D6 File Offset: 0x001DA3D6
		public int method_16()
		{
			this.int_0++;
			return this.int_0;
		}

		// Token: 0x060096C7 RID: 38599 RVA: 0x004C0A38 File Offset: 0x004BEC38
		public BaseLocalGame()
		{
		}

		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x060096C8 RID: 38600 RVA: 0x001DC1EC File Offset: 0x001DA3EC
		public GameObject gameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x060096C9 RID: 38601 RVA: 0x001DC1F4 File Offset: 0x001DA3F4
		[CompilerGenerated]
		public static Task<LocationSettingsClass.Location> smethod_5(GClass846 unparsedData)
		{
			return Task.FromResult<LocationSettingsClass.Location>(unparsedData.ParseJsonTo(Array.Empty<JsonConverter>()));
		}

		// Token: 0x060096CA RID: 38602 RVA: 0x001DC206 File Offset: 0x001DA406
		[CompilerGenerated]
		public bool method_17(Player x)
		{
			return x.ProfileId == this.Profile_0.Id;
		}

		// Token: 0x060096CB RID: 38603 RVA: 0x001DC21E File Offset: 0x001DA41E
		[CompilerGenerated]
		public void method_18()
		{
			this.Stop(this.Profile_0.Id, ExitStatus.Left, null, 0f);
		}

		// Token: 0x060096CC RID: 38604 RVA: 0x001DC238 File Offset: 0x001DA438
		[CompilerGenerated]
		public void method_19(EDamageType controller)
		{
			this.gparam_0.vmethod_1();
			this.LocalPlayer_0.HealthController.DiedEvent -= this.method_19;
			this.method_11();
		}

		// Token: 0x060096CD RID: 38605 RVA: 0x001DC26C File Offset: 0x001DA46C
		[CompilerGenerated]
		public void method_20(LoadingProgressStruct p)
		{
			this.SetMatchmakerStatus("Loading loot... " + p.Stage.ToString(), new float?(p.Progress));
		}

		// Token: 0x04007C30 RID: 31792
		private bool bool_2;

		// Token: 0x04007C31 RID: 31793
		[CompilerGenerated]
		private GameDateTime gameDateTime_0;

		// Token: 0x04007C32 RID: 31794
		[CompilerGenerated]
		private GameWorld gameWorld_0;

		// Token: 0x04007C33 RID: 31795
		[CompilerGenerated]
		private LocalPlayer localPlayer_0;

		// Token: 0x04007C34 RID: 31796
		protected DateTime dateTime_0;

		// Token: 0x04007C35 RID: 31797
		private GameDateTime gameDateTime_1;

		// Token: 0x04007C36 RID: 31798
		private GameUI gameUI_0;

		// Token: 0x04007C37 RID: 31799
		protected ISession iSession;

		// Token: 0x04007C38 RID: 31800
		private Callback<ExitStatus, TimeSpan, MetricsClass> callback_0;

		// Token: 0x04007C39 RID: 31801
		private EndByExitTrigerScenario endByExitTrigerScenario_0;

		// Token: 0x04007C3A RID: 31802
		private EndByTimerScenario endByTimerScenario_0;

		// Token: 0x04007C3B RID: 31803
		private Func<Task<LocalPlayer>> func_0;

		// Token: 0x04007C3C RID: 31804
		private Func<LocalPlayer, TPlayerOwner> func_1;

		// Token: 0x04007C3D RID: 31805
		protected TPlayerOwner gparam_0;

		// Token: 0x04007C3E RID: 31806
		protected GClass24 gclass24_0;

		// Token: 0x04007C3F RID: 31807
		protected MetricsCollectorClass metricsCollectorClass;

		// Token: 0x04007C40 RID: 31808
		protected MetricsEventsClass metricsEventsClass;

		// Token: 0x04007C41 RID: 31809
		protected LocalRaidSettings localRaidSettings_0;

		// Token: 0x04007C42 RID: 31810
		private Action action_2;

		// Token: 0x04007C43 RID: 31811
		private DateTime dateTime_1;

		// Token: 0x04007C44 RID: 31812
		private EDateTime edateTime_0;

		// Token: 0x04007C45 RID: 31813
		private string string_0;

		// Token: 0x04007C46 RID: 31814
		protected readonly Dictionary<string, Player> dictionary_0 = new Dictionary<string, Player>();

		// Token: 0x04007C47 RID: 31815
		protected LocalGameLoggerClass localGameLoggerClass;

		// Token: 0x04007C48 RID: 31816
		private int int_0;

		// Token: 0x04007C49 RID: 31817
		private readonly Dictionary<string, DateTime> dictionary_1 = new Dictionary<string, DateTime>
		{
			{
				"factory4_day",
				new DateTime(2016, 8, 4, 15, 28, 0, DateTimeKind.Utc)
			},
			{
				"factory4_night",
				new DateTime(2016, 8, 4, 3, 28, 0, DateTimeKind.Utc)
			}
		};

		// Token: 0x04007C4A RID: 31818
		protected readonly BotsController botsController_0 = new BotsController();

		// Token: 0x04007C4B RID: 31819
		[CompilerGenerated]
		private Profile profile_0;

		// Token: 0x04007C4C RID: 31820
		[CompilerGenerated]
		private LocationSettingsClass.Location location_0;

		// Token: 0x04007C4D RID: 31821
		[CompilerGenerated]
		private Action action_3;

		// Token: 0x02002BCF RID: 11215
		public class Class1630
		{
		}

		// Token: 0x02002BD0 RID: 11216
		[CompilerGenerated]
		[Serializable]
		public class Class1631
		{
			// Token: 0x06012E9D RID: 77469 RVA: 0x0024590B File Offset: 0x00243B0B
			public float method_0()
			{
				return Time.time;
			}

			// Token: 0x06012E9E RID: 77470 RVA: 0x00245912 File Offset: 0x00243B12
			public float method_1()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseSensitivity;
			}

			// Token: 0x06012E9F RID: 77471 RVA: 0x0024592D File Offset: 0x00243B2D
			public float method_2()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseAimingSensitivity;
			}

			// Token: 0x06012EA0 RID: 77472 RVA: 0x00245948 File Offset: 0x00243B48
			public float method_3()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseSensitivity;
			}

			// Token: 0x06012EA1 RID: 77473 RVA: 0x00245963 File Offset: 0x00243B63
			public float method_4()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseAimingSensitivity;
			}

			// Token: 0x06012EA2 RID: 77474 RVA: 0x0024597E File Offset: 0x00243B7E
			public bool method_5(LootItemPositionClass x)
			{
				return x.Item is LootContainerItemClass;
			}

			// Token: 0x06012EA3 RID: 77475 RVA: 0x0024598E File Offset: 0x00243B8E
			public Item method_6(LootItemPositionClass x)
			{
				return x.Item;
			}

			// Token: 0x06012EA4 RID: 77476 RVA: 0x00245996 File Offset: 0x00243B96
			public bool method_7(Item x)
			{
				return !(x is GClass3248);
			}

			// Token: 0x06012EA5 RID: 77477 RVA: 0x002459A4 File Offset: 0x00243BA4
			public IEnumerable<ResourceKey> method_8(Item x)
			{
				return x.Template.AllResources;
			}

			// Token: 0x06012EA6 RID: 77478 RVA: 0x002459B1 File Offset: 0x00243BB1
			public Item method_9(LootItem x)
			{
				return x.ItemOwner.RootItem;
			}

			// Token: 0x06012EA7 RID: 77479 RVA: 0x002459BE File Offset: 0x00243BBE
			public Item method_10(LootableContainer x)
			{
				return x.ItemOwner.RootItem;
			}

			// Token: 0x06012EA8 RID: 77480 RVA: 0x002459CB File Offset: 0x00243BCB
			public string method_11(InsuredItemClass item)
			{
				return item.ItemId;
			}

			// Token: 0x06012EA9 RID: 77481 RVA: 0x002459D3 File Offset: 0x00243BD3
			public void method_12()
			{
			}

			// Token: 0x0400F776 RID: 63350
			public static readonly BaseLocalGame<TPlayerOwner>.Class1631 class1631_0 = new BaseLocalGame<TPlayerOwner>.Class1631();

			// Token: 0x0400F777 RID: 63351
			public static Func<float> func_0;

			// Token: 0x0400F778 RID: 63352
			public static Func<float> func_1;

			// Token: 0x0400F779 RID: 63353
			public static Func<float> func_2;

			// Token: 0x0400F77A RID: 63354
			public static Func<float> func_3;

			// Token: 0x0400F77B RID: 63355
			public static Func<float> func_4;

			// Token: 0x0400F77C RID: 63356
			public static Func<LootItemPositionClass, bool> func_5;

			// Token: 0x0400F77D RID: 63357
			public static Func<LootItemPositionClass, Item> func_6;

			// Token: 0x0400F77E RID: 63358
			public static Func<Item, bool> func_7;

			// Token: 0x0400F77F RID: 63359
			public static Func<Item, IEnumerable<ResourceKey>> func_8;

			// Token: 0x0400F780 RID: 63360
			public static Func<LootItem, Item> func_9;

			// Token: 0x0400F781 RID: 63361
			public static Func<LootableContainer, Item> func_10;

			// Token: 0x0400F782 RID: 63362
			public static Func<InsuredItemClass, string> func_11;

			// Token: 0x0400F783 RID: 63363
			public static Action action_0;
		}

		// Token: 0x02002BD1 RID: 11217
		[CompilerGenerated]
		public class Class1632<U> where U : BaseLocalGame<T>
		{
			// Token: 0x06012EAB RID: 77483 RVA: 0x006A6BD4 File Offset: 0x006A4DD4
			public T method_0(LocalPlayer player)
			{
				this.game.LocalPlayer_0 = player;
				T t = EftGamePlayerOwner.Create<T>(player, this.inputTree, this.insurance, this.backEndSession, this.gameUI, this.game.GameDateTime, this.location);
				t.OnLeave += this.game.vmethod_4;
				return t;
			}

			// Token: 0x0400F784 RID: 63364
			public U game;

			// Token: 0x0400F785 RID: 63365
			public IInputTree inputTree;

			// Token: 0x0400F786 RID: 63366
			public InsuranceCompanyClass insurance;

			// Token: 0x0400F787 RID: 63367
			public ISession backEndSession;

			// Token: 0x0400F788 RID: 63368
			public GameUI gameUI;

			// Token: 0x0400F789 RID: 63369
			public LocationSettingsClass.Location location;
		}

		// Token: 0x02002BD2 RID: 11218
		[CompilerGenerated]
		public class Class1633
		{
			// Token: 0x06012EAD RID: 77485 RVA: 0x006A6C48 File Offset: 0x006A4E48
			public Task<LocalPlayer> method_0()
			{
				BaseLocalGame<T>.Class1633.Struct528 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
				@struct.class1633_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<BaseLocalGame<T>.Class1633.Struct528>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0400F78A RID: 63370
			public ISpawnSystem spawnSystem;

			// Token: 0x0400F78B RID: 63371
			public BaseLocalGame<T> baseLocalGame_0;

			// Token: 0x02003A67 RID: 14951
			[StructLayout(LayoutKind.Auto)]
			public struct Struct528 : IAsyncStateMachine
			{
				// Token: 0x06016077 RID: 90231 RVA: 0x007368D8 File Offset: 0x00734AD8
				public void MoveNext()
				{
					int num = this.int_0;
					BaseLocalGame<T>.Class1633 @class = this.class1633_0;
					LocalPlayer result2;
					try
					{
						TaskAwaiter<LocalPlayer> taskAwaiter_;
						if (num != 0)
						{
							ISpawnPoint spawnPoint = @class.spawnSystem.SelectSpawnPoint(ESpawnCategory.Player, @class.baseLocalGame_0.Profile_0.Info.Side, null, null, null, null, @class.baseLocalGame_0.Profile_0.Id);
							@class.baseLocalGame_0.string_0 = spawnPoint.Infiltration;
							BaseLocalGame<T> baseLocalGame_ = @class.baseLocalGame_0;
							int num2 = @class.baseLocalGame_0.int_0 + 1;
							baseLocalGame_.int_0 = num2;
							int playerId = num2;
							Player.EUpdateMode armsUpdateMode = Player.EUpdateMode.Auto;
							if (BackendConfigAbstractClass.Config.UseHandsFastAnimator)
							{
								armsUpdateMode = Player.EUpdateMode.Manual;
							}
							if (@class.baseLocalGame_0.localRaidSettings_0 != null && @class.baseLocalGame_0.localRaidSettings_0.mode == ELocalMode.PVE_OFFLINE)
							{
								BaseLocalGame<T>.Class1634 class2 = new BaseLocalGame<T>.Class1634();
								BaseLocalGame<T>.Class1634 class3 = class2;
								LocationSettingsClass.Location selectedLocation = @class.baseLocalGame_0.localRaidSettings_0.selectedLocation;
								class3.accessKeys = ((selectedLocation != null) ? selectedLocation.AccessKeys : null);
								if (class2.accessKeys != null && class2.accessKeys.Length != 0)
								{
									IEnumerable<Item> playerItems = @class.baseLocalGame_0.Profile_0.Inventory.GetPlayerItems(EPlayerItems.Equipment);
									Item item = (playerItems != null) ? playerItems.FirstOrDefault(new Func<Item, bool>(class2.method_0)) : null;
									if (item != null)
									{
										@class.baseLocalGame_0.method_6(@class.baseLocalGame_0.Profile_0, item.Id);
									}
								}
							}
							taskAwaiter_ = @class.baseLocalGame_0.vmethod_3(@class.baseLocalGame_0.GameWorld_0, playerId, spawnPoint.Position, spawnPoint.Rotation, "Player", "", EPointOfView.FirstPerson, @class.baseLocalGame_0.Profile_0, false, @class.baseLocalGame_0.UpdateQueue, armsUpdateMode, Player.EUpdateMode.Auto, BackendConfigAbstractClass.Config.CharacterController.ClientPlayerMode, new Func<float>(BaseLocalGame<T>.Class1631.class1631_0.method_1), new Func<float>(BaseLocalGame<T>.Class1631.class1631_0.method_2), new GClass2268(), @class.baseLocalGame_0.iSession, (@class.baseLocalGame_0.localRaidSettings_0 != null) ? @class.baseLocalGame_0.localRaidSettings_0.mode : ELocalMode.TRAINING).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<LocalPlayer>, BaseLocalGame<T>.Class1633.Struct528>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter<LocalPlayer>);
							this.int_0 = -1;
						}
						LocalPlayer result = taskAwaiter_.GetResult();
						result.Location = @class.baseLocalGame_0.Location_0.Id;
						result.OnEpInteraction += @class.baseLocalGame_0.OnEpInteraction;
						result.OnStatisticsShot = (Action<Item, AmmoItemClass>)Delegate.Combine(result.OnStatisticsShot, new Action<Item, AmmoItemClass>(@class.baseLocalGame_0.method_5));
						result2 = result;
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult(result2);
				}

				// Token: 0x06016078 RID: 90232 RVA: 0x00268D10 File Offset: 0x00266F10
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012B16 RID: 76566
				public int int_0;

				// Token: 0x04012B17 RID: 76567
				public AsyncTaskMethodBuilder<LocalPlayer> asyncTaskMethodBuilder_0;

				// Token: 0x04012B18 RID: 76568
				public BaseLocalGame<T>.Class1633 class1633_0;

				// Token: 0x04012B19 RID: 76569
				[NonSerialized]
				public TaskAwaiter<LocalPlayer> TaskAwaiter_0;
			}
		}

		// Token: 0x02002BD3 RID: 11219
		[CompilerGenerated]
		public class Class1634
		{
			// Token: 0x06012EAF RID: 77487 RVA: 0x002459ED File Offset: 0x00243BED
			public bool method_0(Item equippedItem)
			{
				return this.accessKeys.Contains(equippedItem.StringTemplateId);
			}

			// Token: 0x0400F78C RID: 63372
			public string[] accessKeys;
		}

		// Token: 0x02002BD4 RID: 11220
		[CompilerGenerated]
		public class Class1635
		{
			// Token: 0x06012EB1 RID: 77489 RVA: 0x00245A08 File Offset: 0x00243C08
			public bool method_0(Item item)
			{
				return item.Id == this.keyId;
			}

			// Token: 0x0400F78D RID: 63373
			public string keyId;
		}

		// Token: 0x02002BD5 RID: 11221
		[CompilerGenerated]
		public class Class1636
		{
			// Token: 0x06012EB3 RID: 77491 RVA: 0x006A6C8C File Offset: 0x006A4E8C
			public void method_0()
			{
				this.baseLocalGame_0.gameUI_0.TimerPanel.Close();
				if (this.baseLocalGame_0.gparam_0 != null)
				{
					this.baseLocalGame_0.gparam_0.vmethod_1();
				}
				CurrentScreenSingletonClass.Instance.CloseAllScreensForced();
				this.baseLocalGame_0.method_15(this.profileId, this.exitStatus, this.exitName, this.delay).HandleExceptions();
			}

			// Token: 0x0400F78E RID: 63374
			public BaseLocalGame<T> baseLocalGame_0;

			// Token: 0x0400F78F RID: 63375
			public string profileId;

			// Token: 0x0400F790 RID: 63376
			public ExitStatus exitStatus;

			// Token: 0x0400F791 RID: 63377
			public string exitName;

			// Token: 0x0400F792 RID: 63378
			public float delay;
		}

		// Token: 0x02002BD6 RID: 11222
		[CompilerGenerated]
		public class Class1637
		{
			// Token: 0x06012EB5 RID: 77493 RVA: 0x006A6D10 File Offset: 0x006A4F10
			public void method_0()
			{
				this.baseLocalGame_0.callback_0(new Result<ExitStatus, TimeSpan, MetricsClass>(this.exitStatus, this.duration, this.baseLocalGame_0.vmethod_7()));
				UIEventSystem.Instance.Enable();
				if (this.baseLocalGame_0.gclass24_0 != null)
				{
					this.baseLocalGame_0.gclass24_0.Dispose();
					this.baseLocalGame_0.gclass24_0 = null;
				}
			}

			// Token: 0x0400F793 RID: 63379
			public BaseLocalGame<T> baseLocalGame_0;

			// Token: 0x0400F794 RID: 63380
			public ExitStatus exitStatus;

			// Token: 0x0400F795 RID: 63381
			public TimeSpan duration;
		}
	}
}
