using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000708 RID: 1800
[Serializable]
public class CoverSearchDebugPointsGroup : BotZoneDebugPointsGroup
{
	// Token: 0x1700096D RID: 2413
	// (get) Token: 0x06003B63 RID: 15203 RVA: 0x0019ED8B File Offset: 0x0019CF8B
	public float SearchRadius
	{
		get
		{
			if (this._searchRadiuses.Count <= this.ActivePointsIndex)
			{
				return 0f;
			}
			return this._searchRadiuses[this.ActivePointsIndex];
		}
	}

	// Token: 0x06003B64 RID: 15204 RVA: 0x0019EDB7 File Offset: 0x0019CFB7
	public CoverSearchDebugPointsGroup(string label) : base(label)
	{
		this._label = label;
		this.Color = base.NextColor();
	}

	// Token: 0x06003B65 RID: 15205 RVA: 0x0035E3E8 File Offset: 0x0035C5E8
	public void SetRadius(string label, float radius)
	{
		for (int i = 0; i < base.Points.Count; i++)
		{
			if (base.Points[i].Label == label)
			{
				while (this._searchRadiuses.Count <= i)
				{
					this._searchRadiuses.Add(0f);
				}
				this._searchRadiuses[i] = radius;
			}
		}
	}

	// Token: 0x06003B66 RID: 15206 RVA: 0x0035E454 File Offset: 0x0035C654
	public override void Draw()
	{
		if (this._points != null && this._points.Count > this.ActivePointsIndex && this.ActivePointsIndex >= 0)
		{
			if (this.DrawAll)
			{
				for (int i = 0; i <= this.ActivePointsIndex; i++)
				{
					this._points[i].Draw(this.IsDraw, this.Color, this.Offset, this.Radius);
				}
				return;
			}
			this._points[this.ActivePointsIndex].Draw(this.IsDraw, this.Color, this.Offset, this.Radius);
		}
	}

	// Token: 0x040030D7 RID: 12503
	[SerializeField]
	public List<float> _searchRadiuses = new List<float>();

	// Token: 0x040030D8 RID: 12504
	public float SpecialRadius = 1f;

	// Token: 0x040030D9 RID: 12505
	public bool DrawAll;
}
