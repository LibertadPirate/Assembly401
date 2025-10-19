using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class BotCoverSearchInfo : GClass429, IBot
{
	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x0600110A RID: 4362 RVA: 0x00180FFC File Offset: 0x0017F1FC
	public StandartBotBrain Brain
	{
		get
		{
			return this.BotOwner_0.Brain;
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x0600110B RID: 4363 RVA: 0x00181009 File Offset: 0x0017F209
	public CustomNavigationPoint LastCover
	{
		get
		{
			return this.BotOwner_0.Memory.BotCurrentCoverInfo.LastCover;
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x0600110C RID: 4364 RVA: 0x00181020 File Offset: 0x0017F220
	public int ConnectionGroupId
	{
		get
		{
			return this.BotOwner_0.StartCorePoint.ConnectionGroupId;
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x0600110D RID: 4365 RVA: 0x00181032 File Offset: 0x0017F232
	public WildSpawnType Type
	{
		get
		{
			return this.BotOwner_0.Profile.Info.Settings.Role;
		}
	}

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x0600110E RID: 4366 RVA: 0x0018104E File Offset: 0x0017F24E
	public Vector3 Position
	{
		get
		{
			return this.BotOwner_0.Position;
		}
	}

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x0600110F RID: 4367 RVA: 0x0018105B File Offset: 0x0017F25B
	public DebugCoverFindGraphSearchData LastDebugFunc
	{
		get
		{
			return this.LastDebug;
		}
	}

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x06001110 RID: 4368 RVA: 0x00181063 File Offset: 0x0017F263
	public DebugCoverFindGraphClosests LastDebugClosest
	{
		get
		{
			return this.LastDebugClosests;
		}
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06001111 RID: 4369 RVA: 0x0018106B File Offset: 0x0017F26B
	public IBossToFollow BossToFollow
	{
		get
		{
			return this.BotOwner_0.BotFollower.BossToFollow;
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06001112 RID: 4370 RVA: 0x0018107D File Offset: 0x0017F27D
	public ICoversData Covers
	{
		get
		{
			return this.BotOwner_0.Covers;
		}
	}

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06001113 RID: 4371 RVA: 0x0018108A File Offset: 0x0017F28A
	public int Id
	{
		get
		{
			return this.BotOwner_0.Id;
		}
	}

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06001114 RID: 4372 RVA: 0x00181097 File Offset: 0x0017F297
	public bool IsDamaged
	{
		get
		{
			return this.BotOwner_0.Memory.IsDamaged;
		}
	}

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06001115 RID: 4373 RVA: 0x001810A9 File Offset: 0x0017F2A9
	public BotGrenadeController BotGrenadeController
	{
		get
		{
			return this.BotOwner_0.WeaponManager.Grenades;
		}
	}

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06001116 RID: 4374 RVA: 0x001810BB File Offset: 0x0017F2BB
	public LayerMask LookSensorMask
	{
		get
		{
			return this.BotOwner_0.LookSensor.Mask;
		}
	}

	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06001117 RID: 4375 RVA: 0x001810CD File Offset: 0x0017F2CD
	public CustomNavigationPoint CurCustomCoverPoint
	{
		get
		{
			return this.BotOwner_0.Memory.CurCustomCoverPoint;
		}
	}

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x06001118 RID: 4376 RVA: 0x001810DF File Offset: 0x0017F2DF
	public BotSettingsComponents Settings
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings;
		}
	}

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x06001119 RID: 4377 RVA: 0x001810F1 File Offset: 0x0017F2F1
	public EnemyInfo GoalEnemy
	{
		get
		{
			return this.BotOwner_0.Memory.GoalEnemy;
		}
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x00181103 File Offset: 0x0017F303
	public BotCoverSearchInfo(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x0018110C File Offset: 0x0017F30C
	public HashSet<Vector3> CarePositions()
	{
		return this.BotOwner_0.CarePositions();
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x00181119 File Offset: 0x0017F319
	public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
	{
		return this.BotOwner_0.Covers.GetVoxelesInRadius(step);
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x0018112C File Offset: 0x0017F32C
	public float MaxShootDist()
	{
		return this.BotOwner_0.LookSensor.MaxShootDist;
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x0018113E File Offset: 0x0017F33E
	public NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos)
	{
		return this.BotOwner_0.VoxelesPersonalData.GetVoxelSafe(centerPos, false);
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x00181152 File Offset: 0x0017F352
	public void SetLastSearchDebug(DebugCoverFindGraphSearchData debug)
	{
		this.LastDebug = debug;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x0018115B File Offset: 0x0017F35B
	public bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point)
	{
		return this.BotOwner_0.BotsGroup.CoverPointMaster.IsCurrentPointGood(dataSearchType, data, out point);
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x00181175 File Offset: 0x0017F375
	public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false)
	{
		return this.BotOwner_0.VoxelesPersonalData.GetVoxelesExtended(pos, r, onlyWithPoints);
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0018118A File Offset: 0x0017F38A
	public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int r, int connectionGroup, bool withFoliage)
	{
		return this.BotOwner_0.VoxelesPersonalData.GetClosestsPointVoxelesExtended(pos, r, connectionGroup, withFoliage);
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x001811A1 File Offset: 0x0017F3A1
	public GroupPoint GetClosest(Vector3 pos, int botCGid)
	{
		return this.BotOwner_0.BotsController.CoversData.GetClosest(pos, botCGid);
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x001811BA File Offset: 0x0017F3BA
	public void TryDrawGizmosLastSearchDebugByFull()
	{
		if (this.DebugLastCoverDrawSteps <= 0)
		{
			return;
		}
		DebugCoverFindGraphSearchData lastDebug = this.LastDebug;
		if (lastDebug == null)
		{
			return;
		}
		lastDebug.GizmosDrawBySteps(this.DebugLastCoverDrawSteps);
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x001811DC File Offset: 0x0017F3DC
	public void TryDrawGizmosLastSearchDebugClosest()
	{
		if (this.DebugLastCoverDrawClosests <= 0)
		{
			return;
		}
		DebugCoverFindGraphClosests lastDebugClosests = this.LastDebugClosests;
		if (lastDebugClosests == null)
		{
			return;
		}
		lastDebugClosests.GizmosDrawBySteps(this.DebugLastCoverDrawClosests);
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x001811FE File Offset: 0x0017F3FE
	public void SetLastSearchClosestsDebug(GClass368<GroupPointSearchData> list, Vector3 startPos, CustomNavigationPoint taken)
	{
		if (this.LastDebugClosests == null)
		{
			this.LastDebugClosests = new DebugCoverFindGraphClosests();
		}
		this.LastDebugClosests.UpdateList(list, startPos, taken);
	}

	// Token: 0x04000D73 RID: 3443
	[NonSerialized]
	public DebugCoverFindGraphSearchData LastDebug;

	// Token: 0x04000D74 RID: 3444
	[NonSerialized]
	public DebugCoverFindGraphClosests LastDebugClosests;

	// Token: 0x04000D75 RID: 3445
	public int DebugLastCoverDrawSteps;

	// Token: 0x04000D76 RID: 3446
	public int DebugLastCoverDrawClosests;
}
