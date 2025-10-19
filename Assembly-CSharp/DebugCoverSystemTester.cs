using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020001DC RID: 476
public class DebugCoverSystemTester : MonoBehaviour
{
	// Token: 0x06000B04 RID: 2820 RVA: 0x002925B4 File Offset: 0x002907B4
	public HashSet<Vector3> CarePositions()
	{
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		foreach (Transform transform in this.CarePos)
		{
			hashSet.Add(transform.position);
		}
		return hashSet;
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x0017CF6A File Offset: 0x0017B16A
	public EnemyInfo GetGoalEnemy()
	{
		return null;
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x0017CF6D File Offset: 0x0017B16D
	public void DoFind()
	{
		Debug.LogError("TODO");
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x00292618 File Offset: 0x00290818
	public void PrintLastInfo()
	{
		NavGraphFindDebug navGraphFindDebug;
		if (this.dictionary_0.TryGetValue(this.SearchToDraw, out navGraphFindDebug))
		{
			navGraphFindDebug.PrintLogs();
		}
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x0017CF79 File Offset: 0x0017B179
	public void method_0(CustomNavigationPoint point, NavGraphFindDebug debug, ESearchCoverEngine coverengine)
	{
		if (this.dictionary_0.ContainsKey(coverengine))
		{
			this.dictionary_0[coverengine] = debug;
			return;
		}
		this.dictionary_0.Add(coverengine, debug);
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x00292640 File Offset: 0x00290840
	public void method_1()
	{
		foreach (NavGraphVoxelAffectorTester navGraphVoxelAffectorTester in UnityEngine.Object.FindObjectsOfType<NavGraphVoxelAffectorTester>())
		{
			navGraphVoxelAffectorTester.Refresh();
			navGraphVoxelAffectorTester.UpdateTest();
		}
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x0017CFA4 File Offset: 0x0017B1A4
	public void method_2()
	{
		if (!this.DrawLast)
		{
		}
	}

	// Token: 0x06000B0B RID: 2827 RVA: 0x0017CFAE File Offset: 0x0017B1AE
	public void OnDrawGizmos()
	{
		this.method_2();
		Gizmos.color = Color.white;
		Gizmos.DrawSphere(base.transform.position, 0.4f);
	}

	// Token: 0x04000900 RID: 2304
	public float MaxShootDist = 100f;

	// Token: 0x04000901 RID: 2305
	public WildSpawnType WildSpawnType = WildSpawnType.assault;

	// Token: 0x04000902 RID: 2306
	public List<Transform> CarePos;

	// Token: 0x04000903 RID: 2307
	public Transform ShotPos;

	// Token: 0x04000904 RID: 2308
	public bool DrawLast;

	// Token: 0x04000905 RID: 2309
	public ESearchCoverEngine SearchToDraw;

	// Token: 0x04000906 RID: 2310
	public bool UseLineCastToCover;

	// Token: 0x04000907 RID: 2311
	public bool RefreshWayBlockerTester;

	// Token: 0x04000908 RID: 2312
	public int StepConstrain;

	// Token: 0x04000909 RID: 2313
	public float RadiusConstrain;

	// Token: 0x0400090A RID: 2314
	public CoverShootType ShootType = CoverShootType.hide;

	// Token: 0x0400090B RID: 2315
	private GClass404 gclass404_0;

	// Token: 0x0400090C RID: 2316
	private readonly Dictionary<ESearchCoverEngine, NavGraphFindDebug> dictionary_0 = new Dictionary<ESearchCoverEngine, NavGraphFindDebug>();
}
