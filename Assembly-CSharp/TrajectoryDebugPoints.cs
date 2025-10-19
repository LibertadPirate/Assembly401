using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200070B RID: 1803
[Serializable]
public class TrajectoryDebugPoints
{
	// Token: 0x1700096F RID: 2415
	// (get) Token: 0x06003B6F RID: 15215 RVA: 0x0019EE29 File Offset: 0x0019D029
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x17000970 RID: 2416
	// (get) Token: 0x06003B70 RID: 15216 RVA: 0x0019EE31 File Offset: 0x0019D031
	public float MinTime
	{
		get
		{
			if (this.Times.Count == 0)
			{
				return 0f;
			}
			return this.Times[0];
		}
	}

	// Token: 0x17000971 RID: 2417
	// (get) Token: 0x06003B71 RID: 15217 RVA: 0x0019EE52 File Offset: 0x0019D052
	public float MaxTime
	{
		get
		{
			if (this.Times.Count == 0)
			{
				return 0f;
			}
			return this.Times[this.Times.Count - 1];
		}
	}

	// Token: 0x06003B72 RID: 15218 RVA: 0x0019EE7F File Offset: 0x0019D07F
	public TrajectoryDebugPoints(string label)
	{
		this._label = label;
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x0019EEA4 File Offset: 0x0019D0A4
	public void Clear()
	{
		this.Count = 0;
		this.Points.Clear();
	}

	// Token: 0x06003B74 RID: 15220 RVA: 0x0019EEB8 File Offset: 0x0019D0B8
	public void AddPoint(Vector3 point, float time)
	{
		this.Count++;
		this.Points.Add(point);
		this.Times.Add(time);
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x0035E6B4 File Offset: 0x0035C8B4
	public void Draw(bool isDraw, Color color, Vector3 offset, float radius, float minTime, float maxTime)
	{
		if (isDraw)
		{
			Gizmos.color = color;
			Vector3? vector = null;
			for (int i = 0; i < this.Points.Count; i++)
			{
				Vector3 vector2 = this.Points[i];
				float num = this.Times[i];
				if (num >= minTime && num <= maxTime)
				{
					if (vector != null)
					{
						Gizmos.DrawLine(vector.Value + offset, vector2 + offset);
					}
					Gizmos.DrawSphere(vector2 + offset, radius);
					vector = new Vector3?(vector2);
				}
			}
		}
	}

	// Token: 0x040030DD RID: 12509
	[SerializeField]
	public string _label;

	// Token: 0x040030DE RID: 12510
	[SerializeField]
	public List<Vector3> Points = new List<Vector3>();

	// Token: 0x040030DF RID: 12511
	[SerializeField]
	public List<float> Times = new List<float>();

	// Token: 0x040030E0 RID: 12512
	public int Count;
}
