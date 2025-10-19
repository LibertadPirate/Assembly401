using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FF9 RID: 4089
	public abstract class BotSpawner : GInterface22
	{
		// Token: 0x140001AC RID: 428
		// (add) Token: 0x06007EA2 RID: 32418 RVA: 0x004711B0 File Offset: 0x0046F3B0
		// (remove) Token: 0x06007EA3 RID: 32419 RVA: 0x004711E8 File Offset: 0x0046F3E8
		public event Action<BotOwner> OnBotCreated;

		// Token: 0x140001AD RID: 429
		// (add) Token: 0x06007EA4 RID: 32420 RVA: 0x00471220 File Offset: 0x0046F420
		// (remove) Token: 0x06007EA5 RID: 32421 RVA: 0x00471258 File Offset: 0x0046F458
		public event Action<BotOwner> OnBotRemoved;

		// Token: 0x140001AE RID: 430
		// (add) Token: 0x06007EA6 RID: 32422 RVA: 0x00471290 File Offset: 0x0046F490
		// (remove) Token: 0x06007EA7 RID: 32423 RVA: 0x004712C8 File Offset: 0x0046F4C8
		public event Action<GClass1888> OnSpawnedWave;

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06007EA8 RID: 32424 RVA: 0x001CC842 File Offset: 0x001CAA42
		// (set) Token: 0x06007EA9 RID: 32425 RVA: 0x001CC84A File Offset: 0x001CAA4A
		public int MaxBots { get; set; }

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06007EAA RID: 32426 RVA: 0x001CC853 File Offset: 0x001CAA53
		public BotZoneGroupsDictionary Groups { get; } = new BotZoneGroupsDictionary();

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06007EAB RID: 32427 RVA: 0x001CC85B File Offset: 0x001CAA5B
		public IBotGame BotGame { get; }

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06007EAC RID: 32428 RVA: 0x001CC863 File Offset: 0x001CAA63
		public bool IsProfilesLoaded
		{
			get
			{
				return this.BotCreator.StartProfilesLoaded;
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06007EAD RID: 32429 RVA: 0x001CC870 File Offset: 0x001CAA70
		public int AllBotsWithLoaded
		{
			get
			{
				return this.InSpawnProcess + this.AllBotsCount;
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06007EAE RID: 32430 RVA: 0x001CC87F File Offset: 0x001CAA7F
		public int AliveAndLoadingBotsCount
		{
			get
			{
				return this.BotCreator.BotsLoading + this.AllBotsCount;
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06007EAF RID: 32431 RVA: 0x001CC893 File Offset: 0x001CAA93
		public int AllBotsWithDelayed
		{
			get
			{
				return this.BotCreator.BotsLoading + this.AllBotsCount + this.SpawnDelaysService.WaitCount + BotCreationDataClass.ProfilesLoadingProcess;
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06007EB0 RID: 32432 RVA: 0x001CC8B9 File Offset: 0x001CAAB9
		public int BotsDelayed
		{
			get
			{
				return this.BotCreator.BotsLoading + this.SpawnDelaysService.WaitCount;
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06007EB1 RID: 32433 RVA: 0x001CC8D2 File Offset: 0x001CAAD2
		public int PlayersCount
		{
			get
			{
				return this.AllPlayers.Count;
			}
		}

		// Token: 0x06007EB2 RID: 32434 RVA: 0x00471300 File Offset: 0x0046F500
		public BotSpawner(IBotCreator botCreator, IBotGame game, BotZone[] botZones, BotsClass bots, ISpawnSystem spawnSystem, int maxBots, bool freeForAll, Dictionary<PatrolPoint, BotZone> allZonesPatrols, string openZones)
		{
			this.ZonesPatrols = new Dictionary<PatrolPoint, BotZone>();
			this.ZonesPatrolsSnipe = new Dictionary<PatrolPoint, BotZone>();
			this.FreeForAll = freeForAll;
			this.DeadBodiesController = new DeadBodiesController(this.Groups);
			this.Bots = bots;
			this.BotCreator = botCreator;
			this.BotGame = game;
			this.SpawnSystem = spawnSystem;
			this.SpawnSystem.Validate();
			this.MaxBots = maxBots;
			this.AllBotZones = botZones;
			this.SpawnDelaysService = new GClass1885();
			this.OpenedZones = this.method_3(openZones, this.AllBotZones);
			this.BossSpawner = new BossSpawnerClass(spawnSystem, this, this.BotCreator, botZones, this.SpawnDelaysService);
			foreach (KeyValuePair<PatrolPoint, BotZone> keyValuePair in allZonesPatrols)
			{
				if (keyValuePair.Value.SnipeZone)
				{
					this.ZonesPatrolsSnipe.Add(keyValuePair.Key, keyValuePair.Value);
				}
				else
				{
					this.ZonesPatrols.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06007EB3 RID: 32435 RVA: 0x00471480 File Offset: 0x0046F680
		public bool CanSpawnRole(IGetProfileData data)
		{
			bool flag = this.BlockedRoles != null && this.BlockedRoles.Count > 0;
			if (DebugBotData.UseDebugData && DebugBotData.Instance.NoRoleBlocks)
			{
				flag = false;
			}
			if (flag)
			{
				using (HashSet<WildSpawnType>.Enumerator enumerator = this.BlockedRoles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						WildSpawnType wildSpawnType = enumerator.Current;
						if (data.IsValidSpawnType(wildSpawnType))
						{
							return false;
						}
					}
					return true;
				}
				bool result;
				return result;
			}
			return true;
		}

		// Token: 0x06007EB4 RID: 32436 RVA: 0x00471510 File Offset: 0x0046F710
		public void SetBlockedRoles(string[] resultExcludedBosses)
		{
			this.BlockedRoles.Clear();
			if (resultExcludedBosses.IsNullOrEmpty<string>())
			{
				return;
			}
			for (int i = 0; i < resultExcludedBosses.Length; i++)
			{
				WildSpawnType item;
				if (Enum.TryParse<WildSpawnType>(resultExcludedBosses[i], out item))
				{
					this.BlockedRoles.Add(item);
				}
			}
		}

		// Token: 0x06007EB5 RID: 32437 RVA: 0x001CC8DF File Offset: 0x001CAADF
		public List<Player> GetAllBossPLayers()
		{
			return this.AllPlayers.Where(new Func<Player, bool>(BotSpawner.Class1163.class1163_0.method_0)).ToList<Player>();
		}

		// Token: 0x06007EB6 RID: 32438 RVA: 0x001CC910 File Offset: 0x001CAB10
		public Player GetPlayer(int index)
		{
			return this.AllPlayers[index];
		}

		// Token: 0x06007EB7 RID: 32439 RVA: 0x0047155C File Offset: 0x0046F75C
		public BotZone GetRandomBotZone(bool canBeSnipe)
		{
			BotSpawner.Class1165 @class = new BotSpawner.Class1165();
			@class.canBeSnipe = canBeSnipe;
			BotZone botZone = this.OpenedZones.Where(new Func<BotZone, bool>(@class.method_0)).ToList<BotZone>().RandomElement<BotZone>();
			if (botZone != null)
			{
				return botZone;
			}
			return this.OpenedZones.RandomElement<BotZone>();
		}

		// Token: 0x06007EB8 RID: 32440 RVA: 0x004715B0 File Offset: 0x0046F7B0
		public ActorDataStruct GetBotDebugData(IPlayer currentPlayer, string profileId)
		{
			BotSpawner.Class1166 @class = new BotSpawner.Class1166();
			@class.profileId = profileId;
			if (currentPlayer.ProfileId == @class.profileId || this.AllPlayers.Count == 0)
			{
				return default(ActorDataStruct);
			}
			BotOwner botOwner = this.Bots.BotOwners.FirstOrDefault(new Func<BotOwner, bool>(@class.method_0));
			if (botOwner != null)
			{
				return new ActorDataStruct(botOwner, 0f, currentPlayer);
			}
			Player player = this.AllPlayers.FirstOrDefault(new Func<Player, bool>(@class.method_1));
			if (!(player == null))
			{
				return new ActorDataStruct(player.AIData, 0f, player);
			}
			return default(ActorDataStruct);
		}

		// Token: 0x06007EB9 RID: 32441 RVA: 0x00471664 File Offset: 0x0046F864
		public GStruct11 GetDebugSpawnsData()
		{
			int hour = this.BotGame.BotsController.ZonesLeaveController.GetHour();
			return new GStruct11(this.AllBotsCount, this.BotCreator.BotsLoading, this.SpawnDelaysService.WaitCount, this.InSpawnProcess, this.BotCreator.BundlesLoading, hour, this.SpawnDelaysService.DelaysModels);
		}

		// Token: 0x06007EBA RID: 32442 RVA: 0x004716C8 File Offset: 0x0046F8C8
		public BotsGroup GetGroupAndSetEnemies(BotOwner bot, BotZone zone)
		{
			bool flag = bot.Profile.Info.Settings.Role.IsBoss() || bot.Profile.Info.Settings.Role.IsFollower();
			EPlayerSide side = bot.Profile.Info.Side;
			WildSpawnType role = bot.Profile.Info.Settings.Role;
			List<BotOwner> list = new List<BotOwner>();
			if (flag)
			{
				BotsGroup botsGroup;
				if (this.Groups.TryGetValue(zone, side, role, out botsGroup, flag) && (bot.SpawnProfileData == null || bot.SpawnProfileData.SpawnParams.ShallBeGroup == null || (!bot.Boss.IamBoss && !botsGroup.IsFull)))
				{
					this.method_4(bot);
					return botsGroup;
				}
				foreach (BotOwner item in this.method_5(bot))
				{
					list.Add(item);
				}
				this.method_4(bot);
				botsGroup = new BotsGroup(zone, this.BotGame, bot, list, this.DeadBodiesController, this.AllPlayers, true);
				if (bot.SpawnProfileData.SpawnParams.ShallBeGroup != null)
				{
					botsGroup.TargetMembersCount = bot.SpawnProfileData.SpawnParams.ShallBeGroup.StartCount;
				}
				this.Groups.Add(zone, side, botsGroup, true);
				return botsGroup;
			}
			else
			{
				BotsGroup botsGroup;
				if (this.Groups.TryGetValue(zone, side, role, out botsGroup, flag))
				{
					this.method_4(bot);
					return botsGroup;
				}
				foreach (BotOwner item2 in this.method_5(bot))
				{
					list.Add(item2);
				}
				this.method_4(bot);
				botsGroup = new BotsGroup(zone, this.BotGame, bot, list, this.DeadBodiesController, this.AllPlayers, false);
				if (this.FreeForAll)
				{
					this.Groups.AddNoKey(botsGroup, zone);
				}
				else
				{
					this.Groups.Add(zone, side, botsGroup, false);
				}
				return botsGroup;
			}
		}

		// Token: 0x06007EBB RID: 32443 RVA: 0x004718E8 File Offset: 0x0046FAE8
		public void ActivateBotsByWave(BossLocationSpawn wave)
		{
			BotSpawnParams botSpawnParams = new BotSpawnParams();
			botSpawnParams.TriggerType = wave.TriggerType;
			botSpawnParams.Id_spawn = wave.TriggerId;
			this.BossSpawner.Spawn(wave, botSpawnParams, null).HandleExceptions();
		}

		// Token: 0x06007EBC RID: 32444 RVA: 0x00471928 File Offset: 0x0046FB28
		public Task ActivateBotsWithoutWave(int count, IGetProfileData data)
		{
			BotSpawner.Struct295 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.count = count;
			@struct.data = data;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct295>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EBD RID: 32445 RVA: 0x0047197C File Offset: 0x0046FB7C
		public Task ActivateBotsByWave(BotWaveDataClass wave)
		{
			BotSpawner.Struct294 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.wave = wave;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct294>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EBE RID: 32446 RVA: 0x004719C8 File Offset: 0x0046FBC8
		public void CheckOnMax(int wantSpawn, out int toDelay, out int toSpawn, bool calcOnlySimpleBots = false)
		{
			if (this.MaxBots != 0)
			{
				int allBotsWithLoaded = this.AllBotsWithLoaded;
				int num = calcOnlySimpleBots ? (allBotsWithLoaded - this.FollowersBotsCount - this.BossBotsCount) : allBotsWithLoaded;
				int num2 = this.MaxBots - num;
				if (num2 <= 0)
				{
					toDelay = wantSpawn;
					toSpawn = 0;
					return;
				}
				if (num2 < wantSpawn)
				{
					toDelay = wantSpawn - num2;
					toSpawn = num2;
					return;
				}
			}
			toDelay = 0;
			toSpawn = wantSpawn;
		}

		// Token: 0x06007EBF RID: 32447 RVA: 0x001CC91E File Offset: 0x001CAB1E
		public BotZone GetClosestZone(Vector3 position, out float dist)
		{
			return this.GetClosestZone(position, this.ZonesPatrols, out dist);
		}

		// Token: 0x06007EC0 RID: 32448 RVA: 0x00471A24 File Offset: 0x0046FC24
		public Task SpawnBotBTR()
		{
			BotSpawner.Struct300 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct300>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EC1 RID: 32449 RVA: 0x00471A68 File Offset: 0x0046FC68
		public Task SpawnBotByTypeForce(int count, WildSpawnType botType, BotDifficulty dif, BotSpawnParams spawnParams)
		{
			BotSpawner.Struct301 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.count = count;
			@struct.botType = botType;
			@struct.dif = dif;
			@struct.spawnParams = spawnParams;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct301>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EC2 RID: 32450 RVA: 0x00471ACC File Offset: 0x0046FCCC
		public GClass1884 TryToSpawnInZoneInner(BotZone botZone, BotCreationDataClass data, int count, bool withCheckMinMax, bool newWave, List<ISpawnPoint> pointsToSpawn = null, bool forcedSpawn = false)
		{
			if (data.SpawnStopped)
			{
				return null;
			}
			if (DebugBotData.UseDebugData && DebugBotData.Instance.spawnInstantly)
			{
				forcedSpawn = true;
			}
			if (!this.BotCreator.StartProfilesLoaded)
			{
				return new GClass1884(botZone, count, data, new Action<GClass1884>(this.method_8));
			}
			if (DebugBotData.UseDebugData && DebugBotData.Instance.spawnInstantly)
			{
				List<ISpawnPoint> openedPositions = this.SpawnSystem.SelectAISpawnPoints(data, botZone, count, null, ActionIfNotEnoughPoints.DuplicateIfAtLeastOne, null);
				this.SpawnBotsInZoneOnPositions(openedPositions, botZone, data, null);
				return new GClass1884(botZone, 0, data, new Action<GClass1884>(this.method_8));
			}
			if (!data.CanAtZoneByType(botZone, this.BotGame.BotsController.ZonesLeaveController))
			{
				return new GClass1884(botZone, count, data, new Action<GClass1884>(this.method_8));
			}
			this.Bots.GetListByZone(botZone);
			bool flag = data.IsBossOrFollowerByTime();
			if (withCheckMinMax && !botZone.HaveFreeSpace(count) && !flag && !forcedSpawn)
			{
				return new GClass1884(botZone, count, data, new Action<GClass1884>(this.method_8));
			}
			if (newWave)
			{
				Action<GClass1888> onSpawnedWave = this.OnSpawnedWave;
				if (onSpawnedWave != null)
				{
					onSpawnedWave(new GClass1888(botZone, count, data));
				}
			}
			int num;
			int num2;
			if (withCheckMinMax && !forcedSpawn)
			{
				this.CheckOnMax(count, out num, out num2, false);
			}
			else
			{
				num = 0;
				num2 = count;
			}
			if (num > 0)
			{
				return new GClass1884(botZone, num, data, new Action<GClass1884>(this.method_8));
			}
			if (num2 > 0)
			{
				if (flag)
				{
					data.IsSpawnOnStart();
				}
				count = num2;
				List<ISpawnPoint> list;
				if (pointsToSpawn != null)
				{
					list = pointsToSpawn.ToList<ISpawnPoint>();
					if (!forcedSpawn)
					{
						bool flag2 = true;
						foreach (ISpawnPoint spawnPoint in pointsToSpawn)
						{
							if (!this.SpawnSystem.IsValidSpawn(spawnPoint, data, Time.time))
							{
								flag2 = false;
								break;
							}
						}
						if (!flag2)
						{
							return new GClass1884(botZone, pointsToSpawn.Count, data, new Action<GClass1884>(this.method_8));
						}
					}
				}
				else
				{
					list = this.SpawnSystem.SelectAISpawnPoints(data, botZone, count, null, ActionIfNotEnoughPoints.DuplicateIfAtLeastOne, null);
					if (count > list.Count)
					{
						if (!forcedSpawn)
						{
							int count2 = count - list.Count;
							return new GClass1884(botZone, count2, data, new Action<GClass1884>(this.method_8));
						}
						list = this.SpawnSystem.SelectAISpawnPoints(data, botZone, count, null, ActionIfNotEnoughPoints.ReturnFoundPoints, null);
					}
				}
				this.SpawnBotsInZoneOnPositions(list.ToList<ISpawnPoint>(), botZone, data, null);
			}
			return null;
		}

		// Token: 0x06007EC3 RID: 32451 RVA: 0x00471D48 File Offset: 0x0046FF48
		public void TryToSpawnInZoneAndDelay(BotZone botZone, BotCreationDataClass data, bool withCheckMinMax, bool newWave, List<ISpawnPoint> pointsToSpawn = null, bool forcedSpawn = false)
		{
			if (data.SpawnStopped)
			{
				return;
			}
			GClass1884 gclass = this.TryToSpawnInZoneInner(botZone, data, data.Count, withCheckMinMax, newWave, pointsToSpawn, forcedSpawn);
			if (gclass != null)
			{
				this.SpawnDelaysService.Add(gclass);
			}
		}

		// Token: 0x06007EC4 RID: 32452 RVA: 0x001CC92E File Offset: 0x001CAB2E
		public void SpawnBotsInZoneOnPositions(List<ISpawnPoint> openedPositions, BotZone botZone, BotCreationDataClass data, Action<BotOwner> callback = null)
		{
			this.method_7(openedPositions, botZone, data, callback, this.CancellationTokenSource.Token).HandleExceptions();
		}

		// Token: 0x06007EC5 RID: 32453 RVA: 0x00471D84 File Offset: 0x0046FF84
		public Task DebugSpawnAnyway()
		{
			BotSpawner.Struct296 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct296>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EC6 RID: 32454 RVA: 0x00471DC8 File Offset: 0x0046FFC8
		public List<BotOwner> GetAllBotsNearTarget(Vector3 t, float dist)
		{
			float num = dist * dist;
			List<BotOwner> list = new List<BotOwner>();
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				if ((botOwner.Transform.position - t).sqrMagnitude < num)
				{
					list.Add(botOwner);
				}
			}
			return list;
		}

		// Token: 0x06007EC7 RID: 32455 RVA: 0x00471E44 File Offset: 0x00470044
		[CanBeNull]
		public BotOwner ClosestBotToPoint(Vector3 t)
		{
			BotOwner result = null;
			float num = float.MaxValue;
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				float sqrMagnitude = (botOwner.Transform.position - t).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = botOwner;
				}
			}
			return result;
		}

		// Token: 0x06007EC8 RID: 32456 RVA: 0x00471EC0 File Offset: 0x004700C0
		public void Stop()
		{
			this.CancellationTokenSource.Cancel();
			this.GameEnd = true;
			this.SpawnDelaysService.Dispose();
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups)
			{
				keyValuePair.Value.Dispose();
			}
			this.Groups.Clear();
			this.SpawnSystem.Dispose();
			this.SpawnSystem = null;
			this.OnBotCreated = null;
			this.OnBotRemoved = null;
		}

		// Token: 0x06007EC9 RID: 32457 RVA: 0x00471F64 File Offset: 0x00470164
		public BotZone GetZoneByName(string name)
		{
			BotSpawner.Class1168 @class = new BotSpawner.Class1168();
			@class.name = name;
			return this.AllBotZones.FirstOrDefault(new Func<BotZone, bool>(@class.method_0));
		}

		// Token: 0x06007ECA RID: 32458 RVA: 0x001CC94B File Offset: 0x001CAB4B
		public List<BotZone> GetPmcZones()
		{
			return this.BossSpawner.AvailableZonesPmc;
		}

		// Token: 0x06007ECB RID: 32459 RVA: 0x00471F98 File Offset: 0x00470198
		public IEnumerable<BotZone> SpawnZones(bool canBeSnipe)
		{
			BotSpawner.Class1169 @class = new BotSpawner.Class1169();
			@class.canBeSnipe = canBeSnipe;
			return this.AllBotZones.Where(new Func<BotZone, bool>(@class.method_0));
		}

		// Token: 0x06007ECC RID: 32460 RVA: 0x00471FCC File Offset: 0x004701CC
		public void BotDied(BotOwner bot)
		{
			if (bot.IsDead)
			{
				return;
			}
			bot.IsDead = true;
			if (bot.Profile.Info.Settings.IsFollower())
			{
				this.FollowersBotsCount--;
			}
			else if (bot.Profile.Info.Settings.IsBoss())
			{
				this.BossBotsCount--;
			}
			this.AllBotsCount--;
			this.Bots.Remove(bot);
			if (this.OnBotRemoved != null)
			{
				this.OnBotRemoved(bot);
			}
		}

		// Token: 0x06007ECD RID: 32461 RVA: 0x00472064 File Offset: 0x00470264
		public void DeletePlayer(Player player)
		{
			this.DeletedPlayers.Add(player.ProfileId);
			player.AIData.OnBecomeScavAttacker -= this.method_13;
			this.AllPlayers.Remove(player);
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.Groups)
			{
				foreach (BotsGroup botsGroup in keyValuePair.Value.GetGroups(false))
				{
					botsGroup.DeletePlayerCauseDead(player);
				}
			}
			this.Bots.RemovePlayer(player);
		}

		// Token: 0x06007ECE RID: 32462 RVA: 0x0047213C File Offset: 0x0047033C
		public void AddPlayer(Player player)
		{
			this.AddedPlayers.Add(player.ProfileId);
			if (player.HealthController.IsAlive)
			{
				if (this.AllPlayers.Contains(player))
				{
					return;
				}
				this.Bots.AddPlayer(player);
				this.AllPlayers.Add(player);
				player.AIData.OnBecomeScavAttacker += this.method_13;
				this.method_6(player);
			}
		}

		// Token: 0x06007ECF RID: 32463 RVA: 0x001CC958 File Offset: 0x001CAB58
		public void SetMaxBots(int maxCount)
		{
			this.MaxBots = maxCount;
		}

		// Token: 0x06007ED0 RID: 32464 RVA: 0x004721B0 File Offset: 0x004703B0
		public void SetAllPlayersPursuitDebug()
		{
			foreach (Player player in this.AllPlayers)
			{
				player.AIData.SetAttackByLoyalityScav();
			}
		}

		// Token: 0x06007ED1 RID: 32465 RVA: 0x00472208 File Offset: 0x00470408
		public void DebugLogsAboultRemoveEnemies()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("deleted:");
			foreach (string str in this.DeletedPlayers)
			{
				stringBuilder.Append(str + ",");
			}
			stringBuilder.AppendLine("added:");
			foreach (string str2 in this.AddedPlayers)
			{
				stringBuilder.Append(str2 + ",");
			}
		}

		// Token: 0x06007ED2 RID: 32466 RVA: 0x001CC961 File Offset: 0x001CAB61
		public CancellationToken GetCancelToken()
		{
			return this.CancellationTokenSource.Token;
		}

		// Token: 0x06007ED3 RID: 32467 RVA: 0x001CC96E File Offset: 0x001CAB6E
		public void FillProfilesData(GClass406 resultCache)
		{
			this.BotCreator.FillBackupProfilesData(resultCache);
		}

		// Token: 0x06007ED4 RID: 32468 RVA: 0x001CC97C File Offset: 0x001CAB7C
		public string FullBotsCountInfo()
		{
			return string.Format("BotsLoading:{0} allBotsCount:{1} WaitCount:{2}", this.BotCreator.BotsLoading, this.AllBotsCount, this.SpawnDelaysService.WaitCount);
		}

		// Token: 0x06007ED5 RID: 32469
		public abstract GClass1884 TrySpawnFreeInner(BotCreationDataClass data, bool newWave, Action<GClass1884> checkSpawnOnFreeAfterDelay);

		// Token: 0x06007ED6 RID: 32470 RVA: 0x004722D4 File Offset: 0x004704D4
		public void TrySpawnFreeAndDelay(BotCreationDataClass data, bool newWave)
		{
			GClass1884 gclass = this.TrySpawnFreeInner(data, newWave, new Action<GClass1884>(this.method_8));
			if (gclass != null)
			{
				this.SpawnDelaysService.Add(gclass);
			}
		}

		// Token: 0x06007ED7 RID: 32471 RVA: 0x00472308 File Offset: 0x00470508
		public BotZone GetClosestZone(Vector3 position, Dictionary<PatrolPoint, BotZone> testingZones, out float dist)
		{
			float num = float.MaxValue;
			BotZone result = null;
			foreach (KeyValuePair<PatrolPoint, BotZone> keyValuePair in testingZones)
			{
				float sqrMagnitude = (keyValuePair.Key.Position - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = keyValuePair.Value;
				}
			}
			dist = num;
			return result;
		}

		// Token: 0x06007ED8 RID: 32472 RVA: 0x0047238C File Offset: 0x0047058C
		public Task method_0(EPlayerSide side, BotZone zone, DebugBotProfileChooser profileType = DebugBotProfileChooser.Random, bool ignoreConditions = false)
		{
			BotSpawner.Struct297 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.side = side;
			@struct.zone = zone;
			@struct.profileType = profileType;
			@struct.ignoreConditions = ignoreConditions;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct297>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007ED9 RID: 32473 RVA: 0x004723F0 File Offset: 0x004705F0
		public Task method_1(EPlayerSide side, BotZone zone, int count, DebugBotProfileChooser profileType = DebugBotProfileChooser.Random, bool ignoreConditions = false)
		{
			BotSpawner.Struct298 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct298>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EDA RID: 32474 RVA: 0x0047242C File Offset: 0x0047062C
		public Task method_2(EPlayerSide side, BotZone zone, WildSpawnType profileType = WildSpawnType.assault, BotDifficulty botDifficulty = BotDifficulty.normal, bool forcedSpawn = false)
		{
			BotSpawner.Struct299 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.side = side;
			@struct.zone = zone;
			@struct.profileType = profileType;
			@struct.botDifficulty = botDifficulty;
			@struct.forcedSpawn = forcedSpawn;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct299>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EDB RID: 32475 RVA: 0x0047249C File Offset: 0x0047069C
		public BotZone[] method_3(string openZones, BotZone[] botZones)
		{
			if (string.IsNullOrEmpty(openZones))
			{
				return botZones.ToArray<BotZone>();
			}
			string[] source = openZones.Split(',', StringSplitOptions.None);
			List<BotZone> list = new List<BotZone>();
			int num = 0;
			int num2 = 0;
			foreach (BotZone botZone in botZones)
			{
				if (source.Contains(botZone.name))
				{
					list.Add(botZone);
					if (botZone.SnipeZone)
					{
						num2++;
					}
					else
					{
						num++;
					}
				}
			}
			if (list.Count != 0)
			{
				botZones = list.ToArray();
			}
			return botZones.ToArray<BotZone>();
		}

		// Token: 0x06007EDC RID: 32476 RVA: 0x0047252C File Offset: 0x0047072C
		public void method_4(BotOwner bot)
		{
			foreach (GClass575 gclass in bot.BotsController.Groups().Values)
			{
				foreach (BotsGroup botsGroup in gclass.GetGroups(true))
				{
					if (botsGroup.IsPlayerEnemy(bot))
					{
						botsGroup.AddEnemy(bot, EBotEnemyCause.initial);
					}
					if (botsGroup.IsAlly(bot))
					{
						botsGroup.AddAlly(bot.GetPlayer);
					}
				}
			}
		}

		// Token: 0x06007EDD RID: 32477 RVA: 0x001CC9B3 File Offset: 0x001CABB3
		public IEnumerable<BotOwner> method_5(BotOwner owner)
		{
			if (this.FreeForAll)
			{
				return this.Bots.BotOwners;
			}
			return this.Bots.GetEnemies(owner);
		}

		// Token: 0x06007EDE RID: 32478 RVA: 0x004725E8 File Offset: 0x004707E8
		public void method_6(IPlayer person)
		{
			foreach (GClass575 gclass in this.Groups.Values)
			{
				gclass.AddPlayer(person);
			}
		}

		// Token: 0x06007EDF RID: 32479 RVA: 0x00472640 File Offset: 0x00470840
		public Task method_7(List<ISpawnPoint> spawnPoints, BotZone botZone, BotCreationDataClass data, Action<BotOwner> callback, CancellationToken cancellationToken)
		{
			BotSpawner.Struct293 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.botSpawner_0 = this;
			@struct.spawnPoints = spawnPoints;
			@struct.botZone = botZone;
			@struct.data = data;
			@struct.callback = callback;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BotSpawner.Struct293>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007EE0 RID: 32480 RVA: 0x004726B0 File Offset: 0x004708B0
		public void method_8(GClass1884 delayedBotsInfo)
		{
			if (delayedBotsInfo.Data.SpawnStopped)
			{
				return;
			}
			GClass1884 gclass = (delayedBotsInfo.BotZone == null) ? this.TrySpawnFreeInner(delayedBotsInfo.Data, false, new Action<GClass1884>(this.method_8)) : this.TryToSpawnInZoneInner(delayedBotsInfo.BotZone, delayedBotsInfo.Data, delayedBotsInfo.Count, true, false, null, false);
			if (this.method_9(gclass, delayedBotsInfo))
			{
				return;
			}
			this.SpawnDelaysService.Remove(delayedBotsInfo, GClass1885.ERemoveDelayReason.NoOneToSpawn);
			if (gclass != null)
			{
				this.SpawnDelaysService.Add(gclass);
			}
		}

		// Token: 0x06007EE1 RID: 32481 RVA: 0x001CC9D5 File Offset: 0x001CABD5
		public bool method_9(GClass1884 v1, GClass1884 v2)
		{
			return v1 != null && v2 != null && !(v1.BotZone != v2.BotZone) && v1.Count == v2.Count && v1.Data == v2.Data;
		}

		// Token: 0x06007EE2 RID: 32482 RVA: 0x00472738 File Offset: 0x00470938
		public void method_10(BotZone zone, BotCreationDataClass data, Action<BotOwner> callback, CancellationToken cancellationToken)
		{
			BotSpawner.Class1164 @class = new BotSpawner.Class1164();
			@class.botSpawner_0 = this;
			@class.data = data;
			@class.callback = callback;
			if (this.GameEnd)
			{
				return;
			}
			if (@class.data.SpawnStopped)
			{
				this.InSpawnProcess--;
				return;
			}
			@class.stopWatch = new Stopwatch();
			@class.stopWatch.Start();
			@class.shallBeGroup = (@class.data.SpawnParams != null && @class.data.SpawnParams.ShallBeGroup != null && @class.data.SpawnParams.ShallBeGroup.Group && @class.data.SpawnParams.ShallBeGroup.RemainCount > 0);
			if (@class.shallBeGroup)
			{
				@class.data.SpawnParams.ShallBeGroup.DescreaseCount();
			}
			this.BotCreator.ActivateBot(@class.data, zone, @class.shallBeGroup, new Func<BotOwner, BotZone, BotsGroup>(this.GetGroupAndSetEnemies), new Action<BotOwner>(@class.method_0), cancellationToken);
		}

		// Token: 0x06007EE3 RID: 32483 RVA: 0x00472844 File Offset: 0x00470A44
		public void method_11(BotOwner bot, BotCreationDataClass data, Action<BotOwner> callback, bool shallBeGroup, Stopwatch stopWatch)
		{
			if (!data.SpawnStopped)
			{
				bot.SpawnProfileData = data._profileData;
				this.Bots.Add(bot);
				if (bot.Profile.Info.Settings.IsFollower())
				{
					this.FollowersBotsCount++;
				}
				else if (bot.Profile.Info.Settings.IsBoss())
				{
					this.BossBotsCount++;
				}
				this.AllBotsCount++;
				Action<BotOwner> onBotCreated = this.OnBotCreated;
				if (onBotCreated != null)
				{
					onBotCreated(bot);
				}
				this.method_12(bot);
				if (callback != null)
				{
					callback(bot);
				}
				this.InSpawnProcess--;
				stopWatch.Stop();
				if (shallBeGroup && !data.SpawnParams.ShallBeGroup.IsBossSetted)
				{
					data.SpawnParams.ShallBeGroup.IsBossSetted = true;
					bot.Boss.SetBoss(data.SpawnParams.ShallBeGroup.StartCount);
				}
				return;
			}
			if (bot != null)
			{
				this.AllBotsCount++;
				this.InSpawnProcess--;
				UnityEngine.Debug.LogError("Remove from map");
				bot.LeaveData.RemoveFromMap();
				return;
			}
			this.InSpawnProcess--;
		}

		// Token: 0x06007EE4 RID: 32484 RVA: 0x00472990 File Offset: 0x00470B90
		public void method_12(BotOwner bot)
		{
			bot.SetDieCallback(new Action<BotOwner>(this.BotDied));
			bool flag = bot.Profile.Info.Settings.IsBoss() || bot.Profile.Info.Settings.IsFollower();
			foreach (GClass575 gclass in this.Groups.Values)
			{
				bool freeForAll = this.FreeForAll;
				if (flag)
				{
					freeForAll = false;
				}
				gclass.AddBot(bot, freeForAll);
			}
		}

		// Token: 0x06007EE5 RID: 32485 RVA: 0x00472A38 File Offset: 0x00470C38
		public void method_13(PlayerAIDataClass aiData)
		{
			foreach (BotOwner botOwner in this.Bots.BotOwners)
			{
				botOwner.EnemiesController.CheckEnemyPursuit(aiData);
			}
		}

		// Token: 0x06007EE6 RID: 32486 RVA: 0x001CCA15 File Offset: 0x001CAC15
		public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
		{
			this.BotCreator.AddToTargetBackup(difficulty, role, count);
		}

		// Token: 0x04006B41 RID: 27457
		public readonly BossSpawnerClass BossSpawner;

		// Token: 0x04006B42 RID: 27458
		[NonSerialized]
		public BotsClass Bots;

		// Token: 0x04006B43 RID: 27459
		[NonSerialized]
		public BotZone[] AllBotZones;

		// Token: 0x04006B44 RID: 27460
		[NonSerialized]
		public BotZone[] OpenedZones;

		// Token: 0x04006B45 RID: 27461
		[NonSerialized]
		public Dictionary<PatrolPoint, BotZone> ZonesPatrols;

		// Token: 0x04006B46 RID: 27462
		[NonSerialized]
		public Dictionary<PatrolPoint, BotZone> ZonesPatrolsSnipe;

		// Token: 0x04006B47 RID: 27463
		[NonSerialized]
		public GClass1885 SpawnDelaysService;

		// Token: 0x04006B48 RID: 27464
		[NonSerialized]
		public List<Player> AllPlayers = new List<Player>(40);

		// Token: 0x04006B49 RID: 27465
		[NonSerialized]
		public bool GameEnd;

		// Token: 0x04006B4A RID: 27466
		[NonSerialized]
		public bool FreeForAll = true;

		// Token: 0x04006B4B RID: 27467
		[NonSerialized]
		public IBotCreator BotCreator;

		// Token: 0x04006B4C RID: 27468
		[NonSerialized]
		public DeadBodiesController DeadBodiesController;

		// Token: 0x04006B4D RID: 27469
		[NonSerialized]
		public ISpawnSystem SpawnSystem;

		// Token: 0x04006B4E RID: 27470
		[NonSerialized]
		public int AllBotsCount;

		// Token: 0x04006B4F RID: 27471
		[NonSerialized]
		public int FollowersBotsCount;

		// Token: 0x04006B50 RID: 27472
		[NonSerialized]
		public int BossBotsCount;

		// Token: 0x04006B51 RID: 27473
		[NonSerialized]
		public int InSpawnProcess;

		// Token: 0x04006B52 RID: 27474
		[NonSerialized]
		public HashSet<string> DeletedPlayers = new HashSet<string>();

		// Token: 0x04006B53 RID: 27475
		[NonSerialized]
		public HashSet<string> AddedPlayers = new HashSet<string>();

		// Token: 0x04006B54 RID: 27476
		[NonSerialized]
		public HashSet<WildSpawnType> BlockedRoles = new HashSet<WildSpawnType>();

		// Token: 0x04006B55 RID: 27477
		[NonSerialized]
		public CancellationTokenSource CancellationTokenSource = new CancellationTokenSource();

		// Token: 0x02002944 RID: 10564
		[CompilerGenerated]
		[Serializable]
		public class Class1163
		{
			// Token: 0x06012265 RID: 74341 RVA: 0x0023D631 File Offset: 0x0023B831
			public bool method_0(Player x)
			{
				return x.AIData.IAmBoss;
			}

			// Token: 0x0400EC89 RID: 60553
			public static readonly BotSpawner.Class1163 class1163_0 = new BotSpawner.Class1163();

			// Token: 0x0400EC8A RID: 60554
			public static Func<Player, bool> func_0;
		}

		// Token: 0x02002945 RID: 10565
		[CompilerGenerated]
		public class Class1164
		{
			// Token: 0x06012267 RID: 74343 RVA: 0x0023D646 File Offset: 0x0023B846
			public void method_0(BotOwner bot)
			{
				this.botSpawner_0.method_11(bot, this.data, this.callback, this.shallBeGroup, this.stopWatch);
			}

			// Token: 0x0400EC8B RID: 60555
			public BotSpawner botSpawner_0;

			// Token: 0x0400EC8C RID: 60556
			public BotCreationDataClass data;

			// Token: 0x0400EC8D RID: 60557
			public Action<BotOwner> callback;

			// Token: 0x0400EC8E RID: 60558
			public bool shallBeGroup;

			// Token: 0x0400EC8F RID: 60559
			public Stopwatch stopWatch;
		}

		// Token: 0x02002946 RID: 10566
		[CompilerGenerated]
		public class Class1165
		{
			// Token: 0x06012269 RID: 74345 RVA: 0x0023D674 File Offset: 0x0023B874
			public bool method_0(BotZone x)
			{
				return this.canBeSnipe || !x.SnipeZone;
			}

			// Token: 0x0400EC90 RID: 60560
			public bool canBeSnipe;
		}

		// Token: 0x02002947 RID: 10567
		[CompilerGenerated]
		public class Class1166
		{
			// Token: 0x0601226B RID: 74347 RVA: 0x0023D691 File Offset: 0x0023B891
			public bool method_0(BotOwner x)
			{
				return x.ProfileId == this.profileId;
			}

			// Token: 0x0601226C RID: 74348 RVA: 0x0023D6A4 File Offset: 0x0023B8A4
			public bool method_1(Player x)
			{
				return x.ProfileId == this.profileId;
			}

			// Token: 0x0400EC91 RID: 60561
			public string profileId;
		}

		// Token: 0x02002948 RID: 10568
		[CompilerGenerated]
		public class Class1167
		{
			// Token: 0x0601226E RID: 74350 RVA: 0x0023D6BF File Offset: 0x0023B8BF
			public bool method_0(BotZone zone)
			{
				return zone.name == this.wave.SpawnAreaName;
			}

			// Token: 0x0400EC92 RID: 60562
			public BotWaveDataClass wave;
		}

		// Token: 0x02002949 RID: 10569
		[CompilerGenerated]
		public class Class1168
		{
			// Token: 0x06012270 RID: 74352 RVA: 0x0023D6DF File Offset: 0x0023B8DF
			public bool method_0(BotZone x)
			{
				return x.name == this.name;
			}

			// Token: 0x0400EC93 RID: 60563
			public string name;
		}

		// Token: 0x0200294A RID: 10570
		[CompilerGenerated]
		public class Class1169
		{
			// Token: 0x06012272 RID: 74354 RVA: 0x0023D6FA File Offset: 0x0023B8FA
			public bool method_0(BotZone x)
			{
				return this.canBeSnipe || !x.SnipeZone;
			}

			// Token: 0x0400EC94 RID: 60564
			public bool canBeSnipe;
		}
	}
}
