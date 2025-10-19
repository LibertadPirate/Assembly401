using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020001DA RID: 474
public class GClass404 : IBot, ICoversData
{
	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0017CDEB File Offset: 0x0017AFEB
	// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0017CDF3 File Offset: 0x0017AFF3
	public WildSpawnType Type { get; set; }

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0017CDFC File Offset: 0x0017AFFC
	public Vector3 Position
	{
		get
		{
			return this.Tester.transform.position;
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0017CE0E File Offset: 0x0017B00E
	public bool GetTrulyDist
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0017CE11 File Offset: 0x0017B011
	public bool Protecting
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0017CE14 File Offset: 0x0017B014
	public EnemyInfo GoalEnemy
	{
		get
		{
			return this.Tester.GetGoalEnemy();
		}
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06000ADB RID: 2779 RVA: 0x0017CE21 File Offset: 0x0017B021
	// (set) Token: 0x06000ADC RID: 2780 RVA: 0x0017CE29 File Offset: 0x0017B029
	public BotSettingsComponents Settings { get; set; }

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0017CE32 File Offset: 0x0017B032
	public IBossToFollow BossToFollow
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06000ADE RID: 2782 RVA: 0x0017CE35 File Offset: 0x0017B035
	public ICoversData Covers
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0017CE38 File Offset: 0x0017B038
	public int Id
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0017CE3B File Offset: 0x0017B03B
	public bool IsDamaged
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0017CE3E File Offset: 0x0017B03E
	public BotGrenadeController BotGrenadeController
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x0017CE41 File Offset: 0x0017B041
	// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x0017CE49 File Offset: 0x0017B049
	public LayerMask LookSensorMask { get; set; }

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0017CE52 File Offset: 0x0017B052
	public CustomNavigationPoint CurCustomCoverPoint
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0017CE55 File Offset: 0x0017B055
	public StandartBotBrain Brain
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0017CE58 File Offset: 0x0017B058
	public CustomNavigationPoint LastCover { get; }

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0017CE60 File Offset: 0x0017B060
	public bool Boolean_0
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x0017CE63 File Offset: 0x0017B063
	public void Init(DebugCoverSystemTester tester)
	{
		this.Type = tester.WildSpawnType;
		this.Tester = tester;
		this.Settings = LocalBotSettingsProviderClass.GetSettings(BotDifficulty.normal, this.Type, this.Boolean_0);
		this.LookSensorMask = LayerMaskClass.HighPolyWithTerrainMask;
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x0017CE9B File Offset: 0x0017B09B
	public HashSet<Vector3> CarePositions()
	{
		return this.Tester.CarePositions();
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x0017CEA8 File Offset: 0x0017B0A8
	public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
	{
		Debug.LogError("not implemented todo");
		return new List<NavGraphVoxelSimple>();
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0017CEB9 File Offset: 0x0017B0B9
	public float MaxShootDist()
	{
		return this.Tester.MaxShootDist;
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x0017CEC6 File Offset: 0x0017B0C6
	public NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos)
	{
		return null;
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x0017CEC9 File Offset: 0x0017B0C9
	public void SetPathToCover(CustomNavigationPoint resultPoint)
	{
		Debug.Log("SetPathToCover ok");
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x0017CED5 File Offset: 0x0017B0D5
	public NavGraphEditorPoint NextPointToGo()
	{
		return null;
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x0017CED8 File Offset: 0x0017B0D8
	public NavGraphContainer GetNavGraphContainer()
	{
		return this.NavGraphContainer_0;
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x0017CEE0 File Offset: 0x0017B0E0
	public void SetLastSearchDebug(DebugCoverFindGraphSearchData debug)
	{
		Debug.Log("SetLastSearchDebug");
		this.DebugCoverFindGraphSearchData_0 = debug;
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x0017CEF3 File Offset: 0x0017B0F3
	public bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point)
	{
		point = null;
		return false;
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0017CEF9 File Offset: 0x0017B0F9
	public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x0017CF00 File Offset: 0x0017B100
	public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r)
	{
		throw new NotImplementedException();
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0017CF07 File Offset: 0x0017B107
	public CustomNavigationPoint[] CoverPoints
	{
		get
		{
			return this._coverPoints;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0017CF0F File Offset: 0x0017B10F
	public CustomNavigationPoint[] AmbushPoints
	{
		get
		{
			return this._ambushPoints;
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0017CF17 File Offset: 0x0017B117
	public CustomNavigationPoint[] BushPoints
	{
		get
		{
			return this._bushPoints;
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0017CF1F File Offset: 0x0017B11F
	public CustomNavigationPoint[] AllPoints
	{
		get
		{
			return this._allPoints;
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x0017CF27 File Offset: 0x0017B127
	public CustomNavigationPoint[] AllPointsWithBush
	{
		get
		{
			return this._allPointsWithBush;
		}
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x0017CF2F File Offset: 0x0017B12F
	public CustomNavigationPoint FindClosestPoint(Vector3 dataCenterPos, bool noRestrictions = false, [CanBeNull] Func<GroupPoint, bool> goodFunc = null)
	{
		return null;
	}

	// Token: 0x06000AFA RID: 2810 RVA: 0x0017CF32 File Offset: 0x0017B132
	public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy)
	{
		return null;
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0017CF35 File Offset: 0x0017B135
	public int ConnectionGroupId { get; }

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0017CF3D File Offset: 0x0017B13D
	public CustomNavigationPoint LastCustomNavigationPoint { get; }

	// Token: 0x06000AFD RID: 2813 RVA: 0x0017CF45 File Offset: 0x0017B145
	public GroupPoint GetClosest(Vector3 center, int connectionGroupId)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x0017CF4C File Offset: 0x0017B14C
	public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0017CF53 File Offset: 0x0017B153
	public GroupPoint GetClosestByClosestsVoxeles(Vector3 center)
	{
		throw new NotImplementedException();
	}

	// Token: 0x040008EB RID: 2283
	public DebugCoverSystemTester Tester;

	// Token: 0x040008EC RID: 2284
	public CustomNavigationPoint[] _coverPoints;

	// Token: 0x040008ED RID: 2285
	public CustomNavigationPoint[] _ambushPoints;

	// Token: 0x040008EE RID: 2286
	public CustomNavigationPoint[] _bushPoints;

	// Token: 0x040008EF RID: 2287
	public CustomNavigationPoint[] _allPoints;

	// Token: 0x040008F0 RID: 2288
	public CustomNavigationPoint[] _allPointsWithBush;

	// Token: 0x040008F1 RID: 2289
	[NonSerialized]
	public NavGraphContainer NavGraphContainer_0;

	// Token: 0x040008F2 RID: 2290
	[NonSerialized]
	public DebugCoverFindGraphSearchData DebugCoverFindGraphSearchData_0;

	// Token: 0x040008F3 RID: 2291
	[CompilerGenerated]
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x040008F4 RID: 2292
	[CompilerGenerated]
	[NonSerialized]
	public BotSettingsComponents BotSettingsComponents_0;

	// Token: 0x040008F5 RID: 2293
	[CompilerGenerated]
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x040008F6 RID: 2294
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040008F7 RID: 2295
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040008F8 RID: 2296
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
