using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class BotZoneDebug : MonoBehaviourSingleton<BotZoneDebug>
{
	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0017CBEC File Offset: 0x0017ADEC
	public List<BotZoneDebugPointsGroup> Points
	{
		get
		{
			return this._points;
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0017CBF4 File Offset: 0x0017ADF4
	public List<BotZoneDebugLinesGroup> Lines
	{
		get
		{
			return this._lines;
		}
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0017CBFC File Offset: 0x0017ADFC
	public void Clear()
	{
		this._points.Clear();
		this._lines.Clear();
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x0017CC14 File Offset: 0x0017AE14
	public void Add(string groupName, Vector3 point)
	{
		this.Add(groupName, "Default", point);
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x00291E80 File Offset: 0x00290080
	public void Add(string groupName, string label, Vector3 point)
	{
		BotZoneDebug.Class123 @class = new BotZoneDebug.Class123();
		@class.groupName = groupName;
		BotZoneDebugPointsGroup botZoneDebugPointsGroup = this._points.FirstOrDefault(new Func<BotZoneDebugPointsGroup, bool>(@class.method_0));
		if (botZoneDebugPointsGroup == null)
		{
			botZoneDebugPointsGroup = new BotZoneDebugPointsGroup(@class.groupName);
			this._points.Add(botZoneDebugPointsGroup);
		}
		botZoneDebugPointsGroup.Add(label, point);
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x0017CC23 File Offset: 0x0017AE23
	public void AddLine(string groupName, Vector3 pointA, Vector3 pointB)
	{
		this.AddLine(groupName, "Default", pointA, pointB);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00291ED8 File Offset: 0x002900D8
	public void AddLine(string groupName, string label, Vector3 pointA, Vector3 pointB)
	{
		BotZoneDebug.Class122 @class = new BotZoneDebug.Class122();
		@class.groupName = groupName;
		BotZoneDebugLinesGroup botZoneDebugLinesGroup = this._lines.FirstOrDefault(new Func<BotZoneDebugLinesGroup, bool>(@class.method_0));
		if (botZoneDebugLinesGroup == null)
		{
			botZoneDebugLinesGroup = new BotZoneDebugLinesGroup(@class.groupName);
			this._lines.Add(botZoneDebugLinesGroup);
		}
		botZoneDebugLinesGroup.AddLine(label, pointA, pointB);
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x00291F30 File Offset: 0x00290130
	public void OnDrawGizmos()
	{
		foreach (BotZoneDebugPointsGroup botZoneDebugPointsGroup in this._points)
		{
			botZoneDebugPointsGroup.Draw();
		}
		foreach (BotZoneDebugLinesGroup botZoneDebugLinesGroup in this._lines)
		{
			botZoneDebugLinesGroup.Draw();
		}
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00291FC4 File Offset: 0x002901C4
	public void DrawPoints(List<Vector3> points, Color color, float delta)
	{
		Gizmos.color = color;
		foreach (Vector3 a in points)
		{
			Gizmos.DrawSphere(a + Vector3.up * delta, 0.1f);
		}
	}

	// Token: 0x040008D1 RID: 2257
	[SerializeField]
	private List<BotZoneDebugPointsGroup> _points = new List<BotZoneDebugPointsGroup>();

	// Token: 0x040008D2 RID: 2258
	[SerializeField]
	private List<BotZoneDebugLinesGroup> _lines = new List<BotZoneDebugLinesGroup>();

	// Token: 0x0200222A RID: 8746
	[CompilerGenerated]
	public class Class122
	{
		// Token: 0x06010D97 RID: 69015 RVA: 0x0022F2CD File Offset: 0x0022D4CD
		public bool method_0(BotZoneDebugLinesGroup p)
		{
			return p.Label == this.groupName;
		}

		// Token: 0x0400D00D RID: 53261
		public string groupName;
	}

	// Token: 0x0200222B RID: 8747
	[CompilerGenerated]
	public class Class123
	{
		// Token: 0x06010D99 RID: 69017 RVA: 0x0022F2E8 File Offset: 0x0022D4E8
		public bool method_0(BotZoneDebugPointsGroup p)
		{
			return p.Label == this.groupName;
		}

		// Token: 0x0400D00E RID: 53262
		public string groupName;
	}
}
