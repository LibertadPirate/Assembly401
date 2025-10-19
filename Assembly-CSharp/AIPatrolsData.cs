using System;
using System.Collections.Generic;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000210 RID: 528
public class AIPatrolsData : MonoBehaviour
{
	// Token: 0x06000CA6 RID: 3238 RVA: 0x00299E70 File Offset: 0x00298070
	public void Restore(AICorePointHolder coresHolder)
	{
		if (this.ContainerLootPoints == null)
		{
			this.ContainerLootPoints = new List<AILootPoint>();
		}
		foreach (AILootPoint ailootPoint in this.ContainerLootPoints)
		{
			ailootPoint.Restore(coresHolder);
		}
		if (this.SimpleLootPoints != null)
		{
			foreach (AILootPoint ailootPoint2 in this.SimpleLootPoints)
			{
				ailootPoint2.Restore(coresHolder);
			}
		}
		if (this.ExfiltrationPoints == null)
		{
			this.ExfiltrationPoints = new List<AIExfiltrationPoint>();
		}
		foreach (AIExfiltrationPoint aiexfiltrationPoint in this.ExfiltrationPoints)
		{
			aiexfiltrationPoint.Restore(coresHolder);
		}
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x00299F74 File Offset: 0x00298174
	public void RestoreLoot(GClass1404 lootData, IEnumerable<LootableContainer> containers)
	{
		for (int i = 0; i < lootData.Count; i++)
		{
			LootItemPositionClass lootItemPositionClass = lootData[i];
			if (this.SimpleLootPoints != null)
			{
				foreach (AILootPoint ailootPoint in this.SimpleLootPoints)
				{
					if (lootItemPositionClass.Id.Contains(ailootPoint.LootSpawnId))
					{
						ailootPoint.RestoreLoot(lootItemPositionClass);
						break;
					}
				}
			}
		}
		foreach (LootableContainer lootableContainer in containers)
		{
			for (int j = 0; j < this.ContainerLootPoints.Count; j++)
			{
				AILootPoint ailootPoint2 = this.ContainerLootPoints[j];
				if (lootableContainer.Id == ailootPoint2.LootableContainerId)
				{
					ailootPoint2.RestoreContainer(lootableContainer);
					break;
				}
			}
		}
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0029A080 File Offset: 0x00298280
	public void method_0()
	{
		if (this.ContainerLootPoints == null)
		{
			return;
		}
		int num = 0;
		foreach (AILootPoint ailootPoint in this.ContainerLootPoints)
		{
			ailootPoint.DrawGizmos(num);
			if (this.UseDrawIndex)
			{
				num++;
			}
		}
		foreach (AIExfiltrationPoint aiexfiltrationPoint in this.ExfiltrationPoints)
		{
			aiexfiltrationPoint.DrawGizmos();
		}
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x0017E01B File Offset: 0x0017C21B
	public void OnDrawGizmosSelected()
	{
		if (!this.DrawAlways)
		{
			this.method_0();
		}
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x0029A12C File Offset: 0x0029832C
	public void OnDrawGizmos()
	{
		if (this.DrawAlways)
		{
			this.method_0();
			foreach (AILootPointsCluster ailootPointsCluster in this.LootPointClusters)
			{
				ailootPointsCluster.DrawGizmos();
			}
		}
	}

	// Token: 0x04000B03 RID: 2819
	public List<AILootPoint> ContainerLootPoints;

	// Token: 0x04000B04 RID: 2820
	public List<AILootPoint> SimpleLootPoints;

	// Token: 0x04000B05 RID: 2821
	public List<AILootPointsCluster> LootPointClusters;

	// Token: 0x04000B06 RID: 2822
	public float LootClusterRadius = 20f;

	// Token: 0x04000B07 RID: 2823
	public int MinLootPointsInCluster = 10;

	// Token: 0x04000B08 RID: 2824
	public int MinClusterLootScore = 15;

	// Token: 0x04000B09 RID: 2825
	public List<AIExfiltrationPoint> ExfiltrationPoints;

	// Token: 0x04000B0A RID: 2826
	public bool DrawAlways;

	// Token: 0x04000B0B RID: 2827
	public bool UseDrawIndex;
}
