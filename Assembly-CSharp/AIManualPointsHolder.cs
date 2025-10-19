using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200020E RID: 526
public class AIManualPointsHolder : MonoBehaviour
{
	// Token: 0x06000C9A RID: 3226 RVA: 0x00299B54 File Offset: 0x00297D54
	public bool AddPoint(GroupPoint point)
	{
		AICoversData aicoversData = AICoversData.CreateOrFind(false);
		if (!aicoversData.RestoreData())
		{
			Debug.LogError("Error restore data");
			return false;
		}
		if (!AIManualPointsHolder.TryConnectPoint(point, aicoversData))
		{
			Debug.LogError("Can't connect point to net");
			return false;
		}
		this.ManualPoints.Add(point);
		AICalculationsInfo.UnSuccess(EAICalcSystem.SaveManualCovers);
		AICalculationsInfo.UnSuccess(EAICalcSystem.FindClosestPointsToVoxeles);
		return true;
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x00299BAC File Offset: 0x00297DAC
	public void OnDrawGizmos()
	{
		if (!this.AlwaysDrawGizmos)
		{
			return;
		}
		foreach (GroupPoint groupPoint in this.ManualPoints)
		{
			groupPoint.DrawGizmos(this.DrawWithEdges, this.DrawWithCore, 3f);
		}
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x00299C18 File Offset: 0x00297E18
	public void RemovePoint(GroupPoint point)
	{
		AICoversData aicoversData = AICoversData.CreateOrFind(false);
		aicoversData.RestoreData();
		if (this.ManualPoints.Remove(point))
		{
			aicoversData.RemovePoint(point);
			AICalculationsInfo.UnSuccess(EAICalcSystem.SaveManualCovers);
			AICalculationsInfo.UnSuccess(EAICalcSystem.FindClosestPointsToVoxeles);
		}
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x00299C58 File Offset: 0x00297E58
	public static bool TryConnectPoint(GroupPoint point, AICoversData data)
	{
		AIManualPointsHolder.Class145 @class = new AIManualPointsHolder.Class145();
		@class.point = point;
		List<GroupPoint> toChoose = data.Points.Where(new Func<GroupPoint, bool>(@class.method_0)).ToList<GroupPoint>();
		List<GroupPoint> closests = AICoversData.GetClosests(@class.point, 4, toChoose);
		bool result = false;
		foreach (GroupPoint p in closests)
		{
			if (AIManualPointsHolder.TryConnect(@class.point, p, data))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x00299CEC File Offset: 0x00297EEC
	public static bool TryConnect(GroupPoint p1, GroupPoint p2, AICoversData covers)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(p1.Position, p2.Position, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			float dist = navMeshPath.CalculatePathLength();
			GroupPointWay groupPointWay = new GroupPointWay(covers.GetNextPathId(), p1, dist);
			GroupPointWay groupPointWay2 = new GroupPointWay(covers.GetNextPathId(), p2, dist);
			GroupPointPath path = new GroupPointPath(dist, covers.GetNextPathId(), groupPointWay, groupPointWay2);
			covers.AddPath(path);
			p1.AddConnectedGroupPoint(groupPointWay2);
			p2.AddConnectedGroupPoint(groupPointWay);
			return true;
		}
		return false;
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x00299D68 File Offset: 0x00297F68
	public int GetMaxIdAndRecalcIds()
	{
		if (this.ManualPoints.Count == 0)
		{
			return 1;
		}
		int num = 1;
		foreach (GroupPoint groupPoint in this.ManualPoints)
		{
			groupPoint.Id = num;
			num++;
		}
		return num + 1;
	}

	// Token: 0x04000AFC RID: 2812
	[SerializeField]
	public List<GroupPoint> ManualPoints = new List<GroupPoint>();

	// Token: 0x04000AFD RID: 2813
	public bool DrawWithEdges;

	// Token: 0x04000AFE RID: 2814
	public bool DrawWithCore;

	// Token: 0x04000AFF RID: 2815
	public bool AlwaysDrawGizmos;

	// Token: 0x02002242 RID: 8770
	[CompilerGenerated]
	public class Class145
	{
		// Token: 0x06010DDF RID: 69087 RVA: 0x0022F678 File Offset: 0x0022D878
		public bool method_0(GroupPoint x)
		{
			return x.CorePointId == this.point.CorePointId;
		}

		// Token: 0x0400D049 RID: 53321
		public GroupPoint point;
	}
}
