using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001BD5 RID: 7125
public abstract class GClass3586
{
	// Token: 0x0600D813 RID: 55315 RVA: 0x002072A7 File Offset: 0x002054A7
	public static bool smethod_0([NotNull] this ISpawnPoint spawnPoint, ESpawnCategory category)
	{
		return spawnPoint.Categories.Contain(category);
	}

	// Token: 0x0600D814 RID: 55316 RVA: 0x002072B5 File Offset: 0x002054B5
	public static bool smethod_1([NotNull] this ISpawnPoint spawnPoint, EPlayerSide side)
	{
		return spawnPoint.Sides.Contain(side);
	}

	// Token: 0x0600D815 RID: 55317 RVA: 0x002072C3 File Offset: 0x002054C3
	public static bool smethod_2([NotNull] this ISpawnPoint spawnPoint, string infiltration = null)
	{
		return string.IsNullOrEmpty(infiltration) || spawnPoint.Infiltration == infiltration;
	}

	// Token: 0x0600D816 RID: 55318 RVA: 0x002072DB File Offset: 0x002054DB
	public static bool smethod_3([NotNull] this ISpawnPoint spawnPoint, params string[] spawnPointsFilter)
	{
		return spawnPointsFilter == null || spawnPointsFilter.Length == 0 || spawnPointsFilter.Contains(spawnPoint.Id);
	}

	// Token: 0x0600D817 RID: 55319 RVA: 0x002072F2 File Offset: 0x002054F2
	public static bool IsCollided([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> persons, out List<int> collidedIds)
	{
		IEnumerable<IPlayer> enumerable = spawnPoint.Collided(persons, out collidedIds);
		return enumerable != null && enumerable.Any<IPlayer>();
	}

	// Token: 0x0600D818 RID: 55320 RVA: 0x00207307 File Offset: 0x00205507
	public static bool IsNotCollided([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> persons, out List<int> collidedIds)
	{
		return !spawnPoint.IsCollided(persons, out collidedIds);
	}

	// Token: 0x0600D819 RID: 55321 RVA: 0x00578234 File Offset: 0x00576434
	[CanBeNull]
	public static IEnumerable<IPlayer> Collided([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> persons, out List<int> collidedIds)
	{
		GClass3586.Class2539 @class = new GClass3586.Class2539();
		@class.spawnPoint = spawnPoint;
		@class.collidedList = new List<int>();
		IEnumerable<IPlayer> result = (persons != null) ? persons.Where(new Func<IPlayer, bool>(@class.method_0)).ToList<IPlayer>() : null;
		collidedIds = @class.collidedList;
		return result;
	}

	// Token: 0x0600D81A RID: 55322 RVA: 0x00207314 File Offset: 0x00205514
	public static bool IsOccupied([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> persons, float sqrDistance = 1f)
	{
		return spawnPoint.SpawnBlocked || spawnPoint.Position.MinDistanceSqr(persons) < sqrDistance;
	}

	// Token: 0x0600D81B RID: 55323 RVA: 0x0020732F File Offset: 0x0020552F
	public static bool NotOccupied([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> persons, float sqrDistance = 1f)
	{
		return !spawnPoint.IsOccupied(persons, sqrDistance);
	}

	// Token: 0x0600D81C RID: 55324 RVA: 0x0020733C File Offset: 0x0020553C
	public static float MinDistanceSqr([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> players)
	{
		return spawnPoint.Position.MinDistanceSqr(players);
	}

	// Token: 0x0600D81D RID: 55325 RVA: 0x00578280 File Offset: 0x00576480
	public static float MinDistanceSqr(this Vector3 position, [CanBeNull] IReadOnlyCollection<IPlayer> players)
	{
		GClass3586.Class2536 @class = new GClass3586.Class2536();
		@class.position = position;
		if (players == null)
		{
			return 0f;
		}
		return players.Select(new Func<IPlayer, float>(@class.method_0)).Concat(new float[]
		{
			float.MaxValue
		}).Min();
	}

	// Token: 0x0600D81E RID: 55326 RVA: 0x005782D0 File Offset: 0x005764D0
	public static Vector3 CenterPosition([CanBeNull] this IReadOnlyCollection<IPlayer> players)
	{
		if (players != null && players.Count != 0)
		{
			return players.Aggregate(Vector3.zero, new Func<Vector3, IPlayer, Vector3>(GClass3586.Class2535.class2535_0.method_0)) / (float)players.Count;
		}
		return default(Vector3);
	}

	// Token: 0x0600D81F RID: 55327 RVA: 0x00578328 File Offset: 0x00576528
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, [CanBeNull] IReadOnlyCollection<IPlayer> players, float distanceSqr, GClass699 debugCollector)
	{
		if (spawnPoint == null)
		{
			Debug.LogError("Spawn point is null");
			return false;
		}
		if (spawnPoint.Collider == null)
		{
			Debug.LogError("spawnPoint.Collider is null");
			return false;
		}
		debugCollector.StartCheckCarePlayers(spawnPoint.Id);
		if (players != null && players.Count != 0)
		{
			foreach (IPlayer player in players)
			{
				if (player == null)
				{
					Debug.LogError("Player is null");
				}
				else
				{
					bool flag = spawnPoint.Collider.Contains(player.Position);
					debugCollector.CheckPlayer(spawnPoint.Id, player.Id, player.Position, spawnPoint.Collider, flag);
					if (flag)
					{
						return false;
					}
					float sqrMagnitude = (spawnPoint.Position - player.Position).sqrMagnitude;
					debugCollector.CheckDist(spawnPoint.Id, player.Id, player.Position, spawnPoint.Position, sqrMagnitude, distanceSqr);
					if (sqrMagnitude < distanceSqr)
					{
						return false;
					}
				}
			}
			debugCollector.CarePlayersIsGood(spawnPoint.Id);
			return true;
		}
		debugCollector.CarePlayersIsNull(spawnPoint.Id);
		return true;
	}

	// Token: 0x0600D820 RID: 55328 RVA: 0x0020734A File Offset: 0x0020554A
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, EPlayerSide? side)
	{
		return side == null || spawnPoint.IsValid((EPlayerSideMask)side.Value);
	}

	// Token: 0x0600D821 RID: 55329 RVA: 0x00207364 File Offset: 0x00205564
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, EPlayerSide side)
	{
		return spawnPoint.IsValid((EPlayerSideMask)side);
	}

	// Token: 0x0600D822 RID: 55330 RVA: 0x0020736D File Offset: 0x0020556D
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, ESpawnCategoryMask side)
	{
		return spawnPoint.Categories.Any(side);
	}

	// Token: 0x0600D823 RID: 55331 RVA: 0x0020737B File Offset: 0x0020557B
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, EPlayerSideMask sideMask)
	{
		return (DebugBotData.UseDebugData && DebugBotData.Instance.AnySideBornUse) || spawnPoint.Sides.Any(sideMask);
	}

	// Token: 0x0600D824 RID: 55332 RVA: 0x0020739E File Offset: 0x0020559E
	public static bool IsValid([NotNull] this ISpawnPoint spawnPoint, float time)
	{
		return spawnPoint.NextBornTime < time;
	}

	// Token: 0x0600D825 RID: 55333 RVA: 0x0057845C File Offset: 0x0057665C
	public static void SetUse([NotNull] this ISpawnPoint spawnPoint, float time, bool isPlayer = false, BotCreationDataClass creationData = null)
	{
		float num = isPlayer ? 15f : 10f;
		if (!isPlayer)
		{
			num = spawnPoint.CalcMultiSpawnDelay(num, creationData);
			spawnPoint.IncreaseUsedPlayerSpawnsForNearestPlayer(creationData);
		}
		spawnPoint.NextBornTime = time + spawnPoint.DelayToCanSpawnSec + num;
	}

	// Token: 0x0600D826 RID: 55334 RVA: 0x0057849C File Offset: 0x0057669C
	[CanBeNull]
	public static ISpawnPoint smethod_4([NotNull] this IReadOnlyList<ISpawnPoint> spawnPoints, [NotNull] IReadOnlyCollection<IPlayer> players, int sqrSafeDistanceMeters, [CanBeNull] SpawnSystemClass.Class408 logger = null)
	{
		if (players.Count == 0)
		{
			return spawnPoints.RandomElement<ISpawnPoint>().smethod_0(logger, "FirstOrDefault");
		}
		List<ISpawnPoint> list = new List<ISpawnPoint>();
		ISpawnPoint result = null;
		float num = 0f;
		foreach (ISpawnPoint spawnPoint in spawnPoints)
		{
			float num2 = spawnPoint.MinDistanceSqr(players);
			if (num2 > num)
			{
				num = num2;
				result = spawnPoint;
			}
			if (num2 >= (float)sqrSafeDistanceMeters)
			{
				list.Add(spawnPoint);
			}
		}
		if (list.Count > 0)
		{
			result = list.RandomElement<ISpawnPoint>();
		}
		return result.smethod_0(logger, "FarthestFromPlayersOnDistance");
	}

	// Token: 0x0600D827 RID: 55335 RVA: 0x00578548 File Offset: 0x00576748
	[CanBeNull]
	public static ISpawnPoint smethod_5([NotNull] this IReadOnlyList<ISpawnPoint> spawnPoints, [NotNull] IReadOnlyCollection<IPlayer> players, [NotNull] GClass699 debugCollector, [CanBeNull] SpawnSystemClass.Class408 logger = null)
	{
		debugCollector.StartCalcFarthestFromPlayers();
		if (players.Count == 0)
		{
			ISpawnPoint spawnPoint = spawnPoints.RandomElement<ISpawnPoint>().smethod_0(logger, "FirstOrDefault");
			debugCollector.AddFarthestFromPlayersResult(spawnPoint, -999f);
			return spawnPoint;
		}
		ISpawnPoint spawnPoint2 = null;
		float num = 0f;
		foreach (ISpawnPoint spawnPoint3 in spawnPoints)
		{
			float num2 = spawnPoint3.MinDistanceSqr(players);
			if (num2 > num)
			{
				num = num2;
				spawnPoint2 = spawnPoint3;
			}
			debugCollector.AddFarthestFromPlayers(spawnPoint3, num2);
		}
		debugCollector.AddFarthestFromPlayersResult(spawnPoint2, num);
		return spawnPoint2.smethod_0(logger, "FarthestFromPlayers");
	}

	// Token: 0x0600D828 RID: 55336 RVA: 0x005785F4 File Offset: 0x005767F4
	[CanBeNull]
	public static ISpawnPoint FindSpawnPointInPosition([NotNull] this IEnumerable<ISpawnPoint> spawnPoints, Vector3 position, float sqrDistance = 0.25f)
	{
		GClass3586.Class2537 @class = new GClass3586.Class2537();
		@class.position = position;
		@class.sqrDistance = sqrDistance;
		return spawnPoints.FirstOrDefault(new Func<ISpawnPoint, bool>(@class.method_0));
	}

	// Token: 0x0600D829 RID: 55337 RVA: 0x00578628 File Offset: 0x00576828
	[CanBeNull]
	public static ISpawnPoint smethod_6([NotNull] this IReadOnlyCollection<ISpawnPoint> spawnPoints, [NotNull] IReadOnlyCollection<IPlayer> groupPlayers, [NotNull] IReadOnlyCollection<IPlayer> noneGroupPlayers, [CanBeNull] SpawnSystemClass.Class408 logger = null)
	{
		GClass3586.Class2538 @class = new GClass3586.Class2538();
		@class.groupPlayers = groupPlayers;
		@class.noneGroupPlayers = noneGroupPlayers;
		if (@class.groupPlayers.Count == 0)
		{
			if (logger != null)
			{
				logger.LogInfo("FindGroupSpawnPoint - No group players", Array.Empty<object>());
			}
			return null;
		}
		@class.groupCenter = @class.groupPlayers.CenterPosition();
		spawnPoints = spawnPoints.OrderBy(new Func<ISpawnPoint, float>(@class.method_0)).ToList<ISpawnPoint>();
		if (@class.noneGroupPlayers.Count == 0)
		{
			return spawnPoints.FirstOrDefault(new Func<ISpawnPoint, bool>(@class.method_1)).smethod_0(logger, "FindGroupSpawnPoint.FirstOrDefault with no body");
		}
		ISpawnPoint spawnPoint = spawnPoints.FirstOrDefault(new Func<ISpawnPoint, bool>(@class.method_2));
		if (spawnPoint == null)
		{
			logger.LogError("can't find point for grouped player. Look to spawn log", Array.Empty<object>());
		}
		return spawnPoint;
	}

	// Token: 0x02003274 RID: 12916
	[CompilerGenerated]
	[Serializable]
	public class Class2535
	{
		// Token: 0x06014465 RID: 83045 RVA: 0x00254880 File Offset: 0x00252A80
		public Vector3 method_0(Vector3 position, IPlayer groupPlayer)
		{
			return position + groupPlayer.Position;
		}

		// Token: 0x04010F2F RID: 69423
		public static readonly GClass3586.Class2535 class2535_0 = new GClass3586.Class2535();

		// Token: 0x04010F30 RID: 69424
		public static Func<Vector3, IPlayer, Vector3> func_0;
	}

	// Token: 0x02003275 RID: 12917
	[CompilerGenerated]
	public class Class2536
	{
		// Token: 0x06014467 RID: 83047 RVA: 0x006E973C File Offset: 0x006E793C
		public float method_0(IPlayer player)
		{
			return (this.position - player.Position).sqrMagnitude;
		}

		// Token: 0x04010F31 RID: 69425
		public Vector3 position;
	}

	// Token: 0x02003276 RID: 12918
	[CompilerGenerated]
	public class Class2537
	{
		// Token: 0x06014469 RID: 83049 RVA: 0x006E9764 File Offset: 0x006E7964
		public bool method_0(ISpawnPoint spawnPoint)
		{
			return (spawnPoint.Position - this.position).sqrMagnitude < this.sqrDistance;
		}

		// Token: 0x04010F32 RID: 69426
		public Vector3 position;

		// Token: 0x04010F33 RID: 69427
		public float sqrDistance;
	}

	// Token: 0x02003277 RID: 12919
	[CompilerGenerated]
	public class Class2538
	{
		// Token: 0x0601446B RID: 83051 RVA: 0x006E9794 File Offset: 0x006E7994
		public float method_0(ISpawnPoint spawnPoint)
		{
			return (spawnPoint.Position - this.groupCenter).sqrMagnitude;
		}

		// Token: 0x0601446C RID: 83052 RVA: 0x002548A6 File Offset: 0x00252AA6
		public bool method_1(ISpawnPoint spawnPoint)
		{
			return spawnPoint.NotOccupied(this.groupPlayers, 1f);
		}

		// Token: 0x0601446D RID: 83053 RVA: 0x006E97BC File Offset: 0x006E79BC
		public bool method_2(ISpawnPoint spawnPoint)
		{
			List<int> list;
			return !spawnPoint.IsCollided(this.noneGroupPlayers, out list) && spawnPoint.NotOccupied(this.groupPlayers, 1f);
		}

		// Token: 0x04010F34 RID: 69428
		public Vector3 groupCenter;

		// Token: 0x04010F35 RID: 69429
		public IReadOnlyCollection<IPlayer> groupPlayers;

		// Token: 0x04010F36 RID: 69430
		public IReadOnlyCollection<IPlayer> noneGroupPlayers;
	}

	// Token: 0x02003278 RID: 12920
	[CompilerGenerated]
	public class Class2539
	{
		// Token: 0x0601446F RID: 83055 RVA: 0x002548C1 File Offset: 0x00252AC1
		public bool method_0(IPlayer person)
		{
			bool flag = this.spawnPoint.Collider.Contains(person.Position);
			if (flag)
			{
				this.collidedList.Add(person.Id);
			}
			return flag;
		}

		// Token: 0x04010F37 RID: 69431
		public ISpawnPoint spawnPoint;

		// Token: 0x04010F38 RID: 69432
		public List<int> collidedList;
	}
}
