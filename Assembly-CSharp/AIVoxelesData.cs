using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000218 RID: 536
public class AIVoxelesData : MonoBehaviour
{
	// Token: 0x06000CCF RID: 3279 RVA: 0x0029AE98 File Offset: 0x00299098
	public void RestoreData(Dictionary<int, GroupPoint> data, AICoversData covers)
	{
		this.VoxelesArray = new NavGraphVoxelSimple[(int)this.MaxVoxelesValues.x, (int)this.MaxVoxelesValues.y, (int)this.MaxVoxelesValues.z];
		int num = this.VoxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AIVoxelesData.Class148.class148_0.method_0));
		int num2 = this.VoxelsList.Count(new Func<NavGraphVoxelSimple, bool>(AIVoxelesData.Class148.class148_0.method_1));
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
		{
			this.VoxelesArray[(int)navGraphVoxelSimple.IndexX, (int)navGraphVoxelSimple.IndexY, (int)navGraphVoxelSimple.IndexZ] = navGraphVoxelSimple;
			navGraphVoxelSimple.Restore(data);
		}
		if (!Application.isPlaying)
		{
			Debug.Log(string.Format("voxelesWithPoints:{0}  voxelesWithNavMesh:{1}", num, num2));
		}
		NavMeshDoorLink[] array = GClass870.FindUnityObjectsOfType<NavMeshDoorLink>();
		List<AILootPoint> containerLootPoints = covers.Patrols.ContainerLootPoints;
		List<AILootPoint> simpleLootPoints = covers.Patrols.SimpleLootPoints;
		List<AIExfiltrationPoint> exfiltrationPoints = covers.Patrols.ExfiltrationPoints;
		Dictionary<int, NavMeshDoorLink> dictionary = new Dictionary<int, NavMeshDoorLink>();
		Dictionary<int, AILootPoint> dictionary2 = new Dictionary<int, AILootPoint>();
		Dictionary<int, AIExfiltrationPoint> dictionary3 = new Dictionary<int, AIExfiltrationPoint>();
		foreach (NavMeshDoorLink navMeshDoorLink in array)
		{
			if (!dictionary.ContainsKey(navMeshDoorLink.Id))
			{
				dictionary.Add(navMeshDoorLink.Id, navMeshDoorLink);
			}
		}
		if (containerLootPoints != null)
		{
			foreach (AILootPoint ailootPoint in containerLootPoints)
			{
				if (!dictionary2.ContainsKey(ailootPoint.Id))
				{
					dictionary2.Add(ailootPoint.Id, ailootPoint);
				}
			}
		}
		if (simpleLootPoints != null)
		{
			foreach (AILootPoint ailootPoint2 in simpleLootPoints)
			{
				if (!dictionary2.ContainsKey(ailootPoint2.Id))
				{
					dictionary2.Add(ailootPoint2.Id, ailootPoint2);
				}
			}
		}
		if (exfiltrationPoints != null)
		{
			foreach (AIExfiltrationPoint aiexfiltrationPoint in exfiltrationPoints)
			{
				if (!dictionary3.ContainsKey(aiexfiltrationPoint.Id))
				{
					dictionary3.Add(aiexfiltrationPoint.Id, aiexfiltrationPoint);
				}
			}
		}
		foreach (NavGraphVoxelSimple navGraphVoxelSimple2 in this.VoxelsList)
		{
			if (navGraphVoxelSimple2.DoorLinksIds != null)
			{
				if (navGraphVoxelSimple2.ExfiltrationPoints == null)
				{
					navGraphVoxelSimple2.ExfiltrationPoints = new List<AIExfiltrationPoint>();
				}
				navGraphVoxelSimple2.DoorLinks = new List<NavMeshDoorLink>();
				foreach (int key in navGraphVoxelSimple2.DoorLinksIds)
				{
					NavMeshDoorLink item;
					if (dictionary.TryGetValue(key, out item))
					{
						navGraphVoxelSimple2.DoorLinks.Add(item);
					}
				}
				foreach (int key2 in navGraphVoxelSimple2.LootPointsIds)
				{
					AILootPoint item2;
					if (dictionary2.TryGetValue(key2, out item2))
					{
						navGraphVoxelSimple2.LootPoints.Add(item2);
					}
				}
				foreach (int key3 in navGraphVoxelSimple2.ExfiltrationPointsIds)
				{
					AIExfiltrationPoint item3;
					if (dictionary3.TryGetValue(key3, out item3))
					{
						navGraphVoxelSimple2.ExfiltrationPoints.Add(item3);
					}
				}
			}
		}
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0017E1DC File Offset: 0x0017C3DC
	public void SetMaxValues(Vector3 max)
	{
		this.MaxVoxelesValues = max;
		this.MaxX = (int)this.MaxVoxelesValues.x;
		this.MaxY = (int)this.MaxVoxelesValues.y;
		this.MaxZ = (int)this.MaxVoxelesValues.z;
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x0017E21B File Offset: 0x0017C41B
	public bool IsRestored()
	{
		return this.VoxelesArray != null && this.VoxelesArray.Length > 1;
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x0017E235 File Offset: 0x0017C435
	public void Clear()
	{
		this.VoxelsList = new List<NavGraphVoxelSimple>();
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0029B328 File Offset: 0x00299528
	public void OnDrawGizmosSelected()
	{
		if (!this.DrawVoxeles)
		{
			return;
		}
		Vector3 position = Camera.current.transform.position;
		float num = this.DistDrawVoxeles * this.DistDrawVoxeles;
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
		{
			if ((navGraphVoxelSimple.Position - position).sqrMagnitude <= num)
			{
				navGraphVoxelSimple.DrawGizmos(this.DrawClosestsPoints, this.DrawDoorLinks, 1f, false, null);
			}
		}
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0017E242 File Offset: 0x0017C442
	public void OptimizeSerialization()
	{
		this.VoxelesArray = new NavGraphVoxelSimple[0, 0, 0];
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0029B3D8 File Offset: 0x002995D8
	public void RemovePoint(GroupPoint point)
	{
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.VoxelsList)
		{
			navGraphVoxelSimple.RemovePoint(point);
		}
	}

	// Token: 0x04000B35 RID: 2869
	public NavGraphVoxelSimple[,,] VoxelesArray;

	// Token: 0x04000B36 RID: 2870
	public List<NavGraphVoxelSimple> VoxelsList;

	// Token: 0x04000B37 RID: 2871
	public Vector3 MinVoxelesValues;

	// Token: 0x04000B38 RID: 2872
	public Vector3 MaxVoxelesValues;

	// Token: 0x04000B39 RID: 2873
	public bool DrawVoxeles;

	// Token: 0x04000B3A RID: 2874
	public bool DrawClosestsPoints;

	// Token: 0x04000B3B RID: 2875
	public bool DrawDoorLinks;

	// Token: 0x04000B3C RID: 2876
	public float DistDrawVoxeles;

	// Token: 0x04000B3D RID: 2877
	public int MaxX;

	// Token: 0x04000B3E RID: 2878
	public int MaxY;

	// Token: 0x04000B3F RID: 2879
	public int MaxZ;

	// Token: 0x02002245 RID: 8773
	[CompilerGenerated]
	[Serializable]
	public class Class148
	{
		// Token: 0x06010DE6 RID: 69094 RVA: 0x0022F6E3 File Offset: 0x0022D8E3
		public bool method_0(NavGraphVoxelSimple x)
		{
			return x.HaveStartPointId;
		}

		// Token: 0x06010DE7 RID: 69095 RVA: 0x0022F6EB File Offset: 0x0022D8EB
		public bool method_1(NavGraphVoxelSimple x)
		{
			return x.HaveNavMesh;
		}

		// Token: 0x0400D04C RID: 53324
		public static readonly AIVoxelesData.Class148 class148_0 = new AIVoxelesData.Class148();

		// Token: 0x0400D04D RID: 53325
		public static Func<NavGraphVoxelSimple, bool> func_0;

		// Token: 0x0400D04E RID: 53326
		public static Func<NavGraphVoxelSimple, bool> func_1;
	}
}
