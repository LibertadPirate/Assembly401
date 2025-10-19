using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using NLog;
using Sirenix.Utilities;
using UnityEngine;

// Token: 0x02001BDE RID: 7134
public class SpawnSystemClass : ISpawnSystem
{
	// Token: 0x0600D856 RID: 55382 RVA: 0x00579E14 File Offset: 0x00578014
	public SpawnSystemClass(SpawnSettingsStruct settings, Func<float> time, IPlayersCollection players, IZones zones, ISpawnPoints spawnPoints)
	{
		this.SpawnSettingsStruct = settings;
		this.Func_0 = time;
		this.IplayersCollection_0 = players;
		this.IZones = zones;
		this.ISpawnPoints = spawnPoints;
		SpawnSystemClass.Class408_0 = new SpawnSystemClass.Class408(this, LoggerMode.Add);
	}

	// Token: 0x17002509 RID: 9481
	// (get) Token: 0x0600D857 RID: 55383 RVA: 0x002074A8 File Offset: 0x002056A8
	public LoggerClass LoggerClass
	{
		get
		{
			return SpawnSystemClass.Class408_0;
		}
	}

	// Token: 0x0600D858 RID: 55384 RVA: 0x00579E64 File Offset: 0x00578064
	public ISpawnPoint SelectSpawnPoint(ESpawnCategory category, EPlayerSide side, string groupId, string teamId, IPlayer person, string infiltration, string profileId)
	{
		SpawnSystemClass.Class2549 @class = new SpawnSystemClass.Class2549();
		@class.category = category;
		@class.side = side;
		@class.infiltration = infiltration;
		IPlayer[] array = this.IplayersCollection_0.Except(person).ToArray<IPlayer>();
		IPlayer[] array2 = array.GroupPlayers(groupId, teamId).ToArray<IPlayer>();
		if (this.SpawnSettingsStruct.NoGroupSpawn)
		{
			array2 = Array.Empty<IPlayer>();
		}
		@class.noneGroupPlayers = array.Except(array2).ToArray<IPlayer>();
		List<ISpawnPoint> list = this.ISpawnPoints.Where(new Func<ISpawnPoint, bool>(SpawnSystemClass.Class2548.class2548_0.method_0)).ToList<ISpawnPoint>();
		if (list.Count < 1)
		{
			list = this.ISpawnPoints.ToList<ISpawnPoint>();
		}
		ISpawnPoint result = @class.method_0(list);
		list.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_1));
		if (list.Count > 0)
		{
			result = @class.method_0(list);
		}
		list.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_2));
		if (list.Count > 0)
		{
			result = @class.method_0(list);
		}
		list.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_3));
		if (list.Count > 0)
		{
			result = @class.method_0(list);
		}
		if (list.Count == 0)
		{
			SpawnSystemClass.Class408_0.method_7("SelectSpawnPoint method");
			return result;
		}
		ISpawnPoint spawnPoint = list.smethod_6(array2, @class.noneGroupPlayers, SpawnSystemClass.Class408_0);
		if (spawnPoint != null)
		{
			return spawnPoint;
		}
		string format;
		if (TransitControllerAbstractClass.TryGetTransitSpawnPoint(profileId, list, @class.noneGroupPlayers, out spawnPoint, out format))
		{
			SpawnSystemClass.Class408_0.LogInfo(format, Array.Empty<object>());
			return spawnPoint;
		}
		if (@class.noneGroupPlayers.Length != 0)
		{
			GClass699 debugCollector = new GClass699("noneGroupPlayers");
			spawnPoint = (@class.noneGroupPlayers.ExceptAI().Any<IPlayer>() ? list.smethod_5(@class.noneGroupPlayers, debugCollector, SpawnSystemClass.Class408_0) : list.smethod_4(@class.noneGroupPlayers, this.SpawnSettingsStruct.SpawnSafeDistanceSqr, SpawnSystemClass.Class408_0));
			if (spawnPoint != null)
			{
				return spawnPoint;
			}
		}
		spawnPoint = list.RandomElement<ISpawnPoint>().smethod_0(SpawnSystemClass.Class408_0, "RandomElement");
		return spawnPoint;
	}

	// Token: 0x0600D859 RID: 55385 RVA: 0x0057A068 File Offset: 0x00578268
	public ISpawnPoint SelectPlayerSavageSpawn(ESpawnCategory category, string groupId, string teamId, IPlayer person, string zoneName, string profileId)
	{
		IPlayer[] array = this.IplayersCollection_0.Except(person).ToArray<IPlayer>();
		IPlayer[] array2 = array.GroupPlayers(groupId, teamId).ToArray<IPlayer>();
		IPlayer[] noneGroupPlayers = array.Except(array2).ToArray<IPlayer>();
		IPlayer[] carePlayers = array.CarePlayers().Except(array2).ToArray<IPlayer>();
		float time = this.Func_0();
		ProfileDataClass profileData = new ProfileDataClass(EPlayerSide.Savage);
		IReadOnlyCollection<ISpawnPoint> zoneSpawnPoints = (string.IsNullOrEmpty(zoneName) || !this.IZones.ZoneNames(false).Contains(zoneName)) ? Array.Empty<ISpawnPoint>() : this.IZones.ZoneSpawnPoints(zoneName);
		ISpawnPoint[] array3 = this.IZones.AllZonesSpawnPoints(false);
		ISpawnPoint spawnPoint = SpawnSystemClass.smethod_5(zoneSpawnPoints, array3, profileData, array2, noneGroupPlayers, carePlayers, this.SpawnSettingsStruct.MinPossibleDistFreePointsSqr, time, profileId);
		if (spawnPoint == null)
		{
			spawnPoint = array3.RandomElement<ISpawnPoint>();
		}
		if (spawnPoint != null)
		{
			spawnPoint.SetUse(time, true, null);
			return spawnPoint;
		}
		SpawnSystemClass.Class408_0.method_7("SelectPlayerSavageSpawn method");
		return SpawnSystemClass.Class2547.Instance;
	}

	// Token: 0x0600D85A RID: 55386 RVA: 0x0057A158 File Offset: 0x00578358
	public List<ISpawnPoint> SelectAISpawnPoints(BotCreationDataClass profileData, BotZone zone, int maxCount, Vector3? closestBossPos, ActionIfNotEnoughPoints mode = ActionIfNotEnoughPoints.ReturnNothing, List<BossSpawnerClass.GClass669> spawnProcess = null)
	{
		if (maxCount <= 0)
		{
			SpawnSystemClass.Class408_0.method_7(string.Format("SelectAISpawnPoints maxCount:{0}", maxCount));
			return GClass3584.EmptyList;
		}
		float num = this.Func_0();
		List<ISpawnPoint> list = this.method_0(profileData, zone, maxCount, num, closestBossPos, mode);
		if (list != null)
		{
			SpawnSystemClass.smethod_0(profileData, list, num);
		}
		else
		{
			list = GClass3584.EmptyList;
		}
		return list;
	}

	// Token: 0x0600D85B RID: 55387 RVA: 0x0057A1B8 File Offset: 0x005783B8
	public static void smethod_0(BotCreationDataClass profileData, List<ISpawnPoint> selectedPoints, float currentTime)
	{
		for (int i = 0; i < selectedPoints.Count; i++)
		{
			selectedPoints[i].SetUse(currentTime, false, profileData);
		}
		if (selectedPoints.Count == 0)
		{
			SpawnSystemClass.Class408_0.method_7("SelectAISpawnPoints");
		}
	}

	// Token: 0x0600D85C RID: 55388 RVA: 0x0057A1FC File Offset: 0x005783FC
	public bool IsValidSpawn(ISpawnPoint spawnPoint, [NotNull] BotCreationDataClass profileData, float time)
	{
		GClass699 debugCollector = new GClass699("IsValidSpawn:");
		IPlayer[] array = this.IplayersCollection_0.ToArray<IPlayer>().ExceptAI().ToArray<IPlayer>();
		bool flag = spawnPoint.IsValid(time);
		SpawnSystemClass.Class408_0.TraceSpawnTime(spawnPoint, time, flag);
		flag = (flag && spawnPoint.IsValid(profileData.Side));
		SpawnSystemClass.Class408_0.TraceSpawnSide(spawnPoint, profileData.Side, flag);
		List<int> list;
		return flag && spawnPoint.IsValid(array, 3f, debugCollector) && spawnPoint.IsNotCollided(array, out list);
	}

	// Token: 0x0600D85D RID: 55389 RVA: 0x0057A28C File Offset: 0x0057848C
	[CanBeNull]
	public List<ISpawnPoint> method_0([NotNull] BotCreationDataClass profileData, [NotNull] BotZone zone, int maxCount, float time, Vector3? closestBossPos = null, ActionIfNotEnoughPoints mode = ActionIfNotEnoughPoints.ReturnNothing)
	{
		SpawnSystemClass.Class2550 @class = new SpawnSystemClass.Class2550();
		@class.closestBossPos = closestBossPos;
		@class.time = time;
		@class.profileData = profileData;
		@class.allPlayers = this.IplayersCollection_0.ToArray<IPlayer>();
		List<IPlayer> range = @class.allPlayers.ExceptAI().ToList<IPlayer>();
		@class.debugCollector = new GClass699(string.Format("SelectAISpawnPoints: {0}  SpawnPointMarkers:{1}", zone.name, zone.SpawnPointMarkers.Count));
		bool flag = @class.profileData.IsBossOrFollowerByTime();
		WildSpawnType role;
		BotDifficulty difficulty;
		bool flag2 = @class.profileData._profileData.TryGetRole(out role, out difficulty) && role.IsPmcBot();
		SpawnSystemClass.Class408_0.LogInfo(string.Format("isBossOrFollower: {0}, isPmcBot: {1}", 0, 1), new object[]
		{
			flag,
			flag2
		});
		this.Class2546_0.Clear();
		if (flag2)
		{
			SpawnSystemClass.smethod_2(this.Class2546_0, maxCount, zone, @class.profileData, @class.time);
		}
		else if (flag)
		{
			SpawnSystemClass.smethod_1(this.Class2546_0, maxCount, zone, this.IZones, @class.closestBossPos);
		}
		else
		{
			SpawnSystemClass.Class2551 class2 = new SpawnSystemClass.Class2551();
			class2.class2550_0 = @class;
			this.Class2546_0.InsertRange(zone.SpawnPoints.Randomize<ISpawnPoint>());
			if (class2.class2550_0.closestBossPos != null)
			{
				this.Class2546_0.ApplySorting<float>(new Func<ISpawnPoint, float>(class2.class2550_0.method_0));
			}
			HashSet<IPlayer> hashSet = SpawnSystemClass.smethod_3(difficulty, role, "SelectPoints.baseCase").ToHashSet<IPlayer>();
			hashSet.AddRange(range);
			class2.enemies = hashSet.ToArray<IPlayer>();
			class2.artilleryController = Singleton<GameWorld>.Instance.ServerShellingController;
			for (int i = 0; i < this.Class2546_0.ValidPointsCount; i++)
			{
				ISpawnPoint spawnPoint = this.Class2546_0.AllPoints[i];
				class2.class2550_0.debugCollector.AddValidSpawnPoint(spawnPoint);
				bool flag3 = spawnPoint.IsValid(class2.class2550_0.time);
				class2.class2550_0.debugCollector.AddValidSpawnPointTime(spawnPoint, flag3, class2.class2550_0.time);
				SpawnSystemClass.Class408_0.TraceSpawnTime(spawnPoint, class2.class2550_0.time, flag3);
				flag3 = (flag3 && spawnPoint.IsValid(class2.class2550_0.profileData.Side));
				class2.class2550_0.debugCollector.AddValidSpawnPointSide(spawnPoint, flag3, class2.class2550_0.profileData.Side);
				SpawnSystemClass.Class408_0.TraceSpawnSide(spawnPoint, class2.class2550_0.profileData.Side, flag3);
				flag3 = (flag3 && spawnPoint.IsValid(class2.enemies, 3f, class2.class2550_0.debugCollector));
				class2.class2550_0.debugCollector.SetValid(flag3);
				List<int> list;
				flag3 = (flag3 && spawnPoint.IsNotCollided(class2.enemies, out list));
				class2.class2550_0.debugCollector.SetValid(flag3);
				flag3 = (flag3 && spawnPoint.IsNotCollidedArtillery(class2.artilleryController));
				class2.class2550_0.debugCollector.SetValid(flag3);
				SpawnSystemClass.Class408_0.TraceSpawnIsNotCollided(spawnPoint, class2.enemies, flag3);
			}
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.class2550_0.method_1));
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.class2550_0.method_2));
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.method_0));
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.method_1));
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.method_2));
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(class2.class2550_0.method_3));
			IReadOnlyList<ISpawnPoint> allPoints = this.Class2546_0.AllPoints;
		}
		List<ISpawnPoint> list2 = new List<ISpawnPoint>();
		if (this.Class2546_0.ValidPointsCount >= maxCount)
		{
			for (int j = 0; j < Mathf.Min(this.Class2546_0.ValidPointsCount, maxCount); j++)
			{
				list2.Add(this.Class2546_0.AllPoints[j]);
			}
			List<ISpawnPoint> result = list2.smethod_0(SpawnSystemClass.Class408_0, "SelectAISpawnPoints success");
			@class.debugCollector.Finish(result, "SelectAISpawnPoints success");
			return result;
		}
		switch (mode)
		{
		case ActionIfNotEnoughPoints.ReturnFoundPoints:
			for (int k = 0; k < this.Class2546_0.ValidPointsCount; k++)
			{
				list2.Add(this.Class2546_0.AllPoints[k]);
			}
			list2.smethod_0(SpawnSystemClass.Class408_0, "not enough points founded: return found");
			@class.debugCollector.Finish(list2, "ReturnFoundPoints");
			return list2;
		case ActionIfNotEnoughPoints.ReturnNothing:
			SpawnSystemClass.Class408_0.LogInfo("not enough points founded: return null", Array.Empty<object>());
			@class.debugCollector.Finish("ReturnNothing null");
			return null;
		case ActionIfNotEnoughPoints.DuplicateIfAtLeastOne:
			if (this.Class2546_0.ValidPointsCount > 0)
			{
				this.Class2546_0.MultiplicatePointOnIndex(0, maxCount - this.Class2546_0.ValidPointsCount);
			}
			for (int l = 0; l < this.Class2546_0.ValidPointsCount; l++)
			{
				list2.Add(this.Class2546_0.AllPoints[l]);
			}
			list2.smethod_0(SpawnSystemClass.Class408_0, "not enough points founded: return with duplicates");
			@class.debugCollector.Finish(list2, "DuplicateIfAtLeastOne");
			return list2;
		case ActionIfNotEnoughPoints.FillWithDiscardedPointsAndDuplicates:
			this.Class2546_0.ApplySortingToNonValid<float>(new Func<ISpawnPoint, float>(@class.method_4));
			this.Class2546_0.ResetAllToValid();
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_5));
			if (this.Class2546_0.ValidPointsCount == 0)
			{
				SpawnSystemClass.Class408_0.LogError("SelectAISpawnPoints no valid point for AI found, even without filtering", Array.Empty<object>());
				@class.debugCollector.Finish("AI select error. null");
				return null;
			}
			if (this.Class2546_0.ValidPointsCount < maxCount)
			{
				this.Class2546_0.MultiplicatePointOnIndex(this.Class2546_0.ValidPointsCount - 1, maxCount - this.Class2546_0.ValidPointsCount);
			}
			for (int m = 0; m < this.Class2546_0.ValidPointsCount; m++)
			{
				list2.Add(this.Class2546_0.AllPoints[m]);
			}
			list2.smethod_0(SpawnSystemClass.Class408_0, "not enough points founded: filled with discarded and duplicates");
			@class.debugCollector.Finish(list2, "DuplicateIfAtLeastOne");
			return list2;
		default:
			SpawnSystemClass.Class408_0.LogError("SelectAISpawnPoints incorrect mode", Array.Empty<object>());
			@class.debugCollector.Finish("AI select error. null");
			return null;
		}
	}

	// Token: 0x0600D85E RID: 55390 RVA: 0x0057A940 File Offset: 0x00578B40
	public bool ValidateSpawnPosition(ref Vector3 position, BotZone zone, IPlayer person, BotCreationDataClass data)
	{
		SpawnSystemClass.Class2552 @class = new SpawnSystemClass.Class2552();
		ISpawnPoint[] spawnPoints = zone.SpawnPoints;
		Vector3 susPoint = position;
		IPositionPoint[] points = spawnPoints;
		int nearEntity = GClass369.GetNearEntity(susPoint, points);
		ISpawnPoint spawnPoint = spawnPoints[nearEntity];
		@class.playersToCheck = SpawnSystemClass.smethod_3(person.Profile.Info.Settings.BotDifficulty, person.Profile.Info.Settings.Role, "ValidateSpawnPosition").ToHashSet<IPlayer>();
		@class.playersToCheck.AddRange(this.IplayersCollection_0.ExceptAI().Except(person));
		bool flag = spawnPoint.IsNotCollided(@class.playersToCheck, out @class.collidedIds) && spawnPoint.IsValid(data.Side);
		Vector3 position2 = spawnPoint.Position;
		UnityEngine.Debug.LogFormat(string.Format("Validate Spawn Position x:{0}, y:{1}, z:{2}... bornPosition x:{3}, y:{4}, z:{5}....isValid:{6}", new object[]
		{
			position.x,
			position.y,
			position.z,
			position2.x,
			position2.y,
			position2.z,
			flag
		}), Array.Empty<object>());
		string.Format("[id:{0} role:{1}]", person.Id, person.Profile.Info.Settings.Role);
		if (flag)
		{
			return true;
		}
		List<ISpawnPoint> list = this.method_0(data, zone, 1, this.Func_0(), null, ActionIfNotEnoughPoints.ReturnNothing);
		if (list != null && list.Count > 0)
		{
			position = list[0].Position;
			SpawnSystemClass.smethod_0(data, list, this.Func_0());
		}
		else
		{
			this.Class2546_0.Clear();
			this.Class2546_0.InsertRange(spawnPoints);
			this.Class2546_0.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_0));
			if (this.Class2546_0.ValidPointsCount != 0 && this.Class2546_0.ValidPointsCount >= 1)
			{
				if (this.Class2546_0.ValidPointsCount > 1)
				{
					this.Class2546_0.ApplySorting<float>(new Func<ISpawnPoint, float>(@class.method_1));
				}
				position = this.Class2546_0.ValidPointsAlloc[0].Position;
			}
		}
		return false;
	}

	// Token: 0x0600D85F RID: 55391 RVA: 0x0057AB94 File Offset: 0x00578D94
	public bool CheckFarthestFromOtherPlayers(IPlayer player)
	{
		Vector3 position = player.Position;
		ISpawnPoint spawnPoint = this.ISpawnPoints.FindSpawnPointInPosition(position, 0.25f);
		if (spawnPoint == null)
		{
			SpawnSystemClass.Class408_0.LogError(string.Format("Can't find spawn point in player position:{0}, {1}, {2}", position.x, position.y, position.z), Array.Empty<object>());
			return false;
		}
		IPlayer[] array = this.IplayersCollection_0.Except(player).ToArray<IPlayer>();
		IPlayer[] second = array.GroupPlayers(player.GroupId, null).ToArray<IPlayer>();
		IPlayer[] persons = (player.Side == EPlayerSide.Savage) ? array.CarePlayers().Except(second).ToArray<IPlayer>() : array.Except(second).ToArray<IPlayer>();
		List<int> list;
		return spawnPoint.IsNotCollided(persons, out list) && spawnPoint.IsValid(player.Side);
	}

	// Token: 0x0600D860 RID: 55392 RVA: 0x0057AC64 File Offset: 0x00578E64
	[NotNull]
	public static void smethod_1(SpawnSystemClass.Class2546 filteredPoints, int maxCount, [NotNull] BotZone zone, [NotNull] IZones zones, [CanBeNull] Vector3? closestBossPos)
	{
		SpawnSystemClass.Class2554 @class = new SpawnSystemClass.Class2554();
		filteredPoints.InsertRange(zone.SpawnPoints);
		int count = filteredPoints.AllPoints.Count;
		filteredPoints.ApplyFilter(new Func<ISpawnPoint, bool>(SpawnSystemClass.Class2548.class2548_0.method_1));
		if (filteredPoints.ValidPointsCount == 0)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format("No spawn points with Boss Category zone:{0}  beforeFilterCategory:{1}  zone.SpawnPoints:{2}  ", zone.NameZone, count, zone.SpawnPoints.Length));
			stringBuilder.AppendLine();
			foreach (ISpawnPoint spawnPoint in zone.SpawnPoints)
			{
				stringBuilder.Append(string.Format(" {0} Categories:{1} ,", spawnPoint.Name, spawnPoint.Categories));
			}
			SpawnSystemClass.Class408_0.LogError(stringBuilder.ToString(), Array.Empty<object>());
			filteredPoints.InsertRange(zone.SpawnPoints.Randomize<ISpawnPoint>());
		}
		@class.position = zones.GetBossPosition(zone, closestBossPos);
		if (@class.position == null)
		{
			SpawnSystemClass.Class408_0.LogInfo("boss position is null", Array.Empty<object>());
		}
		else
		{
			filteredPoints.ApplySorting<float>(new Func<ISpawnPoint, float>(@class.method_0));
		}
		filteredPoints.ClampPointsCountToMaximum(maxCount);
		if (filteredPoints.ValidPointsCount != 0)
		{
			filteredPoints.AllPoints.First<ISpawnPoint>();
			filteredPoints.MultiplicatePointOnIndex(0, maxCount);
		}
	}

	// Token: 0x0600D861 RID: 55393 RVA: 0x0057ADC0 File Offset: 0x00578FC0
	public static void smethod_2(SpawnSystemClass.Class2546 filteredPoints, int maxCount, [NotNull] BotZone zone, BotCreationDataClass creationData, float time)
	{
		SpawnSystemClass.Class2555 @class = new SpawnSystemClass.Class2555();
		@class.time = time;
		@class.creationData = creationData;
		filteredPoints.InsertRange(zone.SpawnPoints);
		filteredPoints.ApplyFilter(new Func<ISpawnPoint, bool>(SpawnSystemClass.Class2548.class2548_0.method_2));
		filteredPoints.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_0));
		filteredPoints.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_1));
		Profile profile = @class.creationData.Profiles[0];
		InfoClass info = profile.Info;
		BotDifficulty difficulty;
		WildSpawnType role;
		if (info != null && info.Settings != null)
		{
			difficulty = profile.Info.Settings.BotDifficulty;
			role = profile.Info.Settings.Role;
		}
		else
		{
			difficulty = BotDifficulty.normal;
			role = WildSpawnType.assault;
		}
		@class.allPotentialEnemiesPlayers = SpawnSystemClass.smethod_3(difficulty, role, "SelectPoints.pmcCase");
		filteredPoints.ApplyFilter(new Func<ISpawnPoint, bool>(@class.method_2));
		if (filteredPoints.ValidPointsCount == 0)
		{
			return;
		}
		@class.alivePmcPlayers = Singleton<GameWorld>.Instance.AllAlivePlayersList.Where(new Func<Player, bool>(SpawnSystemClass.Class2548.class2548_0.method_3)).ToList<Player>();
		filteredPoints.ApplySorting<float>(new Func<ISpawnPoint, float>(@class.method_3));
		filteredPoints.ClampPointsCountToMaximum(maxCount);
		if (filteredPoints.ValidPointsCount != 0)
		{
			filteredPoints.MultiplicatePointOnIndex(0, maxCount);
		}
	}

	// Token: 0x0600D862 RID: 55394 RVA: 0x0057AF18 File Offset: 0x00579118
	public static List<IPlayer> smethod_3(BotDifficulty difficulty, WildSpawnType role, string debugCtxTag)
	{
		SpawnSystemClass.Class2556 @class = new SpawnSystemClass.Class2556();
		BotDifficultySettingsClass settings = Singleton<GClass620>.Instance.GetSettings(difficulty, role, Singleton<IBotGame>.Instance.BotsController.IsPvE);
		@class.warnAndEmemiesBotTypes = settings.GetWarnBotTypes().ToHashSet<WildSpawnType>();
		@class.warnAndEmemiesBotTypes.AddRange(settings.GetEnemyBotTypes());
		@class.warnAndEmemiesBotTypes.AddRange(settings.GetPotentialByChanceEnemyBotTypes());
		return Singleton<GameWorld>.Instance.AllAlivePlayersList.Where(new Func<Player, bool>(@class.method_0)).Cast<IPlayer>().ToList<IPlayer>();
	}

	// Token: 0x0600D863 RID: 55395 RVA: 0x002074AF File Offset: 0x002056AF
	[NotNull]
	public static void smethod_4(SpawnSystemClass.Class2546 filteredPoints, [NotNull] BotZone zone, [NotNull] IZones zones, [CanBeNull] Vector3? closestBossPos)
	{
	}

	// Token: 0x0600D864 RID: 55396 RVA: 0x0057AFA0 File Offset: 0x005791A0
	[CanBeNull]
	public static ISpawnPoint smethod_5([NotNull] IReadOnlyCollection<ISpawnPoint> zoneSpawnPoints, [NotNull] IReadOnlyCollection<ISpawnPoint> allSpawnPoints, [NotNull] IGetProfileData profileData, [NotNull] IReadOnlyCollection<IPlayer> groupPlayers, [NotNull] IReadOnlyCollection<IPlayer> noneGroupPlayers, [NotNull] IReadOnlyCollection<IPlayer> carePlayers, float distanceSqr, float time, string profileId)
	{
		SpawnSystemClass.Class2557 @class = new SpawnSystemClass.Class2557();
		@class.time = time;
		@class.profileData = profileData;
		@class.carePlayers = carePlayers;
		@class.distanceSqr = distanceSqr;
		@class.debugLoggerCollector = new GClass699("Get ai spawn point");
		if (zoneSpawnPoints.Count == 0 && allSpawnPoints.Count == 0)
		{
			return null;
		}
		@class.artilleryController = Singleton<GameWorld>.Instance.ServerShellingController;
		IReadOnlyCollection<ISpawnPoint> readOnlyCollection = zoneSpawnPoints;
		List<ISpawnPoint> list = zoneSpawnPoints.Where(new Func<ISpawnPoint, bool>(@class.method_0)).ToList<ISpawnPoint>();
		if (list.Count == 0)
		{
			@class.debugLoggerCollector.NoValidPointsFirstIteration();
			readOnlyCollection = allSpawnPoints;
			list = allSpawnPoints.Where(new Func<ISpawnPoint, bool>(@class.method_1)).ToList<ISpawnPoint>();
		}
		if (list.Count == 0)
		{
			@class.debugLoggerCollector.HaveValidPoints();
			List<ISpawnPoint> list2 = new List<ISpawnPoint>();
			foreach (ISpawnPoint spawnPoint in readOnlyCollection)
			{
				bool flag = spawnPoint.NotOccupied(groupPlayers, 1f);
				@class.debugLoggerCollector.AddNotOccupied(spawnPoint, flag);
				if (flag)
				{
					list2.Add(spawnPoint);
				}
			}
			ISpawnPoint spawnPoint2;
			string format;
			if (TransitControllerAbstractClass.TryGetTransitSpawnPoint(profileId, list2, noneGroupPlayers, out spawnPoint2, out format))
			{
				SpawnSystemClass.Class408_0.LogInfo(format, Array.Empty<object>());
				return spawnPoint2;
			}
			spawnPoint2 = list2.smethod_5(noneGroupPlayers, @class.debugLoggerCollector, SpawnSystemClass.Class408_0);
			if (spawnPoint2 != null)
			{
				@class.debugLoggerCollector.Finish(spawnPoint2, "FarthestFromPlayers noneGroupPlayers");
				return spawnPoint2;
			}
			spawnPoint2 = list2.smethod_5(@class.carePlayers, @class.debugLoggerCollector, SpawnSystemClass.Class408_0);
			if (spawnPoint2 != null)
			{
				@class.debugLoggerCollector.Finish(spawnPoint2, "FarthestFromPlayers carePlayers");
				return spawnPoint2;
			}
			spawnPoint2 = readOnlyCollection.RandomElement<ISpawnPoint>();
			@class.debugLoggerCollector.AddFinalNoValiedRandom(spawnPoint2);
			@class.debugLoggerCollector.Finish(spawnPoint2, "RandomElement");
			return spawnPoint2;
		}
		else
		{
			ISpawnPoint spawnPoint2;
			string format2;
			if (TransitControllerAbstractClass.TryGetTransitSpawnPoint(profileId, list, noneGroupPlayers, out spawnPoint2, out format2))
			{
				SpawnSystemClass.Class408_0.LogInfo(format2, Array.Empty<object>());
				return spawnPoint2;
			}
			if (LocalBotSettingsProviderClass.Core.BORN_POINSTS_FREE_ONLY_FAREST_PLAYER)
			{
				SpawnSystemClass.Class2558 class2 = new SpawnSystemClass.Class2558();
				class2.playersCenter = @class.carePlayers.CenterPosition();
				spawnPoint2 = list.OrderByDescending(new Func<ISpawnPoint, float>(class2.method_0)).First<ISpawnPoint>();
				return spawnPoint2;
			}
			if (LocalBotSettingsProviderClass.Core.SCAV_GROUPS_TOGETHER)
			{
				@class.debugLoggerCollector.StartScavTogerther();
				if (groupPlayers.Count == 0)
				{
					spawnPoint2 = list.RandomElement<ISpawnPoint>();
					@class.debugLoggerCollector.GroupPlayerIsNull(spawnPoint2);
					return spawnPoint2;
				}
				Vector3 vector = groupPlayers.CenterPosition();
				@class.debugLoggerCollector.SetGroupCenter(vector);
				float num = float.MaxValue;
				ISpawnPoint spawnPoint3 = null;
				foreach (ISpawnPoint spawnPoint4 in list)
				{
					@class.debugLoggerCollector.CheckValidPoints(spawnPoint4);
					bool flag2 = spawnPoint4.NotOccupied(groupPlayers, 1f);
					@class.debugLoggerCollector.CheckValidPointsIsOccupied(flag2);
					if (flag2)
					{
						float sqrMagnitude = (spawnPoint4.Position - vector).sqrMagnitude;
						@class.debugLoggerCollector.CheckValidPointsSDist(sqrMagnitude);
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							spawnPoint3 = spawnPoint4;
						}
					}
				}
				@class.debugLoggerCollector.SetClosest(spawnPoint3, num);
				spawnPoint2 = spawnPoint3;
				if (spawnPoint2 != null)
				{
					return spawnPoint2;
				}
			}
			spawnPoint2 = list.RandomElement<ISpawnPoint>();
			@class.debugLoggerCollector.LastRandom(spawnPoint2);
			return spawnPoint2;
		}
	}

	// Token: 0x0600D865 RID: 55397 RVA: 0x0057B2F4 File Offset: 0x005794F4
	public void Dispose()
	{
		foreach (ISpawnPoint spawnPoint in this.ISpawnPoints)
		{
			spawnPoint.Dispose();
		}
		this.ISpawnPoints = null;
		this.IZones = null;
	}

	// Token: 0x0600D866 RID: 55398 RVA: 0x002074B1 File Offset: 0x002056B1
	public void Validate()
	{
		this.ISpawnPoints.Validate();
	}

	// Token: 0x0400A5E0 RID: 42464
	[NonSerialized]
	public static SpawnSystemClass.Class408 Class408_0;

	// Token: 0x0400A5E1 RID: 42465
	[NonSerialized]
	public SpawnSettingsStruct SpawnSettingsStruct;

	// Token: 0x0400A5E2 RID: 42466
	[NonSerialized]
	public Func<float> Func_0;

	// Token: 0x0400A5E3 RID: 42467
	[NonSerialized]
	public IPlayersCollection IplayersCollection_0;

	// Token: 0x0400A5E4 RID: 42468
	[NonSerialized]
	public IZones IZones;

	// Token: 0x0400A5E5 RID: 42469
	[NonSerialized]
	public ISpawnPoints ISpawnPoints;

	// Token: 0x0400A5E6 RID: 42470
	[NonSerialized]
	public SpawnSystemClass.Class2546 Class2546_0 = new SpawnSystemClass.Class2546();

	// Token: 0x02003280 RID: 12928
	public class Class2546
	{
		// Token: 0x170032A5 RID: 12965
		// (get) Token: 0x06014483 RID: 83075 RVA: 0x002549E0 File Offset: 0x00252BE0
		// (set) Token: 0x06014484 RID: 83076 RVA: 0x002549E8 File Offset: 0x00252BE8
		public int ValidPointsCount { get; set; }

		// Token: 0x170032A6 RID: 12966
		// (get) Token: 0x06014485 RID: 83077 RVA: 0x002549F1 File Offset: 0x00252BF1
		public IReadOnlyList<ISpawnPoint> AllPoints
		{
			get
			{
				return this.List_0;
			}
		}

		// Token: 0x170032A7 RID: 12967
		// (get) Token: 0x06014486 RID: 83078 RVA: 0x002549F9 File Offset: 0x00252BF9
		public IReadOnlyList<ISpawnPoint> ValidPointsAlloc
		{
			get
			{
				return this.List_0.GetRange(0, this.ValidPointsCount);
			}
		}

		// Token: 0x06014487 RID: 83079 RVA: 0x006E97F0 File Offset: 0x006E79F0
		public void Insert(ISpawnPoint point)
		{
			this.List_0.Insert(0, point);
			int validPointsCount = this.ValidPointsCount;
			this.ValidPointsCount = validPointsCount + 1;
		}

		// Token: 0x06014488 RID: 83080 RVA: 0x006E981C File Offset: 0x006E7A1C
		public void InsertRange(IEnumerable<ISpawnPoint> points)
		{
			int count = this.List_0.Count;
			this.List_0.InsertRange(0, points);
			this.ValidPointsCount += this.List_0.Count - count;
		}

		// Token: 0x06014489 RID: 83081 RVA: 0x006E985C File Offset: 0x006E7A5C
		public void ApplyFilter(Func<ISpawnPoint, bool> predicate)
		{
			int num = 0;
			for (int i = 0; i < this.ValidPointsCount; i++)
			{
				ISpawnPoint spawnPoint = this.List_0[i];
				if (predicate(spawnPoint))
				{
					if (i != num)
					{
						this.List_0.RemoveAt(i);
						this.List_0.Insert(num, spawnPoint);
					}
					num++;
				}
			}
			this.ValidPointsCount = num;
		}

		// Token: 0x0601448A RID: 83082 RVA: 0x006E98BC File Offset: 0x006E7ABC
		public void ApplySorting<TKey>(Func<ISpawnPoint, TKey> comparer)
		{
			this.List_1.Clear();
			for (int i = 0; i < this.ValidPointsCount; i++)
			{
				this.List_1.Add(this.List_0[i]);
			}
			this.List_0.RemoveRange(0, this.ValidPointsCount);
			this.List_0.InsertRange(0, this.List_1.OrderBy(comparer));
			this.List_1.Clear();
		}

		// Token: 0x0601448B RID: 83083 RVA: 0x006E9934 File Offset: 0x006E7B34
		public void ApplySortingToNonValid<TKey>(Func<ISpawnPoint, TKey> comparer)
		{
			this.List_1.Clear();
			for (int i = this.ValidPointsCount; i < this.List_0.Count; i++)
			{
				this.List_1.Add(this.List_0[i]);
			}
			this.List_0.RemoveRange(this.ValidPointsCount, this.List_0.Count - this.ValidPointsCount);
			this.List_0.InsertRange(this.ValidPointsCount, this.List_1.OrderBy(comparer));
			this.List_1.Clear();
		}

		// Token: 0x0601448C RID: 83084 RVA: 0x00254A0D File Offset: 0x00252C0D
		public void ClampPointsCountToMaximum(int maxCount)
		{
			if (this.List_0.Count > maxCount)
			{
				this.List_0.RemoveRange(maxCount, this.List_0.Count - maxCount);
			}
			if (this.ValidPointsCount > maxCount)
			{
				this.ValidPointsCount = maxCount;
			}
		}

		// Token: 0x0601448D RID: 83085 RVA: 0x00254A46 File Offset: 0x00252C46
		public void ResetAllToValid()
		{
			this.ValidPointsCount = this.List_0.Count;
		}

		// Token: 0x0601448E RID: 83086 RVA: 0x006E99CC File Offset: 0x006E7BCC
		public void MultiplicatePointOnIndex(int index, int times)
		{
			ISpawnPoint item = this.List_0[index];
			for (int i = 0; i < times; i++)
			{
				this.List_0.Insert(index, item);
			}
			if (index < this.ValidPointsCount)
			{
				this.ValidPointsCount += times;
			}
		}

		// Token: 0x0601448F RID: 83087 RVA: 0x00254A59 File Offset: 0x00252C59
		public void Clear()
		{
			this.List_0.Clear();
			this.ValidPointsCount = 0;
		}

		// Token: 0x04010F48 RID: 69448
		[NonSerialized]
		public List<ISpawnPoint> List_0 = new List<ISpawnPoint>();

		// Token: 0x04010F49 RID: 69449
		[NonSerialized]
		public List<ISpawnPoint> List_1 = new List<ISpawnPoint>();

		// Token: 0x04010F4A RID: 69450
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x02003281 RID: 12929
	public class Class2547 : ISpawnPoint, IPositionPoint, ISpawnPointCollider
	{
		// Token: 0x06014491 RID: 83089 RVA: 0x00254A8B File Offset: 0x00252C8B
		public Class2547()
		{
			this.Collider = this;
		}

		// Token: 0x170032A8 RID: 12968
		// (get) Token: 0x06014492 RID: 83090 RVA: 0x00254A9A File Offset: 0x00252C9A
		public string Id { get; }

		// Token: 0x170032A9 RID: 12969
		// (get) Token: 0x06014493 RID: 83091 RVA: 0x00254AA2 File Offset: 0x00252CA2
		public string Name { get; }

		// Token: 0x170032AA RID: 12970
		// (get) Token: 0x06014494 RID: 83092 RVA: 0x00254AAA File Offset: 0x00252CAA
		// (set) Token: 0x06014495 RID: 83093 RVA: 0x00254AB2 File Offset: 0x00252CB2
		public bool SpawnBlocked { get; set; }

		// Token: 0x170032AB RID: 12971
		// (get) Token: 0x06014496 RID: 83094 RVA: 0x00254ABB File Offset: 0x00252CBB
		public Vector3 Position { get; }

		// Token: 0x170032AC RID: 12972
		// (get) Token: 0x06014497 RID: 83095 RVA: 0x00254AC3 File Offset: 0x00252CC3
		public Quaternion Rotation { get; }

		// Token: 0x170032AD RID: 12973
		// (get) Token: 0x06014498 RID: 83096 RVA: 0x00254ACB File Offset: 0x00252CCB
		public EPlayerSideMask Sides { get; }

		// Token: 0x170032AE RID: 12974
		// (get) Token: 0x06014499 RID: 83097 RVA: 0x00254AD3 File Offset: 0x00252CD3
		public ESpawnCategoryMask Categories { get; }

		// Token: 0x170032AF RID: 12975
		// (get) Token: 0x0601449A RID: 83098 RVA: 0x00254ADB File Offset: 0x00252CDB
		public string Infiltration { get; }

		// Token: 0x170032B0 RID: 12976
		// (get) Token: 0x0601449B RID: 83099 RVA: 0x00254AE3 File Offset: 0x00252CE3
		public string BotZoneName { get; }

		// Token: 0x170032B1 RID: 12977
		// (get) Token: 0x0601449C RID: 83100 RVA: 0x00254AEB File Offset: 0x00252CEB
		public bool IsSnipeZone { get; }

		// Token: 0x170032B2 RID: 12978
		// (get) Token: 0x0601449D RID: 83101 RVA: 0x00254AF3 File Offset: 0x00252CF3
		public float DelayToCanSpawnSec { get; }

		// Token: 0x170032B3 RID: 12979
		// (get) Token: 0x0601449E RID: 83102 RVA: 0x00254AFB File Offset: 0x00252CFB
		// (set) Token: 0x0601449F RID: 83103 RVA: 0x00254B03 File Offset: 0x00252D03
		public float NextBornTime { get; set; }

		// Token: 0x170032B4 RID: 12980
		// (get) Token: 0x060144A0 RID: 83104 RVA: 0x00254B0C File Offset: 0x00252D0C
		// (set) Token: 0x060144A1 RID: 83105 RVA: 0x00254B14 File Offset: 0x00252D14
		public int CorePointId { get; set; }

		// Token: 0x170032B5 RID: 12981
		// (get) Token: 0x060144A2 RID: 83106 RVA: 0x00254B1D File Offset: 0x00252D1D
		public ISpawnPointCollider Collider { get; }

		// Token: 0x060144A3 RID: 83107 RVA: 0x00254B25 File Offset: 0x00252D25
		public bool Contains(Vector3 point)
		{
			return false;
		}

		// Token: 0x060144A4 RID: 83108 RVA: 0x00254B28 File Offset: 0x00252D28
		public string DebugInfo()
		{
			return "Invalid spawn point";
		}

		// Token: 0x060144A5 RID: 83109 RVA: 0x00254B2F File Offset: 0x00252D2F
		public float CalcMultiSpawnDelay(float additionalDelay, BotCreationDataClass creactionData)
		{
			return additionalDelay;
		}

		// Token: 0x060144A6 RID: 83110 RVA: 0x00254B32 File Offset: 0x00252D32
		public void Dispose()
		{
		}

		// Token: 0x060144A7 RID: 83111 RVA: 0x00254B34 File Offset: 0x00252D34
		public bool IsNotCollidedArtillery(ServerShellingControllerClass artilleryShelling)
		{
			return false;
		}

		// Token: 0x060144A8 RID: 83112 RVA: 0x00254B37 File Offset: 0x00252D37
		public bool IsInPlayersIndividualLimits(BotCreationDataClass creationData)
		{
			return false;
		}

		// Token: 0x060144A9 RID: 83113 RVA: 0x00254B3A File Offset: 0x00252D3A
		public void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationDataClass creationData)
		{
		}

		// Token: 0x04010F4B RID: 69451
		public static readonly SpawnSystemClass.Class2547 Instance = new SpawnSystemClass.Class2547();

		// Token: 0x04010F4C RID: 69452
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;

		// Token: 0x04010F4D RID: 69453
		[CompilerGenerated]
		[NonSerialized]
		public string String_1;

		// Token: 0x04010F4E RID: 69454
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x04010F4F RID: 69455
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x04010F50 RID: 69456
		[CompilerGenerated]
		[NonSerialized]
		public Quaternion Quaternion_0;

		// Token: 0x04010F51 RID: 69457
		[CompilerGenerated]
		[NonSerialized]
		public EPlayerSideMask EplayerSideMask_0;

		// Token: 0x04010F52 RID: 69458
		[CompilerGenerated]
		[NonSerialized]
		public ESpawnCategoryMask EspawnCategoryMask_0;

		// Token: 0x04010F53 RID: 69459
		[CompilerGenerated]
		[NonSerialized]
		public string String_2;

		// Token: 0x04010F54 RID: 69460
		[CompilerGenerated]
		[NonSerialized]
		public string String_3;

		// Token: 0x04010F55 RID: 69461
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x04010F56 RID: 69462
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x04010F57 RID: 69463
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x04010F58 RID: 69464
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;

		// Token: 0x04010F59 RID: 69465
		[CompilerGenerated]
		[NonSerialized]
		public ISpawnPointCollider IspawnPointCollider_0;
	}

	// Token: 0x02003282 RID: 12930
	public class Class408 : LoggerClass
	{
		// Token: 0x060144AB RID: 83115 RVA: 0x00254B48 File Offset: 0x00252D48
		public Class408(SpawnSystemClass system, LoggerMode mode) : base("spawnsystem", mode, false)
		{
			this.SpawnSystemClass = system;
		}

		// Token: 0x060144AC RID: 83116 RVA: 0x00254B5E File Offset: 0x00252D5E
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void method_3(IReadOnlyCollection<ISpawnPoint> spawnPoints, string sourceName = null)
		{
			base.LogInfo(string.Format("Source {0} spawnPoints.Count:{1}", sourceName, spawnPoints.Count), Array.Empty<object>());
		}

		// Token: 0x060144AD RID: 83117 RVA: 0x006E9A18 File Offset: 0x006E7C18
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void method_4(IReadOnlyCollection<ISpawnPoint> spawnPoints, string sourceName = null, params ValueTuple<object, object>[] args)
		{
			LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawnsystem", "Filtered " + sourceName + " spawns");
			IDictionary<object, object> properties = logEventInfo.Properties;
			properties["count"] = spawnPoints.Count;
			if (args != null)
			{
				foreach (ValueTuple<object, object> valueTuple in args)
				{
					object item = valueTuple.Item1;
					object item2 = valueTuple.Item2;
					properties[item] = item2;
				}
			}
			base.Log(logEventInfo);
		}

		// Token: 0x060144AE RID: 83118 RVA: 0x00254B81 File Offset: 0x00252D81
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void method_5(IReadOnlyCollection<IPlayer> persons, string sourceName = null)
		{
			base.LogInfo(string.Format("Source {0} persons.Count:{1}", sourceName, persons.Count), Array.Empty<object>());
		}

		// Token: 0x060144AF RID: 83119 RVA: 0x006E9A9C File Offset: 0x006E7C9C
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void method_6(IReadOnlyCollection<IPlayer> persons, string sourceName = null, params ValueTuple<object, object>[] args)
		{
			LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawnsystem", "Filtered " + sourceName + " persons");
			IDictionary<object, object> properties = logEventInfo.Properties;
			properties["count"] = persons.Count;
			if (args != null)
			{
				foreach (ValueTuple<object, object> valueTuple in args)
				{
					object item = valueTuple.Item1;
					object item2 = valueTuple.Item2;
					properties[item] = item2;
				}
			}
			base.Log(logEventInfo);
		}

		// Token: 0x060144B0 RID: 83120 RVA: 0x006E9B20 File Offset: 0x006E7D20
		public void method_7(string message = null)
		{
			string format = "InvalidSpawnPoint..." + message;
			base.LogWarn(format, Array.Empty<object>());
		}

		// Token: 0x060144B1 RID: 83121 RVA: 0x006E9B48 File Offset: 0x006E7D48
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void method_8(ISpawnPoint spawnPoint, float currentTime, bool isPlayer = false)
		{
			LogEventInfo logEventInfo = new LogEventInfo(LogLevel.Info, "spawnsystem", "NextBornTime");
			IDictionary<object, object> properties = logEventInfo.Properties;
			properties["Id"] = spawnPoint.Id;
			properties["Name"] = spawnPoint.Name;
			properties["NextBornTime"] = spawnPoint.NextBornTime;
			properties["CurrentTime"] = currentTime;
			properties["isPlayer"] = isPlayer;
			base.Log(logEventInfo);
		}

		// Token: 0x060144B2 RID: 83122 RVA: 0x00254BA4 File Offset: 0x00252DA4
		public bool IsTraceEnable()
		{
			return SpawnSystemClass.Class408_0.IsEnabled(LogLevel.Trace);
		}

		// Token: 0x060144B3 RID: 83123 RVA: 0x00254BB5 File Offset: 0x00252DB5
		public void TraceSpawnTime(ISpawnPoint spawnPoint, float time, bool isValid)
		{
			SpawnSystemClass.Class408_0.LogTrace("Check Spawn Time Name:{3} Point:{0} time:{1} valid:{2}", new object[]
			{
				spawnPoint.Position,
				time,
				isValid,
				spawnPoint.Name
			});
		}

		// Token: 0x060144B4 RID: 83124 RVA: 0x00254BF5 File Offset: 0x00252DF5
		public void TraceSpawnSide(ISpawnPoint spawnPoint, EPlayerSide? profileDataSide, bool isValid)
		{
			SpawnSystemClass.Class408_0.LogTrace("Check Spawn Side Name:{3} Point:{0} time:{1} valid:{2}", new object[]
			{
				spawnPoint.Position,
				profileDataSide,
				isValid,
				spawnPoint.Name
			});
		}

		// Token: 0x060144B5 RID: 83125 RVA: 0x006E9BD0 File Offset: 0x006E7DD0
		public void TraceSpawnIsNotCollided(ISpawnPoint spawnPoint, IPlayer[] exceptAIPlayers, bool isValid)
		{
			if (this.IsTraceEnable())
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (IPlayer player in exceptAIPlayers)
				{
					float magnitude = (player.Position - spawnPoint.Position).magnitude;
					string value = string.Format(" player Pos:{0} id:{1} dist:{2} \n", player.Position, player.Id, magnitude);
					stringBuilder.Append(value);
				}
				SpawnSystemClass.Class408_0.LogTrace("Check Spawn IsNotCollided Name:{2} Point:{0} exceptAIPlayers:{3} valid:{1}  wideInfo:{4}", new object[]
				{
					spawnPoint.Position,
					isValid,
					spawnPoint.Name,
					exceptAIPlayers.Length,
					stringBuilder.ToString()
				});
			}
		}

		// Token: 0x04010F5A RID: 69466
		[NonSerialized]
		public const string String_0 = "spawnsystem";

		// Token: 0x04010F5B RID: 69467
		[NonSerialized]
		public SpawnSystemClass SpawnSystemClass;
	}

	// Token: 0x02003283 RID: 12931
	[CompilerGenerated]
	[Serializable]
	public class Class2548
	{
		// Token: 0x060144B8 RID: 83128 RVA: 0x00254C49 File Offset: 0x00252E49
		public bool method_0(ISpawnPoint sp)
		{
			return !sp.SpawnBlocked;
		}

		// Token: 0x060144B9 RID: 83129 RVA: 0x00254C54 File Offset: 0x00252E54
		public bool method_1(ISpawnPoint spawnPoint)
		{
			return spawnPoint.Categories.ContainBossCategory();
		}

		// Token: 0x060144BA RID: 83130 RVA: 0x00254C61 File Offset: 0x00252E61
		public bool method_2(ISpawnPoint spawnPoint)
		{
			return spawnPoint.Categories.ContainBotPmcCategory();
		}

		// Token: 0x060144BB RID: 83131 RVA: 0x006E9C9C File Offset: 0x006E7E9C
		public bool method_3(Player alivePlayer)
		{
			if (!alivePlayer.IsAI)
			{
				EPlayerSide side = alivePlayer.Side;
				return side == EPlayerSide.Bear || side == EPlayerSide.Usec;
			}
			return false;
		}

		// Token: 0x04010F5C RID: 69468
		public static readonly SpawnSystemClass.Class2548 class2548_0 = new SpawnSystemClass.Class2548();

		// Token: 0x04010F5D RID: 69469
		public static Func<ISpawnPoint, bool> func_0;

		// Token: 0x04010F5E RID: 69470
		public static Func<ISpawnPoint, bool> func_1;

		// Token: 0x04010F5F RID: 69471
		public static Func<ISpawnPoint, bool> func_2;

		// Token: 0x04010F60 RID: 69472
		public static Func<Player, bool> func_3;
	}

	// Token: 0x02003284 RID: 12932
	[CompilerGenerated]
	public class Class2549
	{
		// Token: 0x060144BD RID: 83133 RVA: 0x006E9CCC File Offset: 0x006E7ECC
		public ISpawnPoint method_0(IReadOnlyList<ISpawnPoint> list)
		{
			GClass699 debugCollector = new GClass699("SelectInvalidSpawnPoint");
			ISpawnPoint spawnPoint = list.smethod_5(this.noneGroupPlayers, debugCollector, SpawnSystemClass.Class408_0);
			if (spawnPoint == null)
			{
				spawnPoint = list.RandomElement<ISpawnPoint>();
			}
			return spawnPoint ?? SpawnSystemClass.Class2547.Instance;
		}

		// Token: 0x060144BE RID: 83134 RVA: 0x00254C76 File Offset: 0x00252E76
		public bool method_1(ISpawnPoint spawnPoint)
		{
			return spawnPoint.smethod_0(this.category);
		}

		// Token: 0x060144BF RID: 83135 RVA: 0x00254C84 File Offset: 0x00252E84
		public bool method_2(ISpawnPoint spawnPoint)
		{
			return spawnPoint.smethod_1(this.side);
		}

		// Token: 0x060144C0 RID: 83136 RVA: 0x00254C92 File Offset: 0x00252E92
		public bool method_3(ISpawnPoint spawnPoint)
		{
			return spawnPoint.smethod_2(this.infiltration);
		}

		// Token: 0x04010F61 RID: 69473
		public IPlayer[] noneGroupPlayers;

		// Token: 0x04010F62 RID: 69474
		public ESpawnCategory category;

		// Token: 0x04010F63 RID: 69475
		public EPlayerSide side;

		// Token: 0x04010F64 RID: 69476
		public string infiltration;
	}

	// Token: 0x02003285 RID: 12933
	[CompilerGenerated]
	public class Class2550
	{
		// Token: 0x060144C2 RID: 83138 RVA: 0x006E9D0C File Offset: 0x006E7F0C
		public float method_0(ISpawnPoint sp)
		{
			return (sp.Position - this.closestBossPos.Value).sqrMagnitude;
		}

		// Token: 0x060144C3 RID: 83139 RVA: 0x00254CA8 File Offset: 0x00252EA8
		public bool method_1(ISpawnPoint sp)
		{
			return sp.IsValid(this.time);
		}

		// Token: 0x060144C4 RID: 83140 RVA: 0x00254CB6 File Offset: 0x00252EB6
		public bool method_2(ISpawnPoint sp)
		{
			return sp.IsValid(this.profileData.Side);
		}

		// Token: 0x060144C5 RID: 83141 RVA: 0x00254CC9 File Offset: 0x00252EC9
		public bool method_3(ISpawnPoint sp)
		{
			return sp.IsInPlayersIndividualLimits(this.profileData);
		}

		// Token: 0x060144C6 RID: 83142 RVA: 0x00254CD7 File Offset: 0x00252ED7
		public float method_4(ISpawnPoint spawnPoint)
		{
			return -spawnPoint.MinDistanceSqr(this.allPlayers);
		}

		// Token: 0x060144C7 RID: 83143 RVA: 0x00254CE6 File Offset: 0x00252EE6
		public bool method_5(ISpawnPoint sp)
		{
			return sp.IsValid(this.profileData.Side);
		}

		// Token: 0x04010F65 RID: 69477
		public Vector3? closestBossPos;

		// Token: 0x04010F66 RID: 69478
		public float time;

		// Token: 0x04010F67 RID: 69479
		public BotCreationDataClass profileData;

		// Token: 0x04010F68 RID: 69480
		public GClass699 debugCollector;

		// Token: 0x04010F69 RID: 69481
		public IPlayer[] allPlayers;
	}

	// Token: 0x02003286 RID: 12934
	[CompilerGenerated]
	public class Class2551
	{
		// Token: 0x060144C9 RID: 83145 RVA: 0x00254D01 File Offset: 0x00252F01
		public bool method_0(ISpawnPoint sp)
		{
			return sp.IsValid(this.enemies, 3f, this.class2550_0.debugCollector);
		}

		// Token: 0x060144CA RID: 83146 RVA: 0x006E9D38 File Offset: 0x006E7F38
		public bool method_1(ISpawnPoint sp)
		{
			List<int> list;
			return sp.IsNotCollided(this.enemies, out list);
		}

		// Token: 0x060144CB RID: 83147 RVA: 0x00254D1F File Offset: 0x00252F1F
		public bool method_2(ISpawnPoint sp)
		{
			return sp.IsNotCollidedArtillery(this.artilleryController);
		}

		// Token: 0x04010F6A RID: 69482
		public IPlayer[] enemies;

		// Token: 0x04010F6B RID: 69483
		public ServerShellingControllerClass artilleryController;

		// Token: 0x04010F6C RID: 69484
		public SpawnSystemClass.Class2550 class2550_0;
	}

	// Token: 0x02003287 RID: 12935
	[CompilerGenerated]
	public class Class2552
	{
		// Token: 0x060144CD RID: 83149 RVA: 0x00254D35 File Offset: 0x00252F35
		public bool method_0(ISpawnPoint point)
		{
			return point.IsNotCollided(this.playersToCheck, out this.collidedIds);
		}

		// Token: 0x060144CE RID: 83150 RVA: 0x006E9D54 File Offset: 0x006E7F54
		public float method_1(ISpawnPoint point)
		{
			SpawnSystemClass.Class2553 @class = new SpawnSystemClass.Class2553();
			@class.point = point;
			return -this.playersToCheck.Sum(new Func<IPlayer, float>(@class.method_0));
		}

		// Token: 0x04010F6D RID: 69485
		public HashSet<IPlayer> playersToCheck;

		// Token: 0x04010F6E RID: 69486
		public List<int> collidedIds;
	}

	// Token: 0x02003288 RID: 12936
	[CompilerGenerated]
	public class Class2553
	{
		// Token: 0x060144D0 RID: 83152 RVA: 0x006E9D88 File Offset: 0x006E7F88
		public float method_0(IPlayer player)
		{
			return (player.Position - this.point.Position).sqrMagnitude;
		}

		// Token: 0x04010F6F RID: 69487
		public ISpawnPoint point;
	}

	// Token: 0x02003289 RID: 12937
	[CompilerGenerated]
	public class Class2554
	{
		// Token: 0x060144D2 RID: 83154 RVA: 0x006E9DB4 File Offset: 0x006E7FB4
		public float method_0(ISpawnPoint sp)
		{
			return (sp.Position - this.position.Value).sqrMagnitude;
		}

		// Token: 0x04010F70 RID: 69488
		public Vector3? position;
	}

	// Token: 0x0200328A RID: 12938
	[CompilerGenerated]
	public class Class2555
	{
		// Token: 0x060144D4 RID: 83156 RVA: 0x00254D61 File Offset: 0x00252F61
		public bool method_0(ISpawnPoint point)
		{
			return point.IsValid(this.time);
		}

		// Token: 0x060144D5 RID: 83157 RVA: 0x00254D6F File Offset: 0x00252F6F
		public bool method_1(ISpawnPoint sp)
		{
			return sp.IsValid(this.creationData.Side);
		}

		// Token: 0x060144D6 RID: 83158 RVA: 0x006E9DE0 File Offset: 0x006E7FE0
		public bool method_2(ISpawnPoint sp)
		{
			List<int> list;
			return sp.IsNotCollided(this.allPotentialEnemiesPlayers, out list);
		}

		// Token: 0x060144D7 RID: 83159 RVA: 0x006E9DFC File Offset: 0x006E7FFC
		public float method_3(ISpawnPoint point)
		{
			this.dinstancesSum = 0f;
			for (int i = 0; i < this.alivePmcPlayers.Count; i++)
			{
				float num = point.Position.SqrDistance(this.alivePmcPlayers[i].Position);
				this.dinstancesSum += num;
			}
			return -this.dinstancesSum;
		}

		// Token: 0x04010F71 RID: 69489
		public float time;

		// Token: 0x04010F72 RID: 69490
		public BotCreationDataClass creationData;

		// Token: 0x04010F73 RID: 69491
		public List<IPlayer> allPotentialEnemiesPlayers;

		// Token: 0x04010F74 RID: 69492
		public float dinstancesSum;

		// Token: 0x04010F75 RID: 69493
		public List<Player> alivePmcPlayers;
	}

	// Token: 0x0200328B RID: 12939
	[CompilerGenerated]
	public class Class2556
	{
		// Token: 0x060144D9 RID: 83161 RVA: 0x00254D8A File Offset: 0x00252F8A
		public bool method_0(Player player)
		{
			return this.warnAndEmemiesBotTypes.Contains(player.Profile.Info.Settings.Role);
		}

		// Token: 0x04010F76 RID: 69494
		public HashSet<WildSpawnType> warnAndEmemiesBotTypes;
	}

	// Token: 0x0200328C RID: 12940
	[CompilerGenerated]
	public class Class2557
	{
		// Token: 0x060144DB RID: 83163 RVA: 0x006E9E5C File Offset: 0x006E805C
		public bool method_0(ISpawnPoint sp)
		{
			this.debugLoggerCollector.AddValidSpawnPoint(sp);
			bool flag = sp.IsValid(this.time);
			this.debugLoggerCollector.AddValidSpawnPointTime(sp, flag, this.time);
			flag = (flag && sp.IsValid(this.profileData.Side));
			this.debugLoggerCollector.AddValidSpawnPointSide(sp, flag, this.profileData.Side);
			flag = (flag && sp.IsValid(this.carePlayers, this.distanceSqr, this.debugLoggerCollector));
			this.debugLoggerCollector.SetValid(flag);
			flag = (flag && sp.IsNotCollidedArtillery(this.artilleryController));
			this.debugLoggerCollector.SetValid(flag);
			return flag && sp.IsValid(ESpawnCategoryMask.Player | ESpawnCategoryMask.Coop);
		}

		// Token: 0x060144DC RID: 83164 RVA: 0x006E9F20 File Offset: 0x006E8120
		public bool method_1(ISpawnPoint sp)
		{
			this.debugLoggerCollector.AddValidSpawnPoint(sp);
			bool flag = sp.IsValid(this.time);
			this.debugLoggerCollector.AddValidSpawnPointTime(sp, flag, this.time);
			flag = (flag && sp.IsValid(this.profileData.Side));
			this.debugLoggerCollector.AddValidSpawnPointSide(sp, flag, this.profileData.Side);
			flag = (flag && sp.IsValid(this.carePlayers, this.distanceSqr, this.debugLoggerCollector));
			this.debugLoggerCollector.SetValid(flag);
			return flag && sp.IsValid(ESpawnCategoryMask.Player | ESpawnCategoryMask.Coop);
		}

		// Token: 0x04010F77 RID: 69495
		public GClass699 debugLoggerCollector;

		// Token: 0x04010F78 RID: 69496
		public float time;

		// Token: 0x04010F79 RID: 69497
		public IGetProfileData profileData;

		// Token: 0x04010F7A RID: 69498
		public IReadOnlyCollection<IPlayer> carePlayers;

		// Token: 0x04010F7B RID: 69499
		public float distanceSqr;

		// Token: 0x04010F7C RID: 69500
		public ServerShellingControllerClass artilleryController;
	}

	// Token: 0x0200328D RID: 12941
	[CompilerGenerated]
	public class Class2558
	{
		// Token: 0x060144DE RID: 83166 RVA: 0x006E9FC4 File Offset: 0x006E81C4
		public float method_0(ISpawnPoint sp)
		{
			return (sp.Position - this.playersCenter).sqrMagnitude;
		}

		// Token: 0x04010F7D RID: 69501
		public Vector3 playersCenter;
	}
}
