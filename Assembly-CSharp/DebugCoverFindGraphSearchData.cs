using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000106 RID: 262
public class DebugCoverFindGraphSearchData : Interface0
{
	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000708 RID: 1800 RVA: 0x0017A1AB File Offset: 0x001783AB
	public List<GroupPointSearchData> Checked
	{
		get
		{
			return this.Checked_1;
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000709 RID: 1801 RVA: 0x0017A1B3 File Offset: 0x001783B3
	public Vector3 PositionStart
	{
		get
		{
			return this.Data.CenterPos;
		}
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x002833C8 File Offset: 0x002815C8
	public DebugCoverFindGraphSearchData(CoverSearchData data, NavGraphVoxelSimple voxel)
	{
		this.TimeSetted = Time.time;
		bool doLog = GClass396.Instance.IsTraceEnable();
		this.StartVoxel = voxel;
		this.Data = data;
		this.DoLog = doLog;
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0028341C File Offset: 0x0028161C
	public void AddStep(GroupPointSearchData point, GClass368<GroupPointSearchData> list)
	{
		if (!this.DoLog)
		{
			return;
		}
		List<GroupPointSearchData> list2 = new List<GroupPointSearchData>();
		foreach (GroupPointSearchData item in list.AllData())
		{
			list2.Add(item);
		}
		this.Checked_1.Add(point);
		this.PointsAtSteps.Add(list2);
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00283498 File Offset: 0x00281698
	public void TryPrintLogs(CustomNavigationPoint result)
	{
		if (!this.DoLog)
		{
			return;
		}
		string str = string.Format("data search id:{0}  role:{1} SearchType:{2} ShootTYpe:{3}  botPos:{4}   CheckShootHide:{5}", new object[]
		{
			this.Data.Bot.Id,
			this.Data.Bot.Type,
			this.Data.SearchType,
			this.Data.shootType.ToString(),
			this.Data.Bot.Position,
			this.Data.CheckShootHide
		});
		StringBuilder stringBuilder = new StringBuilder("Cover search complete:" + str);
		stringBuilder.AppendLine();
		stringBuilder.Append("CarePositions:");
		foreach (Vector3 vector in this.Data.CarePositions)
		{
			stringBuilder.Append(" " + vector.ToString("0.0") + " ");
		}
		stringBuilder.AppendLine();
		for (int i = 0; i < this.Checked_1.Count; i++)
		{
			GroupPointSearchData groupPointSearchData = this.Checked_1[i];
			List<GroupPointSearchData> list = this.PointsAtSteps[i];
			StringBuilder stringBuilder2 = new StringBuilder(string.Format(" id:{0} power:{1} ({2}) remain:", groupPointSearchData.Point.Id, groupPointSearchData.Power, groupPointSearchData.Cause.ToString()));
			foreach (GroupPointSearchData groupPointSearchData2 in list)
			{
				stringBuilder2.Append(string.Format(" {0}[{1}],", groupPointSearchData2.Point.Id, groupPointSearchData2.Power));
			}
			stringBuilder.AppendLine(stringBuilder2.ToString());
		}
		if (result != null)
		{
			stringBuilder.AppendLine(string.Format("Result:{0}", result.ParentGroupPointId));
		}
		else
		{
			stringBuilder.AppendLine("No result");
		}
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x002836F8 File Offset: 0x002818F8
	public static Color GetColorByCause(ECoverCheckCause cause)
	{
		switch (cause)
		{
		case ECoverCheckCause.CantHide:
			return Color.red;
		case ECoverCheckCause.CantShoot:
			return Color.blue;
		case ECoverCheckCause.IsSpotted:
			return Color.yellow;
		case ECoverCheckCause.Behind:
			return Color.black;
		case ECoverCheckCause.TooClose:
			return Color.magenta;
		case ECoverCheckCause.NotFree:
			return Color.cyan;
		default:
			return Color.white;
		}
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x0028374C File Offset: 0x0028194C
	public void GizmosDrawBySteps(int debugLastCoverDrawSteps)
	{
		Vector3 vector = this.Data.CenterPos + Vector3.up;
		if (this.StartVoxel != null)
		{
			this.StartVoxel.DrawGizmos(false, false, 1f, false, null);
		}
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(vector, 0.3f);
		Gizmos.DrawRay(vector, Vector3.up * 100f);
		Gizmos.color = Color.red;
		Vector3 size = new Vector3(0.1f, 5f, 0.1f);
		foreach (Vector3 center in this.Data.CarePositions)
		{
			Gizmos.DrawCube(center, size);
		}
		int num = 0;
		while (num < this.Checked_1.Count && num < debugLastCoverDrawSteps)
		{
			GroupPointSearchData groupPointSearchData = this.Checked_1[num];
			Vector3 center2 = groupPointSearchData.Point.Position + Vector3.up;
			Gizmos.color = Color.cyan;
			Gizmos.DrawSphere(center2, 0.2f);
			Gizmos.color = DebugCoverFindGraphSearchData.GetColorByCause(groupPointSearchData.Cause);
			Gizmos.DrawWireSphere(center2, 0.3f);
			num++;
		}
		int index = Mathf.Clamp(debugLastCoverDrawSteps, 0, this.Checked_1.Count - 1);
		List<GroupPointSearchData> list = this.PointsAtSteps[index];
		Gizmos.color = Color.green;
		foreach (GroupPointSearchData groupPointSearchData2 in list)
		{
			Vector3 center3 = groupPointSearchData2.Point.Position + Vector3.up;
			Gizmos.DrawWireSphere(center3, 0.2f);
			Gizmos.DrawSphere(center3, 0.1f);
		}
	}

	// Token: 0x04000640 RID: 1600
	public float TimeSetted;

	// Token: 0x04000641 RID: 1601
	[NonSerialized]
	public CoverSearchData Data;

	// Token: 0x04000642 RID: 1602
	[NonSerialized]
	public int LastStep;

	// Token: 0x04000643 RID: 1603
	[NonSerialized]
	public NavGraphVoxelSimple StartVoxel;

	// Token: 0x04000644 RID: 1604
	[NonSerialized]
	public List<GroupPointSearchData> Checked_1 = new List<GroupPointSearchData>();

	// Token: 0x04000645 RID: 1605
	[NonSerialized]
	public List<List<GroupPointSearchData>> PointsAtSteps = new List<List<GroupPointSearchData>>();

	// Token: 0x04000646 RID: 1606
	[NonSerialized]
	public bool DoLog;
}
