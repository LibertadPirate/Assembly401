using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200070A RID: 1802
public class TrajectoryDebug : MonoBehaviour
{
	// Token: 0x1700096E RID: 2414
	// (get) Token: 0x06003B69 RID: 15209 RVA: 0x0019EDF1 File Offset: 0x0019CFF1
	public List<TrajectoryDebugPointsGroup> Points
	{
		get
		{
			return this._points;
		}
	}

	// Token: 0x06003B6A RID: 15210 RVA: 0x0019EDF9 File Offset: 0x0019CFF9
	public void Clear()
	{
		this._points.Clear();
	}

	// Token: 0x06003B6B RID: 15211 RVA: 0x0019EE06 File Offset: 0x0019D006
	public void Add(string groupName, Vector3 point, float time)
	{
		this.Add(groupName, "Default", point, time);
	}

	// Token: 0x06003B6C RID: 15212 RVA: 0x0035E608 File Offset: 0x0035C808
	public void Add(string groupName, string label, Vector3 point, float time)
	{
		TrajectoryDebug.Class503 @class = new TrajectoryDebug.Class503();
		@class.groupName = groupName;
		TrajectoryDebugPointsGroup trajectoryDebugPointsGroup = this._points.FirstOrDefault(new Func<TrajectoryDebugPointsGroup, bool>(@class.method_0));
		if (trajectoryDebugPointsGroup == null)
		{
			trajectoryDebugPointsGroup = new TrajectoryDebugPointsGroup(@class.groupName);
			this._points.Add(trajectoryDebugPointsGroup);
		}
		trajectoryDebugPointsGroup.Add(label, point, time);
	}

	// Token: 0x06003B6D RID: 15213 RVA: 0x0035E660 File Offset: 0x0035C860
	public void OnDrawGizmos()
	{
		foreach (TrajectoryDebugPointsGroup trajectoryDebugPointsGroup in this._points)
		{
			trajectoryDebugPointsGroup.Draw();
		}
	}

	// Token: 0x040030DC RID: 12508
	[SerializeField]
	private List<TrajectoryDebugPointsGroup> _points = new List<TrajectoryDebugPointsGroup>();

	// Token: 0x0200245D RID: 9309
	[CompilerGenerated]
	public class Class503
	{
		// Token: 0x060113DC RID: 70620 RVA: 0x002333D3 File Offset: 0x002315D3
		public bool method_0(TrajectoryDebugPointsGroup p)
		{
			return p.Label == this.groupName;
		}

		// Token: 0x0400D770 RID: 55152
		public string groupName;
	}
}
