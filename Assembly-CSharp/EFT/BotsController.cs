using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Game.Spawning;
using EFT.Interactive;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

namespace EFT
{
	// Token: 0x02000FE6 RID: 4070
	public class BotsController : IZones
	{
		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06007DFD RID: 32253 RVA: 0x001CC1AA File Offset: 0x001CA3AA
		public static WildSpawnType[] AllTypes
		{
			get
			{
				WildSpawnType[] result;
				if ((result = BotsController.AllTypes_1) == null)
				{
					result = (BotsController.AllTypes_1 = (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType)));
				}
				return result;
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06007DFE RID: 32254 RVA: 0x001CC1CF File Offset: 0x001CA3CF
		// (set) Token: 0x06007DFF RID: 32255 RVA: 0x001CC1D7 File Offset: 0x001CA3D7
		public AITaskManager AiTaskManager { get; set; }

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06007E00 RID: 32256 RVA: 0x001CC1E0 File Offset: 0x001CA3E0
		// (set) Token: 0x06007E01 RID: 32257 RVA: 0x001CC1E8 File Offset: 0x001CA3E8
		public BotsEventsController EventsController { get; set; }

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06007E02 RID: 32258 RVA: 0x001CC1F1 File Offset: 0x001CA3F1
		// (set) Token: 0x06007E03 RID: 32259 RVA: 0x001CC1F9 File Offset: 0x001CA3F9
		public IBotGame BotGame { get; set; }

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06007E04 RID: 32260 RVA: 0x001CC202 File Offset: 0x001CA402
		public AICoversData CoversData
		{
			get
			{
				return this.CoversData_1;
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06007E05 RID: 32261 RVA: 0x001CC20A File Offset: 0x001CA40A
		public GameDateTime GameDateTime
		{
			get
			{
				return this.BotGame.GameDateTime;
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06007E06 RID: 32262 RVA: 0x001CC217 File Offset: 0x001CA417
		public bool IsEnable
		{
			get
			{
				return this.BotSpawner_1 != null;
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06007E07 RID: 32263 RVA: 0x001CC222 File Offset: 0x001CA422
		public int AliveAndLoadingBotsCount
		{
			get
			{
				return this.BotSpawner_1.AliveAndLoadingBotsCount;
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06007E08 RID: 32264 RVA: 0x001CC22F File Offset: 0x001CA42F
		public int AliveLoadingDelayedBotsCount
		{
			get
			{
				return this.BotSpawner_1.AllBotsWithDelayed;
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06007E09 RID: 32265 RVA: 0x001CC23C File Offset: 0x001CA43C
		public BotSpawner BotSpawner
		{
			get
			{
				return this.BotSpawner_1;
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06007E0A RID: 32266 RVA: 0x001CC244 File Offset: 0x001CA444
		// (set) Token: 0x06007E0B RID: 32267 RVA: 0x001CC24C File Offset: 0x001CA44C
		public IPlayersCollection Players { get; set; }

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06007E0C RID: 32268 RVA: 0x001CC255 File Offset: 0x001CA455
		// (set) Token: 0x06007E0D RID: 32269 RVA: 0x001CC25D File Offset: 0x001CA45D
		public BotsPlantedMinesController PlantedMines { get; set; }

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06007E0E RID: 32270 RVA: 0x001CC266 File Offset: 0x001CA466
		public BotTradersServices BotTradersServices
		{
			get
			{
				return this.BotTradersServices_1;
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06007E0F RID: 32271 RVA: 0x001CC26E File Offset: 0x001CA46E
		// (set) Token: 0x06007E10 RID: 32272 RVA: 0x001CC276 File Offset: 0x001CA476
		public BotSpawnLimiter BotSpawnLimiter { get; set; }

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06007E11 RID: 32273 RVA: 0x001CC27F File Offset: 0x001CA47F
		// (set) Token: 0x06007E12 RID: 32274 RVA: 0x001CC287 File Offset: 0x001CA487
		public BotsSmokesVisionSystem BotSmokesVisionSystem { get; set; }

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06007E13 RID: 32275 RVA: 0x0046E420 File Offset: 0x0046C620
		public bool IsPvE
		{
			get
			{
				TarkovApplication tarkovApplication;
				return TarkovApplication.Exist(out tarkovApplication) && (tarkovApplication.CurrentRaidSettings.IsPveOffline || tarkovApplication.CurrentRaidSettings.Local);
			}
		}

		// Token: 0x06007E14 RID: 32276 RVA: 0x0046E454 File Offset: 0x0046C654
		public BotsController()
		{
			this.Connections = new GClass412();
			this.CutController = new GClass636();
			this.Bots = new BotsClass(this.Connections);
			this.BotTradersServices_1 = new BotTradersServices(this);
			this.BotSpawnLimiter = new BotSpawnLimiter(this);
		}

		// Token: 0x06007E15 RID: 32277 RVA: 0x0046E4BC File Offset: 0x0046C6BC
		public void Init(IBotGame botGame, IBotCreator botCreator, BotZone[] botZones, ISpawnSystem spawnSystem, BotLocationModifier botLocationModifier, bool botEnable, bool freeForAll, bool enableWaveControl, bool online, bool haveSectants, [NotNull] IPlayersCollection players, string openZones, LocationSettingsClass.Location.EventsDataClass events)
		{
			BotsController.smethod_0();
			this.BotGame = botGame;
			this.Players = players;
			this.CoversData_1 = AICoversData.CreateOrFind(true);
			this.CoversData_1.RestoreData();
			this.CoversData_1.CachePoints();
			BotCoverBounds.DisableAllCoilliders();
			BotDoorsController.CreateOrFind(false).RefreshData(this);
			BotCreationDataClass.ProfilesLoadingProcess = 0;
			if (Singleton<IBotGame>.Instantiated)
			{
				Singleton<IBotGame>.Release(Singleton<IBotGame>.Instance);
			}
			Singleton<IBotGame>.Create(this.BotGame);
			this.PlantedMines = new BotsPlantedMinesController(this.CoversData_1);
			this.StationaryWeapons = GClass870.FindUnityObjectOfType<AIStationaryController>();
			this.StationaryWeapons.Init(this.CoversData_1.AICorePointsHolder);
			this.AiTaskManager = new AITaskManager();
			this.ZonesLeaveController = new ZoneLeaveControllerClass(this.Bots, botGame.GameDateTime, botZones, haveSectants, this.MaxCount, players);
			this.ArtilleryZonesController = new GClass1874(this);
			this.ArtilleryZonesController.Activate();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Singleton<GClass620>.Create(new GClass620());
			Singleton<GClass620>.Instance.SetSettings(this.BotPresets, this.BotScatterings, botLocationModifier, this.IsPvE);
			this.OnlineDependenceSettings = new GClass3597(online);
			BotSettingsRepoClass.Init();
			if (DebugBotData.UseDebugData)
			{
				DebugBotData.Instance.InitMessage();
				if (!botEnable)
				{
					UnityEngine.Debug.LogError("Really? You are using DebugBotData, but you turned off bots? Why??? ");
					botEnable = true;
					UnityEngine.Debug.LogError("Bots turned ON!!! (If u still want to play without bots but with DBD write code)");
				}
			}
			if (DebugBotData.UseDebugData && DebugBotData.Instance.FreeForAllOverride)
			{
				freeForAll = DebugBotData.Instance.FreeForAll;
			}
			this.EventsController = new BotsEventsController(this.BotGame.GameDateTime, this.Bots, this.ZonesLeaveController, this.BotSpawner_1, this.CoversData.AIPlaceInfoHolder, events, this.CoversData);
			this.method_2();
			GClass369.Init();
			this.CanSpawn = botEnable;
			for (int i = 0; i < botZones.Length; i++)
			{
				botZones[i].Init(botLocationModifier, this);
			}
			this.BotLocationModifier = (botLocationModifier ?? new BotLocationModifier());
			this.BotLocationModifier.Validate();
			List<BotZone> list = new List<BotZone>();
			foreach (BotZone botZone in botZones)
			{
				if (botZone.SpawnPointMarkers.Count != 0)
				{
					list.Add(botZone);
				}
			}
			if (list.Count <= 0)
			{
				this.CanSpawn = false;
			}
			Dictionary<PatrolPoint, BotZone> dictionary = this.method_1(botZones);
			botZones = list.ToArray();
			this.BotSpawner_1 = new GClass1890(botCreator, botGame, botZones, this.Bots, spawnSystem, this.MaxCount, freeForAll, dictionary, openZones);
			this.BotSpawner_1.SetMaxBots(this.MaxCount);
			if (DebugBotData.UseDebugData)
			{
				DebugBotData.Instance.StartUseAutoRespawn(this.BotSpawner_1, this.Bots, this.BotSpawner_1.Groups);
			}
			this.SpawnControlScenario = new GClass678();
			if (enableWaveControl)
			{
				this.SpawnControlScenario.Init(this.BotSpawner_1, dictionary);
			}
			if (Singleton<BotEventHandler>.Instantiated)
			{
				if (this.CanSpawn)
				{
					Singleton<BotEventHandler>.Instance.OnKill += this.method_11;
					Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_12;
					Singleton<BotEventHandler>.Instance.OnGrenadeThrow += this.method_5;
					Singleton<BotEventHandler>.Instance.OnGrenadeExplosive += this.method_3;
					Singleton<BotEventHandler>.Instance.OnRocketExplosive += this.method_4;
					Singleton<BotEventHandler>.Instance.OnApplyLighthouseKeeperFriendlyUsecs += this.method_6;
					Singleton<BotEventHandler>.Instance.OnApplyLighthouseKeeperFriendlyZryachiy += this.method_7;
				}
				Singleton<BotEventHandler>.Instance.OnApplyTraderServiceBtrSupport += this.method_8;
				Singleton<BotEventHandler>.Instance.OnStopTraderServiceBtrSupport += this.method_9;
				Singleton<BotEventHandler>.Instance.OnInterruptTraderServiceBtrSupportByBetrayer += this.method_10;
			}
			this.Connections.Activate();
			if (this.BotGame != null)
			{
				this.BotGame.UpdateByUnity += this.method_0;
			}
			stopwatch.Stop();
			this.ZonesLeaveController.Activate();
			this.AICoreController.Activate();
			this.EventsController.Activate();
			this.CutController.Init(this, botZones);
			this.PlantedMines.Activate();
			this.CutController.Init(this, botZones);
			this.BotSmokesVisionSystem = new BotsSmokesVisionSystem(this.Bots, this.CoversData_1);
			if (this.CoversData_1.Patrols != null && this.CoversData_1.Patrols.LootPointClusters != null)
			{
				foreach (AILootPointsCluster ailootPointsCluster in this.CoversData_1.Patrols.LootPointClusters)
				{
					ailootPointsCluster.CollectActualSpawnedLoot(Singleton<GameWorld>.Instance.AllLoot);
				}
			}
		}

		// Token: 0x06007E16 RID: 32278 RVA: 0x0046E994 File Offset: 0x0046CB94
		public static void smethod_0()
		{
			if (MonoBehaviourSingleton<ServerSpatialController>.Instantiated)
			{
				ServerSpatialController instance = MonoBehaviourSingleton<ServerSpatialController>.Instance;
				if (!instance.Restored)
				{
					instance.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06007E17 RID: 32279 RVA: 0x001CC290 File Offset: 0x001CA490
		public void Disable()
		{
			this.CanSpawn = false;
		}

		// Token: 0x06007E18 RID: 32280 RVA: 0x001CC299 File Offset: 0x001CA499
		public void DebugSpawnErrorCase()
		{
		}

		// Token: 0x06007E19 RID: 32281 RVA: 0x0046E9C4 File Offset: 0x0046CBC4
		public void method_0()
		{
			this.ArtilleryZonesController.ManualUpdate();
			this.AICoreController.Update();
			this.BotSmokesVisionSystem.Update();
			this.AiTaskManager.Update();
			this.Bots.UpdateByUnity();
			this.EventsController.ManualUpdate();
		}

		// Token: 0x06007E1A RID: 32282 RVA: 0x001CC29B File Offset: 0x001CA49B
		public BotZoneGroupsDictionary Groups()
		{
			return this.BotSpawner_1.Groups;
		}

		// Token: 0x06007E1B RID: 32283 RVA: 0x0046EA14 File Offset: 0x0046CC14
		public Dictionary<PatrolPoint, BotZone> method_1(BotZone[] zones)
		{
			Dictionary<PatrolPoint, BotZone> dictionary = new Dictionary<PatrolPoint, BotZone>();
			foreach (BotZone botZone in zones)
			{
				PatrolWay[] patrolWays = botZone.PatrolWays;
				for (int j = 0; j < patrolWays.Length; j++)
				{
					foreach (PatrolPoint key in patrolWays[j].Points)
					{
						dictionary.Add(key, botZone);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06007E1C RID: 32284 RVA: 0x0046EAA8 File Offset: 0x0046CCA8
		public void method_2()
		{
			IEnumerable<AIPlaceInfo> allObjects = LocationScene.GetAllObjects<AIPlaceInfo>(false);
			Door[] allDoors = GClass870.FindUnityObjectsOfType<Door>();
			foreach (AIPlaceInfo aiplaceInfo in allObjects)
			{
				aiplaceInfo.Init(allDoors, this);
			}
		}

		// Token: 0x06007E1D RID: 32285 RVA: 0x0046EAFC File Offset: 0x0046CCFC
		public void method_3(Vector3 explosionPosition, string playerProfileID, bool isSmoke, float smokeRadius, float smokeLifeTime, int throwableId)
		{
			if (playerProfileID == null)
			{
				UnityEngine.Debug.LogError("player is null");
				return;
			}
			IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(playerProfileID);
			if (alivePlayerBridgeByProfileID == null)
			{
				return;
			}
			Singleton<BotEventHandler>.Instance.PlaySound(alivePlayerBridgeByProfileID.iPlayer, explosionPosition, 190f, AISoundType.gun);
			Vector3 position = alivePlayerBridgeByProfileID.iPlayer.Position;
			if (!isSmoke)
			{
				return;
			}
			float radius = smokeRadius * LocalBotSettingsProviderClass.Core.SMOKE_GRENADE_RADIUS_COEF;
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups())
			{
				foreach (BotsGroup botsGroup in keyValuePair.Value.GetGroups(true))
				{
					botsGroup.AddSmokePlace(explosionPosition, smokeLifeTime, radius, position);
				}
			}
			this.BotSmokesVisionSystem.TryAddGrenade(throwableId, explosionPosition);
		}

		// Token: 0x06007E1E RID: 32286 RVA: 0x0046EBFC File Offset: 0x0046CDFC
		public void method_4(Vector3 explosionPosition, string playerProfileID)
		{
			if (playerProfileID == null)
			{
				UnityEngine.Debug.LogError("player is null");
				return;
			}
			IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(playerProfileID);
			if (alivePlayerBridgeByProfileID == null)
			{
				return;
			}
			Singleton<BotEventHandler>.Instance.PlaySound(alivePlayerBridgeByProfileID.iPlayer, explosionPosition, 190f, AISoundType.gun);
		}

		// Token: 0x06007E1F RID: 32287 RVA: 0x0046EC40 File Offset: 0x0046CE40
		public void method_5(Grenade grenade, Vector3 position, Vector3 force, float mass)
		{
			Vector3 danger = GClass577.FindDangerPoint(position, force, mass);
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				botOwner.BewareGrenade.AddGrenadeDanger(danger, grenade);
			}
		}

		// Token: 0x06007E20 RID: 32288 RVA: 0x001CC2A8 File Offset: 0x001CA4A8
		public void method_6(Player player)
		{
			this.BotTradersServices_1.LighthouseKeeperServices.OnFriendlyExUsecPurchased(player);
		}

		// Token: 0x06007E21 RID: 32289 RVA: 0x001CC2BB File Offset: 0x001CA4BB
		public void method_7(Player player)
		{
			this.BotTradersServices_1.LighthouseKeeperServices.OnFriendlyZryachiyPurchased(player);
		}

		// Token: 0x06007E22 RID: 32290 RVA: 0x001CC2CE File Offset: 0x001CA4CE
		public void method_8(List<Player> passengers)
		{
			this.BotTradersServices_1.BTRServices.OnBTRSupportPurchased(passengers);
		}

		// Token: 0x06007E23 RID: 32291 RVA: 0x001CC2E1 File Offset: 0x001CA4E1
		public void method_9()
		{
			this.BotTradersServices_1.BTRServices.OnBTRSupportStop();
		}

		// Token: 0x06007E24 RID: 32292 RVA: 0x001CC2F3 File Offset: 0x001CA4F3
		public void method_10(Player player)
		{
			this.BotTradersServices_1.BTRServices.OnBTRSupportInterruptedByBetrayer(player);
		}

		// Token: 0x06007E25 RID: 32293 RVA: 0x0046ECA4 File Offset: 0x0046CEA4
		public Vector3? GetBossPosition(BotZone zone, Vector3? closestBossPos)
		{
			if (closestBossPos != null)
			{
				return new Vector3?(closestBossPos.Value);
			}
			BotZoneGroupsDictionary botZoneGroupsDictionary = this.Groups();
			GClass575 gclass;
			if (botZoneGroupsDictionary == null || !botZoneGroupsDictionary.TryGetValue(zone, out gclass))
			{
				return null;
			}
			BotsGroup botsGroup = null;
			foreach (WildSpawnType spawnType in BotsController.AllTypes)
			{
				botsGroup = gclass.Group(true, spawnType);
				if (botsGroup != null && botsGroup.MembersCount > 0)
				{
					break;
				}
			}
			if (botsGroup != null && botsGroup.MembersCount > 0)
			{
				for (int j = 0; j < botsGroup.MembersCount; j++)
				{
					BotOwner botOwner = botsGroup.Member(j);
					if (botOwner.Profile.Info.Settings.Role.IsBoss())
					{
						return new Vector3?(botOwner.Position);
					}
				}
				return new Vector3?(botsGroup.Member(0).Position);
			}
			return null;
		}

		// Token: 0x06007E26 RID: 32294 RVA: 0x0046ED98 File Offset: 0x0046CF98
		public ISpawnPoint[] ZoneSpawnPoints(string zoneName)
		{
			if (this.BotSpawner_1 == null || !this.CanSpawn)
			{
				return Array.Empty<ISpawnPoint>();
			}
			BotZone zoneByName = this.BotSpawner_1.GetZoneByName(zoneName);
			if (!(zoneByName != null))
			{
				return Array.Empty<ISpawnPoint>();
			}
			return zoneByName.SpawnPoints;
		}

		// Token: 0x06007E27 RID: 32295 RVA: 0x0046EDE0 File Offset: 0x0046CFE0
		public IEnumerable<string> ZoneNames(bool canBeSnipe)
		{
			if (this.BotSpawner_1 != null && this.CanSpawn)
			{
				return this.BotSpawner_1.SpawnZones(canBeSnipe).Select(new Func<BotZone, string>(BotsController.Class1152.class1152_0.method_0)).ToArray<string>();
			}
			return Enumerable.Empty<string>();
		}

		// Token: 0x06007E28 RID: 32296 RVA: 0x001CC306 File Offset: 0x001CA506
		public ISpawnPoint[] AllZonesSpawnPoints(bool canBeSnipe)
		{
			return this.BotSpawner_1.SpawnZones(canBeSnipe).SelectMany(new Func<BotZone, IEnumerable<ISpawnPoint>>(BotsController.Class1152.class1152_0.method_1)).ToArray<ISpawnPoint>();
		}

		// Token: 0x06007E29 RID: 32297 RVA: 0x0046EE38 File Offset: 0x0046D038
		public Task ActivateBotsByWave(BotWaveDataClass wave)
		{
			BotsController.Struct290 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botsController_0 = this;
			@struct.wave = wave;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotsController.Struct290>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007E2A RID: 32298 RVA: 0x001CC33D File Offset: 0x001CA53D
		public void ActivateBotsByWave(BossLocationSpawn wave)
		{
			if (this.BotSpawner_1 != null && this.CanSpawn)
			{
				this.BotSpawner_1.ActivateBotsByWave(wave);
			}
		}

		// Token: 0x06007E2B RID: 32299 RVA: 0x001CC35B File Offset: 0x001CA55B
		public void ActivateBotsWithoutWave(int count, IGetProfileData data)
		{
			if (this.BotSpawner_1 != null && this.CanSpawn)
			{
				this.BotSpawner_1.ActivateBotsWithoutWave(count, data).HandleExceptions();
			}
		}

		// Token: 0x06007E2C RID: 32300 RVA: 0x0046EE84 File Offset: 0x0046D084
		public void method_11(IPlayer killer, IPlayer target)
		{
			if (!target.AIData.IsBossOrFollowerRequireRevenge() && killer.Loyalty.WasAttackedBy(target))
			{
				return;
			}
			if (target.AIData.IsAI && killer.AIData.IsAI)
			{
				WildSpawnType role = killer.AIData.BotOwner.Profile.Info.Settings.Role;
				if (target.AIData.BotOwner.Settings.GetAlwaysFriendlyBotTypes().Contains(role))
				{
					return;
				}
			}
			float num = LocalBotSettingsProviderClass.Core.DEAD_AGR_DIST * LocalBotSettingsProviderClass.Core.DEAD_AGR_DIST;
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				if (botOwner.Side != target.Side && (botOwner.Transform.position - target.Transform.position).sqrMagnitude < num)
				{
					botOwner.Tactic.AggressionChange(botOwner.Settings.FileSettings.Mind.FRIEND_AGR_KILL);
				}
			}
			if (!killer.AIData.IsAI && !target.Loyalty.CanBeFreeKilled && killer.Profile.Info.Side == EPlayerSide.Savage && target.Profile.Info.Side == EPlayerSide.Savage && target.Profile.Info.Settings.Role != WildSpawnType.pmcBEAR && target.Profile.Info.Settings.Role != WildSpawnType.pmcUSEC && target.Profile.Info.Settings.Role != WildSpawnType.pmcBot && target.Profile.Info.Settings.Role != WildSpawnType.exUsec && target.Profile.Info.Settings.Role != WildSpawnType.arenaFighter)
			{
				foreach (BotOwner botOwner2 in this.BotSpawner_1.GetAllBotsNearTarget(killer.Transform.position, (float)LocalBotSettingsProviderClass.Core.SAVAGE_KILL_DIST))
				{
					BotsGroup botsGroup = botOwner2.BotsGroup;
					if (!botsGroup.Enemies.ContainsKey(target) && !botsGroup.Enemies.ContainsKey(killer) && !botsGroup.InitialFileSettings.Boss.NOT_ADD_TO_ENEMY_ON_KILLS)
					{
						botsGroup.AddEnemy(killer, EBotEnemyCause.byKill);
					}
				}
			}
			if (target.AIData.IsBossOrFollowerRequireRevenge() && !killer.AIData.IsAI && !target.Loyalty.CanBeFreeKilled)
			{
				this.AddEnemyToAllGroupsInBotZone(killer, target, target);
			}
		}

		// Token: 0x06007E2D RID: 32301 RVA: 0x0046F154 File Offset: 0x0046D354
		public void method_12(DamageInfoStruct damageInfo, Player target)
		{
			try
			{
				IPlayerOwner player = damageInfo.Player;
				if (player != null && !(target == null))
				{
					if (!player.IsAI && !target.Loyalty.CanBeFreeKilled)
					{
						this.AddEnemyToAllGroupsInBotZone(player.iPlayer, target, target);
						if (!target.IsAI)
						{
							Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
							if (alivePlayerByProfileID != null)
							{
								alivePlayerByProfileID.Loyalty.MarkAsCanBeFreeKilled();
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}

		// Token: 0x06007E2E RID: 32302 RVA: 0x0046F1E8 File Offset: 0x0046D3E8
		public void AddEnemyToAllGroupsInBotZone(IPlayer aggressor, IPlayer groupOwner, IPlayer target)
		{
			if (!groupOwner.IsAI)
			{
				return;
			}
			BotZone botZone = groupOwner.AIData.BotOwner.BotsGroup.BotZone;
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups())
			{
				if (!(keyValuePair.Key != botZone))
				{
					foreach (BotsGroup botsGroup in keyValuePair.Value.GetGroups(true))
					{
						if (!botsGroup.HaveFollowTarget(aggressor) && !botsGroup.Enemies.ContainsKey(aggressor) && !botsGroup.HaveMemberWithRole(WildSpawnType.gifter) && !botsGroup.InitialBotType.IsSectant() && !botsGroup.InitialFileSettings.Boss.NOT_ADD_TO_ENEMY_ON_KILLS && botsGroup.ShallRevengeFor(target))
						{
							botsGroup.AddEnemy(aggressor, EBotEnemyCause.AddEnemyToAllGroupsInBotZone);
						}
					}
				}
			}
		}

		// Token: 0x06007E2F RID: 32303 RVA: 0x0046F30C File Offset: 0x0046D50C
		public void AddEnemyToAllGroups(IPlayer aggressor, IPlayer groupOwner, IPlayer target)
		{
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups())
			{
				foreach (BotsGroup botsGroup in keyValuePair.Value.GetGroups(true))
				{
					if (!botsGroup.HaveFollowTarget(aggressor) && !botsGroup.Enemies.ContainsKey(aggressor) && !botsGroup.InitialFileSettings.Boss.NOT_ADD_TO_ENEMY_ON_KILLS && botsGroup.ShallRevengeFor(target))
					{
						botsGroup.AddEnemy(aggressor, EBotEnemyCause.AddEnemyToAllGroups);
					}
				}
			}
		}

		// Token: 0x06007E30 RID: 32304 RVA: 0x001CC37F File Offset: 0x001CA57F
		public BotZone GetClosestZone(Vector3 position, out float dist)
		{
			return this.BotSpawner_1.GetClosestZone(position, out dist);
		}

		// Token: 0x06007E31 RID: 32305 RVA: 0x0046F3DC File Offset: 0x0046D5DC
		public void StopGettingInfo()
		{
			this.Connections.Stop();
			GClass678 spawnControlScenario = this.SpawnControlScenario;
			if (spawnControlScenario != null)
			{
				spawnControlScenario.Dispose();
			}
			BotSpawner botSpawner_ = this.BotSpawner_1;
			if (botSpawner_ != null)
			{
				botSpawner_.Stop();
			}
			if (this.BotGame != null)
			{
				this.BotGame.UpdateByUnity -= this.method_0;
			}
			BotEventHandler instance = Singleton<BotEventHandler>.Instance;
			if (instance != null)
			{
				instance.Stop();
			}
			this.ArtilleryZonesController.Dispose();
			this.PlantedMines.Dispose();
			this.CutController.Dispose();
			this.Bots.Stop();
			this.EventsController.Dispose();
			this.AICoreController.Stop();
			this.AiTaskManager.Dispose();
			this.BotTradersServices_1.Dispose();
			StaticManager.Instance.TimerManager.StopAllTimers();
		}

		// Token: 0x06007E32 RID: 32306 RVA: 0x001CC38E File Offset: 0x001CA58E
		public void DestroyInfo(Player player)
		{
			if (this.BotSpawner_1 != null)
			{
				this.BotSpawner_1.DeletePlayer(player);
				player.AIData.Dispose();
			}
		}

		// Token: 0x06007E33 RID: 32307 RVA: 0x001CC3AF File Offset: 0x001CA5AF
		public void AddActivePLayer(Player player)
		{
			if (this.BotSpawner_1 != null)
			{
				this.BotSpawner_1.AddPlayer(player);
			}
		}

		// Token: 0x06007E34 RID: 32308 RVA: 0x001CC3C5 File Offset: 0x001CA5C5
		[CanBeNull]
		public BotOwner ClosestBotToPoint(Vector3 p)
		{
			return this.BotSpawner_1.ClosestBotToPoint(p);
		}

		// Token: 0x06007E35 RID: 32309 RVA: 0x0046F4AC File Offset: 0x0046D6AC
		public void SetSettings(int maxCount, BotPresetClass[] botPresets, GClass612[] botScatterings)
		{
			this.BotPresets = botPresets;
			this.BotScatterings = botScatterings;
			if (DebugBotData.UseDebugData)
			{
				this.MaxCount = DebugBotData.Instance.MaxBotsCount;
			}
			else
			{
				this.MaxCount = maxCount;
			}
			if (this.BotSpawner_1 != null)
			{
				this.BotSpawner_1.SetMaxBots(this.MaxCount);
				this.ZonesLeaveController.SetMaxBots(this.MaxCount);
			}
		}

		// Token: 0x06007E36 RID: 32310 RVA: 0x001CC3D3 File Offset: 0x001CA5D3
		public static BotsController FindBotControllerEditorOnly()
		{
			IBotGame instance = Singleton<IBotGame>.Instance;
			if (instance == null)
			{
				return null;
			}
			return instance.BotsController;
		}

		// Token: 0x06007E37 RID: 32311 RVA: 0x0046F514 File Offset: 0x0046D714
		public bool DebugUpdateSettingsToAllBots()
		{
			if (this.Bots.Count > 0 && !LocalBotSettingsProviderClass.LoadExternal())
			{
				UnityEngine.Debug.LogError("can't load external files");
				return false;
			}
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				botOwner.Settings.DebugUpdateSettingsExternal(this.IsPvE);
			}
			return true;
		}

		// Token: 0x06007E38 RID: 32312 RVA: 0x0046F594 File Offset: 0x0046D794
		public bool DebugChangeParameter(string cls, string prm, object val)
		{
			using (IEnumerator<BotOwner> enumerator = this.Bots.BotOwners.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Settings.DebugChangeParameter(cls, prm, val))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06007E39 RID: 32313 RVA: 0x001CC3E5 File Offset: 0x001CA5E5
		public void SpawnBossDebug()
		{
			if (this.BotSpawner_1 != null)
			{
				this.BotSpawner_1.BossSpawner.InitBossSpawnDebug();
			}
		}

		// Token: 0x06007E3A RID: 32314 RVA: 0x0046F5F8 File Offset: 0x0046D7F8
		public void ResetGameDateTime(int hour)
		{
			DateTime dateTime = this.BotSpawner_1.BotGame.GameDateTime.Calculate();
			DateTime gameDateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Mathf.Min(hour, 23), dateTime.Minute, dateTime.Second, DateTimeKind.Utc);
			this.BotSpawner_1.BotGame.GameDateTime.Reset(gameDateTime);
		}

		// Token: 0x06007E3B RID: 32315 RVA: 0x001CC3FF File Offset: 0x001CA5FF
		public List<Player> GetAllBossPlayers()
		{
			return this.BotSpawner_1.GetAllBossPLayers();
		}

		// Token: 0x06007E3C RID: 32316 RVA: 0x001CC40C File Offset: 0x001CA60C
		public void BotDied(BotOwner botOwner)
		{
			if (this.BotSpawner_1 != null)
			{
				this.BotSpawner_1.BotDied(botOwner);
			}
		}

		// Token: 0x06007E3D RID: 32317 RVA: 0x001CC422 File Offset: 0x001CA622
		public void DebugSpawnServerAnyway()
		{
			this.BotSpawner_1.DebugSpawnAnyway();
		}

		// Token: 0x06007E3E RID: 32318 RVA: 0x001CC430 File Offset: 0x001CA630
		public void SetAllPlayersPursuitDebug()
		{
			this.BotSpawner_1.SetAllPlayersPursuitDebug();
		}

		// Token: 0x06007E3F RID: 32319 RVA: 0x001CC43D File Offset: 0x001CA63D
		public void DebugLogsAboultRemoveEnemies()
		{
			this.BotSpawner_1.DebugLogsAboultRemoveEnemies();
		}

		// Token: 0x06007E40 RID: 32320 RVA: 0x001CC44A File Offset: 0x001CA64A
		public string FullBotsCountInfo()
		{
			return this.BotSpawner_1.FullBotsCountInfo();
		}

		// Token: 0x06007E41 RID: 32321 RVA: 0x001CC457 File Offset: 0x001CA657
		public BotSpawner GetSpawner()
		{
			return this.BotSpawner_1;
		}

		// Token: 0x06007E42 RID: 32322 RVA: 0x0046F664 File Offset: 0x0046D864
		public void DevelopmentTeleportBot(Vector3 requestedPosition)
		{
			BotsController.Class1153 @class = new BotsController.Class1153();
			@class.requestedPosition = requestedPosition;
			List<BotOwner> list = this.Bots.BotOwners.ToList<BotOwner>();
			if (list.Count <= 0)
			{
				return;
			}
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(@class.requestedPosition, out navMeshHit, 20f, -1))
			{
				NavGraphVoxelSimple voxelSafe = this.CoversData.GetVoxelSafe(@class.requestedPosition, false);
				@class.closetsGroupPoint = this.CoversData.GetClosestsPointInVoxelesExtended((int)voxelSafe.IndexX, (int)voxelSafe.IndexY, (int)voxelSafe.IndexZ, 10, @class.requestedPosition, null, true);
				if (@class.closetsGroupPoint == null)
				{
					return;
				}
				@class.botsWithSameCG = list.Where(new Func<BotOwner, bool>(@class.method_0)).ToList<BotOwner>();
				if (@class.botsWithSameCG.Count <= 0)
				{
					return;
				}
				int nearEntity = GClass369.GetNearEntity(@class.botsWithSameCG.Count, new Func<int, Vector3>(@class.method_1));
				BotOwner botOwner = @class.botsWithSameCG[nearEntity];
				NavMeshPath navMeshPath = new NavMeshPath();
				if (NavMesh.CalculatePath(navMeshHit.position, @class.closetsGroupPoint.Position, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
				{
					botOwner.Memory.Spotted(false, null, null);
					botOwner.Memory.BotCurrentCoverInfo.SetCover(@class.closetsGroupPoint.GetById(botOwner.Id), true);
					botOwner.Mover.Stop();
					botOwner.Mover.Teleport(navMeshHit.position);
					botOwner.Transform.position = navMeshHit.position;
				}
			}
		}

		// Token: 0x06007E43 RID: 32323 RVA: 0x0046F804 File Offset: 0x0046DA04
		public void DevelopmentTeleportBot(BotOwner ownerToMove, Vector3 requestedPosition)
		{
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(requestedPosition, out navMeshHit, 20f, -1))
			{
				ownerToMove.Memory.Spotted(false, null, null);
				ownerToMove.Mover.Stop();
				ownerToMove.GetPlayer.Teleport(navMeshHit.position, false);
			}
		}

		// Token: 0x04006AD4 RID: 27348
		public GClass3597 OnlineDependenceSettings;

		// Token: 0x04006AD5 RID: 27349
		[NonSerialized]
		public static WildSpawnType[] AllTypes_1;

		// Token: 0x04006AD6 RID: 27350
		public readonly BotsClass Bots;

		// Token: 0x04006AD7 RID: 27351
		[NonSerialized]
		public bool CanSpawn;

		// Token: 0x04006AD8 RID: 27352
		[NonSerialized]
		public BotSpawner BotSpawner_1;

		// Token: 0x04006AD9 RID: 27353
		public AICoreControllerClass AICoreController = new AICoreControllerClass();

		// Token: 0x04006ADB RID: 27355
		public AIStationaryController StationaryWeapons;

		// Token: 0x04006ADD RID: 27357
		[NonSerialized]
		public GClass412 Connections;

		// Token: 0x04006ADE RID: 27358
		[NonSerialized]
		public AICoversData CoversData_1;

		// Token: 0x04006AE0 RID: 27360
		public ZoneLeaveControllerClass ZonesLeaveController;

		// Token: 0x04006AE1 RID: 27361
		public GClass1874 ArtilleryZonesController;

		// Token: 0x04006AE2 RID: 27362
		public readonly Dictionary<GameObject, ELookObstacleType> AILayerLookObstaclesCache = new Dictionary<GameObject, ELookObstacleType>();

		// Token: 0x04006AE3 RID: 27363
		[NonSerialized]
		public int MaxCount;

		// Token: 0x04006AE4 RID: 27364
		public BotLocationModifier BotLocationModifier;

		// Token: 0x04006AE5 RID: 27365
		public GClass636 CutController;

		// Token: 0x04006AE6 RID: 27366
		[NonSerialized]
		public GClass678 SpawnControlScenario;

		// Token: 0x04006AE7 RID: 27367
		[NonSerialized]
		public BotPresetClass[] BotPresets;

		// Token: 0x04006AE8 RID: 27368
		[NonSerialized]
		public GClass612[] BotScatterings;

		// Token: 0x04006AEB RID: 27371
		[NonSerialized]
		public BotTradersServices BotTradersServices_1;

		// Token: 0x02002931 RID: 10545
		[CompilerGenerated]
		[Serializable]
		public class Class1152
		{
			// Token: 0x06012235 RID: 74293 RVA: 0x0023D40F File Offset: 0x0023B60F
			public string method_0(BotZone zone)
			{
				return zone.NameZone;
			}

			// Token: 0x06012236 RID: 74294 RVA: 0x0023D417 File Offset: 0x0023B617
			public IEnumerable<ISpawnPoint> method_1(BotZone zone)
			{
				return zone.SpawnPoints;
			}

			// Token: 0x0400EC46 RID: 60486
			public static readonly BotsController.Class1152 class1152_0 = new BotsController.Class1152();

			// Token: 0x0400EC47 RID: 60487
			public static Func<BotZone, string> func_0;

			// Token: 0x0400EC48 RID: 60488
			public static Func<BotZone, IEnumerable<ISpawnPoint>> func_1;
		}

		// Token: 0x02002932 RID: 10546
		[CompilerGenerated]
		public class Class1153
		{
			// Token: 0x06012238 RID: 74296 RVA: 0x0023D427 File Offset: 0x0023B627
			public bool method_0(BotOwner x)
			{
				return x.CoverSearchInfo.ConnectionGroupId == this.closetsGroupPoint.ConnectionGroup;
			}

			// Token: 0x06012239 RID: 74297 RVA: 0x0023D441 File Offset: 0x0023B641
			public Vector3 method_1(int i)
			{
				return this.botsWithSameCG[i].Position - this.requestedPosition;
			}

			// Token: 0x0400EC49 RID: 60489
			public Vector3 requestedPosition;

			// Token: 0x0400EC4A RID: 60490
			public GroupPoint closetsGroupPoint;

			// Token: 0x0400EC4B RID: 60491
			public List<BotOwner> botsWithSameCG;
		}
	}
}
