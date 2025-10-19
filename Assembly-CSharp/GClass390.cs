using System;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000128 RID: 296
public class GClass390 : ISerializer<NavGraphFindDebug>
{
	// Token: 0x060007D4 RID: 2004 RVA: 0x00286044 File Offset: 0x00284244
	public NavGraphFindDebug Deserialize()
	{
		NavGraphFindDebug navGraphFindDebug = new NavGraphFindDebug(this._botId, this._zoneName, this._shootType);
		navGraphFindDebug.StartPoint = this._startPoint;
		navGraphFindDebug.CenterPosition = this._centerPosition;
		foreach (NavGraphFindDebugStepInfo item in this._steps)
		{
			navGraphFindDebug.StepsInfo.Add(item);
		}
		navGraphFindDebug.EndInfo = this._endInfo;
		navGraphFindDebug.ZoneName = this._zoneName;
		navGraphFindDebug.ResultWayIds = this.ResultWayIds;
		return navGraphFindDebug;
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x002860CC File Offset: 0x002842CC
	public object Serialize(NavGraphFindDebug t)
	{
		this._centerPosition = t.CenterPosition;
		this._startPoint = t.StartPoint;
		this._zoneName = t.ZoneName;
		this._endInfo = t.EndInfo;
		this._botId = t.BotId;
		this._shootType = t.ShootType;
		if (t.ResultWay != null)
		{
			this.ResultWayIds = new int[t.ResultWay.Length];
			for (int i = 0; i < t.ResultWay.Length; i++)
			{
				this.ResultWayIds[i] = t.ResultWay[i].Id;
			}
		}
		this._steps = t.StepsInfo.ToArray();
		return this;
	}

	// Token: 0x04000704 RID: 1796
	[JsonProperty("centerPosition")]
	public Vector3 _centerPosition;

	// Token: 0x04000705 RID: 1797
	[JsonProperty("startPoint")]
	public int _startPoint;

	// Token: 0x04000706 RID: 1798
	[JsonProperty("shootType")]
	public CoverShootType _shootType;

	// Token: 0x04000707 RID: 1799
	[JsonProperty("botId")]
	public int _botId;

	// Token: 0x04000708 RID: 1800
	[JsonProperty("steps")]
	public NavGraphFindDebugStepInfo[] _steps;

	// Token: 0x04000709 RID: 1801
	[JsonProperty("endInfo")]
	public string _endInfo;

	// Token: 0x0400070A RID: 1802
	[JsonProperty("zoneName")]
	public string _zoneName;

	// Token: 0x0400070B RID: 1803
	[JsonProperty("ResultWayIds")]
	public int[] ResultWayIds;
}
