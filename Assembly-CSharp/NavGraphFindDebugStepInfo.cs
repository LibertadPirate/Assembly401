using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200011A RID: 282
[Serializable]
public class NavGraphFindDebugStepInfo
{
	// Token: 0x0600076D RID: 1901 RVA: 0x0017A561 File Offset: 0x00178761
	public NavGraphFindDebugStepInfo(int step, float rad)
	{
		this._step = step;
		this.Rad = rad;
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x0017A58D File Offset: 0x0017878D
	public void AddUsedPath(int info)
	{
		this.usedPathId.Add(info);
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x0017A59B File Offset: 0x0017879B
	public void Add(NavGraphFindDebugPointInfo info)
	{
		this.DebugPointInfos.Add(info);
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00284850 File Offset: 0x00282A50
	public StringBuilder GetInfo()
	{
		StringBuilder stringBuilder = new StringBuilder(this._step);
		if (this.DebugPointInfos.Count == 0)
		{
			stringBuilder.AppendLine(string.Format("{0} nothing  Rad:{1}", this._step.ToString(), this.Rad));
		}
		else
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (NavGraphFindDebugPointInfo navGraphFindDebugPointInfo in this.DebugPointInfos)
			{
				stringBuilder2.Append(navGraphFindDebugPointInfo.GetInfo() + " ,");
			}
			stringBuilder.AppendLine(string.Format("{0}  Rad:{1}  {2} ", this._step.ToString(), this.Rad, stringBuilder2));
		}
		return stringBuilder;
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x00284928 File Offset: 0x00282B28
	public void DrawGizmos(NavGraphContainer container, int coverSelectId)
	{
		Vector3 up = Vector3.up * 0.1f;
		foreach (int key in this.usedPathId)
		{
			NavGraphEditorPath navGraphEditorPath;
			if (container.DcPath.TryGetValue(key, out navGraphEditorPath))
			{
				navGraphEditorPath.DrawGizmosSelected(up);
			}
		}
		foreach (NavGraphFindDebugPointInfo navGraphFindDebugPointInfo in this.DebugPointInfos)
		{
			int id = navGraphFindDebugPointInfo.Id;
			NavGraphEditorPoint navGraphEditorPoint = container.DcPoints[id];
			if (id == coverSelectId)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(navGraphEditorPoint.Position + new Vector3(0f, 5f, 0f), 0.3f);
				Gizmos.DrawWireSphere(navGraphEditorPoint.Position + new Vector3(0f, 6f, 0f), 0.3f);
				Gizmos.DrawWireSphere(navGraphEditorPoint.Position + new Vector3(0f, 7f, 0f), 0.3f);
			}
			float d = 10f;
			switch (navGraphFindDebugPointInfo.Cause)
			{
			case ENavGraphFindRemoveCause.noCover:
				Gizmos.color = Color.black;
				break;
			case ENavGraphFindRemoveCause.noHide:
				Gizmos.color = new Color(0.1f, 0.9f, 0f);
				Gizmos.DrawWireCube(navGraphEditorPoint.Position + new Vector3(0f, 2.5f), new Vector3(0.1f, 5f, 0.1f));
				Gizmos.color = Color.red;
				break;
			case ENavGraphFindRemoveCause.good:
				Gizmos.color = new Color(0.1f, 0.9f, 0f);
				Gizmos.DrawWireCube(navGraphEditorPoint.Position + new Vector3(0f, 5f), new Vector3(0.1f, 10f, 0.1f));
				break;
			case ENavGraphFindRemoveCause.place:
				Gizmos.color = Color.blue;
				break;
			case ENavGraphFindRemoveCause.coverType:
				Gizmos.color = Color.grey;
				break;
			case ENavGraphFindRemoveCause.wrongRaidus:
				Gizmos.color = Color.black;
				d = 1f;
				break;
			}
			Gizmos.DrawRay(navGraphEditorPoint.Position, Vector3.up * d);
		}
	}

	// Token: 0x040006A7 RID: 1703
	public int _step;

	// Token: 0x040006A8 RID: 1704
	public float Rad;

	// Token: 0x040006A9 RID: 1705
	public List<NavGraphFindDebugPointInfo> DebugPointInfos = new List<NavGraphFindDebugPointInfo>();

	// Token: 0x040006AA RID: 1706
	public List<int> usedPathId = new List<int>();
}
