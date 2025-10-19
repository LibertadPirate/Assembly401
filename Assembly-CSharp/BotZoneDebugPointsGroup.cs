using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001D9 RID: 473
[Serializable]
public class BotZoneDebugPointsGroup
{
	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06000ACC RID: 2764 RVA: 0x0017CD81 File Offset: 0x0017AF81
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0017CD89 File Offset: 0x0017AF89
	public List<BotZoneDebugPoints> Points
	{
		get
		{
			return this._points;
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0017CD91 File Offset: 0x0017AF91
	public BotZoneDebugPoints List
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

	// Token: 0x06000ACF RID: 2767 RVA: 0x002922D4 File Offset: 0x002904D4
	public BotZoneDebugPointsGroup(string label)
	{
		this._label = label;
		this.Color = this.NextColor();
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00292394 File Offset: 0x00290594
	public string[] GetElementsList()
	{
		List<string> list = new List<string>();
		foreach (BotZoneDebugPoints botZoneDebugPoints in this._points)
		{
			list.Add(botZoneDebugPoints.Label + "(" + botZoneDebugPoints.Count.ToString() + " points)");
		}
		return list.ToArray();
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0017CDB9 File Offset: 0x0017AFB9
	public Color NextColor()
	{
		Color result = this.Colors[BotZoneDebugPointsGroup.ColorIndex % this.Colors.Count];
		BotZoneDebugPointsGroup.ColorIndex++;
		return result;
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x0017CDE3 File Offset: 0x0017AFE3
	public void Reset()
	{
		BotZoneDebugPointsGroup.ColorIndex = 0;
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x00292414 File Offset: 0x00290614
	public void Add(string label, Vector3 point)
	{
		BotZoneDebugPointsGroup.Class125 @class = new BotZoneDebugPointsGroup.Class125();
		@class.label = label;
		BotZoneDebugPoints botZoneDebugPoints = this._points.FirstOrDefault(new Func<BotZoneDebugPoints, bool>(@class.method_0));
		if (botZoneDebugPoints == null)
		{
			botZoneDebugPoints = new BotZoneDebugPoints(@class.label);
			this._points.Add(botZoneDebugPoints);
		}
		botZoneDebugPoints.AddPoint(point);
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x00292468 File Offset: 0x00290668
	public virtual void Draw()
	{
		if (this._points != null && this._points.Count > this.ActivePointsIndex && this.ActivePointsIndex >= 0)
		{
			this._points[this.ActivePointsIndex].Draw(this.IsDraw, this.Color, this.Offset, this.Radius);
		}
	}

	// Token: 0x040008E2 RID: 2274
	[SerializeField]
	public string _label;

	// Token: 0x040008E3 RID: 2275
	public bool IsDraw;

	// Token: 0x040008E4 RID: 2276
	public Color Color = Color.magenta;

	// Token: 0x040008E5 RID: 2277
	public Vector3 Offset = Vector3.zero;

	// Token: 0x040008E6 RID: 2278
	public float Radius = 0.1f;

	// Token: 0x040008E7 RID: 2279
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

	// Token: 0x040008E8 RID: 2280
	[NonSerialized]
	public static int ColorIndex;

	// Token: 0x040008E9 RID: 2281
	[SerializeField]
	public List<BotZoneDebugPoints> _points = new List<BotZoneDebugPoints>();

	// Token: 0x040008EA RID: 2282
	public int ActivePointsIndex;

	// Token: 0x0200222D RID: 8749
	[CompilerGenerated]
	public class Class125
	{
		// Token: 0x06010D9D RID: 69021 RVA: 0x0022F31E File Offset: 0x0022D51E
		public bool method_0(BotZoneDebugPoints p)
		{
			return p.Label == this.label;
		}

		// Token: 0x0400D010 RID: 53264
		public string label;
	}
}
