using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001D8 RID: 472
[Serializable]
public class BotZoneDebugPoints
{
	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0017CD2F File Offset: 0x0017AF2F
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0017CD37 File Offset: 0x0017AF37
	public BotZoneDebugPoints(string label)
	{
		this._label = label;
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0017CD51 File Offset: 0x0017AF51
	public void Clear()
	{
		this.Count = 0;
		this.Points.Clear();
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0017CD65 File Offset: 0x0017AF65
	public void AddPoint(Vector3 point)
	{
		this.Count++;
		this.Points.Add(point);
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00292270 File Offset: 0x00290470
	public void Draw(bool isDraw, Color color, Vector3 offset, float radius)
	{
		if (isDraw)
		{
			Gizmos.color = color;
			foreach (Vector3 a in this.Points)
			{
				Gizmos.DrawSphere(a + offset, radius);
			}
		}
	}

	// Token: 0x040008DF RID: 2271
	[SerializeField]
	public string _label;

	// Token: 0x040008E0 RID: 2272
	[SerializeField]
	public List<Vector3> Points = new List<Vector3>();

	// Token: 0x040008E1 RID: 2273
	public int Count;
}
