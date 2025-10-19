using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000127 RID: 295
[Serializable]
public class NavGraphFindDebug
{
	// Token: 0x060007CB RID: 1995 RVA: 0x00285D24 File Offset: 0x00283F24
	public NavGraphFindDebug(int botId, string zoneName, CoverShootType shootType)
	{
		this.ZoneName = zoneName;
		this.ShootType = shootType;
		this.BotId = botId;
		this.Cur = new NavGraphFindDebugStepInfo(this.Step, 0f);
		this.StepsInfo.Add(this.Cur);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00285D90 File Offset: 0x00283F90
	public void Step(float rad, int step)
	{
		if (!this.CollectedSteps.Contains(step))
		{
			this.CollectedSteps.Add(step);
			this.Step = step;
			this.Cur = new NavGraphFindDebugStepInfo(this.Step, rad);
			this.StepsInfo.Add(this.Cur);
		}
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00285DE4 File Offset: 0x00283FE4
	public void AddInfo(int id, ENavGraphFindRemoveCause cause)
	{
		NavGraphFindDebugPointInfo info = new NavGraphFindDebugPointInfo
		{
			Cause = cause,
			Id = id
		};
		this.Cur.Add(info);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00285E18 File Offset: 0x00284018
	public void PrintLogs()
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format("debug find zone:{0} cover BotId:{1}  shootType:{2}\n", this.ZoneName, this.BotId, this.ShootType.ToString()));
		stringBuilder.AppendLine(string.Format("StartPoint:{0} CenterPosition:{1}", this.StartPoint, this.CenterPosition));
		foreach (NavGraphFindDebugStepInfo navGraphFindDebugStepInfo in this.StepsInfo)
		{
			stringBuilder.Append(navGraphFindDebugStepInfo.GetInfo());
		}
		if (!this.EndInfo.IsNullOrEmpty<char>())
		{
			stringBuilder.AppendLine(this.EndInfo);
		}
		if (this.ResultWay != null)
		{
			stringBuilder.AppendLine("way:[");
			foreach (NavGraphEditorPoint navGraphEditorPoint in this.ResultWay)
			{
				stringBuilder.Append(string.Format(" {0}", navGraphEditorPoint.Id));
			}
			stringBuilder.Append("]");
		}
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00285F44 File Offset: 0x00284144
	public void DrawGizmos(int stepConstrain, float radiusConstrain, NavGraphContainer container, int coverSelectId)
	{
		foreach (NavGraphFindDebugStepInfo navGraphFindDebugStepInfo in this.StepsInfo)
		{
			if (navGraphFindDebugStepInfo._step > stepConstrain)
			{
				return;
			}
			if (navGraphFindDebugStepInfo.Rad > radiusConstrain)
			{
				return;
			}
			navGraphFindDebugStepInfo.DrawGizmos(container, coverSelectId);
		}
		if (this.ResultWay != null)
		{
			IPositionPoint[] resultWay = this.ResultWay;
			GClass420.DrawWayGizmos(resultWay, 900);
		}
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x0017A7D7 File Offset: 0x001789D7
	public void BadSearch(string whileEnd)
	{
		this.EndInfo = whileEnd;
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x0017A7E0 File Offset: 0x001789E0
	public void AddResult(NavGraphEditorPoint[] way)
	{
		this.ResultWay = way;
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x00285FCC File Offset: 0x002841CC
	public bool TryRefreshIdsToPoints(out NavGraphContainer container)
	{
		container = NavGraphContainer.CreateOfFind();
		List<NavGraphEditorPoint> list = new List<NavGraphEditorPoint>();
		container.RefreshData();
		foreach (int num in this.ResultWayIds)
		{
			NavGraphEditorPoint item;
			if (!container.DcPoints.TryGetValue(num, out item))
			{
				Debug.LogError(string.Format("can't find point with id:{0}", num));
				return false;
			}
			list.Add(item);
		}
		this.ResultWay = list.ToArray();
		return true;
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0017A7E9 File Offset: 0x001789E9
	public void AddPath(int nextWayPathId)
	{
		this.Cur.AddUsedPath(nextWayPathId);
	}

	// Token: 0x040006F8 RID: 1784
	public Vector3 CenterPosition;

	// Token: 0x040006F9 RID: 1785
	public int StartPoint = -1;

	// Token: 0x040006FA RID: 1786
	public CoverShootType ShootType;

	// Token: 0x040006FB RID: 1787
	public int BotId;

	// Token: 0x040006FC RID: 1788
	public List<NavGraphFindDebugStepInfo> StepsInfo = new List<NavGraphFindDebugStepInfo>();

	// Token: 0x040006FD RID: 1789
	public string EndInfo;

	// Token: 0x040006FE RID: 1790
	public string ZoneName;

	// Token: 0x040006FF RID: 1791
	public NavGraphEditorPoint[] ResultWay;

	// Token: 0x04000700 RID: 1792
	public int[] ResultWayIds;

	// Token: 0x04000701 RID: 1793
	[NonSerialized]
	public int Step;

	// Token: 0x04000702 RID: 1794
	[NonSerialized]
	public HashSet<int> CollectedSteps = new HashSet<int>();

	// Token: 0x04000703 RID: 1795
	[NonSerialized]
	public NavGraphFindDebugStepInfo Cur;
}
