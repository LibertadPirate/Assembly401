using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001D7 RID: 471
[Serializable]
public class BotZoneDebugLinesGroup
{
	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0017CCC5 File Offset: 0x0017AEC5
	public string Label
	{
		get
		{
			return this._label;
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06000ABF RID: 2751 RVA: 0x0017CCCD File Offset: 0x0017AECD
	public List<BotZoneDebugLines> Lines
	{
		get
		{
			return this._lines;
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0017CCD5 File Offset: 0x0017AED5
	public BotZoneDebugLines List
	{
		get
		{
			if (this.ActiveLinesIndex >= this.Lines.Count)
			{
				return null;
			}
			return this.Lines[this.ActiveLinesIndex];
		}
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00292084 File Offset: 0x00290284
	public BotZoneDebugLinesGroup(string label)
	{
		this._label = label;
		this.Color = this.method_0();
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0029213C File Offset: 0x0029033C
	public string[] GetElementsList()
	{
		List<string> list = new List<string>();
		foreach (BotZoneDebugLines botZoneDebugLines in this._lines)
		{
			list.Add(botZoneDebugLines.Label + " (" + botZoneDebugLines.Count.ToString() + " points)");
		}
		return list.ToArray();
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0017CCFD File Offset: 0x0017AEFD
	public Color method_0()
	{
		Color result = this.Colors[BotZoneDebugLinesGroup.ColorIndex % this.Colors.Count];
		BotZoneDebugLinesGroup.ColorIndex++;
		return result;
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x0017CD27 File Offset: 0x0017AF27
	public void Reset()
	{
		BotZoneDebugLinesGroup.ColorIndex = 0;
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x002921BC File Offset: 0x002903BC
	public void AddLine(string label, Vector3 pointA, Vector3 pointB)
	{
		BotZoneDebugLinesGroup.Class124 @class = new BotZoneDebugLinesGroup.Class124();
		@class.label = label;
		BotZoneDebugLines botZoneDebugLines = this._lines.FirstOrDefault(new Func<BotZoneDebugLines, bool>(@class.method_0));
		if (botZoneDebugLines == null)
		{
			botZoneDebugLines = new BotZoneDebugLines(@class.label);
			this._lines.Add(botZoneDebugLines);
		}
		botZoneDebugLines.AddLine(pointA, pointB);
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00292214 File Offset: 0x00290414
	public void Draw()
	{
		if (this._lines != null && this._lines.Count > this.ActiveLinesIndex && this.ActiveLinesIndex >= 0)
		{
			this._lines[this.ActiveLinesIndex].Draw(this.IsDraw, this.Color, this.Offset);
		}
	}

	// Token: 0x040008D7 RID: 2263
	[SerializeField]
	public string _label;

	// Token: 0x040008D8 RID: 2264
	public bool IsDraw;

	// Token: 0x040008D9 RID: 2265
	public Color Color = Color.magenta;

	// Token: 0x040008DA RID: 2266
	public Vector3 Offset = Vector3.zero;

	// Token: 0x040008DB RID: 2267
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

	// Token: 0x040008DC RID: 2268
	[NonSerialized]
	public static int ColorIndex;

	// Token: 0x040008DD RID: 2269
	[SerializeField]
	public List<BotZoneDebugLines> _lines = new List<BotZoneDebugLines>();

	// Token: 0x040008DE RID: 2270
	public int ActiveLinesIndex;

	// Token: 0x0200222C RID: 8748
	[CompilerGenerated]
	public class Class124
	{
		// Token: 0x06010D9B RID: 69019 RVA: 0x0022F303 File Offset: 0x0022D503
		public bool method_0(BotZoneDebugLines p)
		{
			return p.Label == this.label;
		}

		// Token: 0x0400D00F RID: 53263
		public string label;
	}
}
