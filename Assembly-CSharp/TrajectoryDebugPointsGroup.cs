using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200070C RID: 1804
[Serializable]
public class TrajectoryDebugPointsGroup
{
	// Token: 0x17000972 RID: 2418
	// (get) Token: 0x06003B76 RID: 15222 RVA: 0x0019EEE0 File Offset: 0x0019D0E0
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x17000973 RID: 2419
	// (get) Token: 0x06003B77 RID: 15223 RVA: 0x0019EEE8 File Offset: 0x0019D0E8
	public List<TrajectoryDebugPoints> Points
	{
		get
		{
			return this._points;
		}
	}

	// Token: 0x17000974 RID: 2420
	// (get) Token: 0x06003B78 RID: 15224 RVA: 0x0019EEF0 File Offset: 0x0019D0F0
	public TrajectoryDebugPoints List
	{
		get
		{
			if (this.ActivePointsIndex >= this._points.Count)
			{
				return null;
			}
			return this.Points[this.ActivePointsIndex];
		}
	}

	// Token: 0x17000975 RID: 2421
	// (get) Token: 0x06003B79 RID: 15225 RVA: 0x0035E748 File Offset: 0x0035C948
	public float MinTimeLimit
	{
		get
		{
			float minTime = this._points[0].MinTime;
			for (int i = 1; i < this._points.Count; i++)
			{
				if (this._points[i].MinTime < minTime)
				{
					minTime = this._points[i].MinTime;
				}
			}
			return minTime;
		}
	}

	// Token: 0x17000976 RID: 2422
	// (get) Token: 0x06003B7A RID: 15226 RVA: 0x0035E7A4 File Offset: 0x0035C9A4
	public float MaxTimeLimit
	{
		get
		{
			float num = this._points[0].MaxTime;
			for (int i = 1; i < this._points.Count; i++)
			{
				if (this._points[i].MaxTime > num)
				{
					num = this._points[i].MinTime;
				}
			}
			return num;
		}
	}

	// Token: 0x06003B7B RID: 15227 RVA: 0x0035E800 File Offset: 0x0035CA00
	public TrajectoryDebugPointsGroup(string label)
	{
		this._label = label;
		this.Color = this.NextColor();
	}

	// Token: 0x06003B7C RID: 15228 RVA: 0x0035E8C0 File Offset: 0x0035CAC0
	public string[] GetElementsList()
	{
		List<string> list = new List<string>();
		foreach (TrajectoryDebugPoints trajectoryDebugPoints in this._points)
		{
			list.Add(trajectoryDebugPoints.Label + "(" + trajectoryDebugPoints.Count.ToString() + " points)");
		}
		return list.ToArray();
	}

	// Token: 0x06003B7D RID: 15229 RVA: 0x0019EF18 File Offset: 0x0019D118
	public Color NextColor()
	{
		Color result = this.Colors[TrajectoryDebugPointsGroup.ColorIndex % this.Colors.Count];
		TrajectoryDebugPointsGroup.ColorIndex++;
		return result;
	}

	// Token: 0x06003B7E RID: 15230 RVA: 0x0019EF42 File Offset: 0x0019D142
	public void Reset()
	{
		TrajectoryDebugPointsGroup.ColorIndex = 0;
	}

	// Token: 0x06003B7F RID: 15231 RVA: 0x0035E940 File Offset: 0x0035CB40
	public virtual void Add(string label, Vector3 point, float time)
	{
		TrajectoryDebugPointsGroup.Class504 @class = new TrajectoryDebugPointsGroup.Class504();
		@class.label = label;
		TrajectoryDebugPoints trajectoryDebugPoints = this._points.FirstOrDefault(new Func<TrajectoryDebugPoints, bool>(@class.method_0));
		if (trajectoryDebugPoints == null)
		{
			trajectoryDebugPoints = new TrajectoryDebugPoints(@class.label);
			this._points.Add(trajectoryDebugPoints);
		}
		trajectoryDebugPoints.AddPoint(point, time);
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x0035E998 File Offset: 0x0035CB98
	public virtual void Draw()
	{
		if (this._points != null && this._points.Count > this.ActivePointsIndex && this.ActivePointsIndex >= 0)
		{
			this._points[this.ActivePointsIndex].Draw(this.IsDraw, this.Color, this.Offset, this.Radius, this.MinTime, this.MaxTime);
		}
	}

	// Token: 0x040030E1 RID: 12513
	[SerializeField]
	public string _label;

	// Token: 0x040030E2 RID: 12514
	public bool IsDraw;

	// Token: 0x040030E3 RID: 12515
	public Color Color = Color.magenta;

	// Token: 0x040030E4 RID: 12516
	public Vector3 Offset = Vector3.zero;

	// Token: 0x040030E5 RID: 12517
	public float Radius = 0.1f;

	// Token: 0x040030E6 RID: 12518
	[NonSerialized]
	public List<Color> Colors = new List<Color>
	{
		Color.white,
		Color.red,
		Color.green,
		Color.blue,
		Color.cyan,
		Color.yellow,
		Color.magenta,
		Color.gray,
		Color.black
	};

	// Token: 0x040030E7 RID: 12519
	[NonSerialized]
	public static int ColorIndex;

	// Token: 0x040030E8 RID: 12520
	[SerializeField]
	public List<TrajectoryDebugPoints> _points = new List<TrajectoryDebugPoints>();

	// Token: 0x040030E9 RID: 12521
	public int ActivePointsIndex;

	// Token: 0x040030EA RID: 12522
	public float MinTime;

	// Token: 0x040030EB RID: 12523
	public float MaxTime;

	// Token: 0x0200245E RID: 9310
	[CompilerGenerated]
	public class Class504
	{
		// Token: 0x060113DE RID: 70622 RVA: 0x002333EE File Offset: 0x002315EE
		public bool method_0(TrajectoryDebugPoints p)
		{
			return p.Label == this.label;
		}

		// Token: 0x0400D771 RID: 55153
		public string label;
	}
}
