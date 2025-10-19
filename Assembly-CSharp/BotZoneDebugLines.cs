using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001D6 RID: 470
[Serializable]
public class BotZoneDebugLines
{
	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0017CC51 File Offset: 0x0017AE51
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0017CC59 File Offset: 0x0017AE59
	public BotZoneDebugLines(string label)
	{
		this._label = label;
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0017CC7E File Offset: 0x0017AE7E
	public void Clear()
	{
		this.Count = 0;
		this.lineA.Clear();
		this.lineB.Clear();
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0017CC9D File Offset: 0x0017AE9D
	public void AddLine(Vector3 a, Vector3 b)
	{
		this.Count++;
		this.lineA.Add(a);
		this.lineB.Add(b);
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0029202C File Offset: 0x0029022C
	public void Draw(bool isDraw, Color color, Vector3 offset)
	{
		if (isDraw)
		{
			Gizmos.color = color;
			for (int i = 0; i < this.lineA.Count; i++)
			{
				Gizmos.DrawLine(this.lineA[i] + offset, this.lineB[i] + offset);
			}
		}
	}

	// Token: 0x040008D3 RID: 2259
	[SerializeField]
	public string _label;

	// Token: 0x040008D4 RID: 2260
	[SerializeField]
	public List<Vector3> lineA = new List<Vector3>();

	// Token: 0x040008D5 RID: 2261
	[SerializeField]
	public List<Vector3> lineB = new List<Vector3>();

	// Token: 0x040008D6 RID: 2262
	public int Count;
}
