using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200011E RID: 286
public interface IBot
{
	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000772 RID: 1906
	WildSpawnType Type { get; }

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000773 RID: 1907
	Vector3 Position { get; }

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x06000774 RID: 1908
	EnemyInfo GoalEnemy { get; }

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000775 RID: 1909
	BotSettingsComponents Settings { get; }

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x06000776 RID: 1910
	IBossToFollow BossToFollow { get; }

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000777 RID: 1911
	ICoversData Covers { get; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000778 RID: 1912
	int Id { get; }

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000779 RID: 1913
	bool IsDamaged { get; }

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x0600077A RID: 1914
	BotGrenadeController BotGrenadeController { get; }

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x0600077B RID: 1915
	LayerMask LookSensorMask { get; }

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x0600077C RID: 1916
	CustomNavigationPoint CurCustomCoverPoint { get; }

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x0600077D RID: 1917
	StandartBotBrain Brain { get; }

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x0600077E RID: 1918
	CustomNavigationPoint LastCover { get; }

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x0600077F RID: 1919
	int ConnectionGroupId { get; }

	// Token: 0x06000780 RID: 1920
	HashSet<Vector3> CarePositions();

	// Token: 0x06000781 RID: 1921
	List<NavGraphVoxelSimple> GetVoxelesInRadius(int step);

	// Token: 0x06000782 RID: 1922
	float MaxShootDist();

	// Token: 0x06000783 RID: 1923
	NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos);

	// Token: 0x06000784 RID: 1924
	void SetLastSearchDebug(DebugCoverFindGraphSearchData debug);

	// Token: 0x06000785 RID: 1925
	bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point);

	// Token: 0x06000786 RID: 1926
	List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false);

	// Token: 0x06000787 RID: 1927
	GroupPoint GetClosest(Vector3 pos, int botCGid);

	// Token: 0x06000788 RID: 1928
	GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage = true);
}
