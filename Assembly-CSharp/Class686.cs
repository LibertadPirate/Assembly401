using System;
using UnityEngine;

// Token: 0x0200093D RID: 2365
public class Class686
{
	// Token: 0x17000B3C RID: 2876
	// (get) Token: 0x06004C93 RID: 19603 RVA: 0x001AAF73 File Offset: 0x001A9173
	// (set) Token: 0x06004C94 RID: 19604 RVA: 0x001AAF80 File Offset: 0x001A9180
	public TextAnchor TextAnchor
	{
		get
		{
			return this.Guistyle_0.alignment;
		}
		set
		{
			this.Guistyle_0.alignment = value;
		}
	}

	// Token: 0x06004C95 RID: 19605 RVA: 0x003B1EF4 File Offset: 0x003B00F4
	public Class686(Class686.XAlignment xAlig, Class686.YAlignment yAlig, Vector2 pos, Vector2 size, bool relatively = false)
	{
		this.Xalignment_0 = xAlig;
		this.Yalignment_0 = yAlig;
		this.Vector2_0 = pos;
		this.Vector2_1 = size;
		this.Bool_0 = relatively;
		GClass989.OnScreenChange += this.method_0;
		this.method_0();
		if (this.Guistyle_0 == null)
		{
			this.Guistyle_0 = new GUIStyle();
			this.Guistyle_0.alignment = TextAnchor.MiddleCenter;
			this.Guistyle_0.normal.textColor = Color.white;
		}
	}

	// Token: 0x06004C96 RID: 19606 RVA: 0x003B1F78 File Offset: 0x003B0178
	public void method_0()
	{
		Vector2 size = GClass989.Size;
		float num = this.Vector2_0.x;
		float num2 = this.Vector2_0.y;
		if (this.Bool_0)
		{
			num *= size.x;
			num2 *= size.y;
		}
		Class686.XAlignment xalignment_ = this.Xalignment_0;
		if (xalignment_ != Class686.XAlignment.Center)
		{
			if (xalignment_ == Class686.XAlignment.Right)
			{
				num = size.x - num;
			}
		}
		else
		{
			num = (size.x - this.Vector2_1.x) * 0.5f + num;
		}
		Class686.YAlignment yalignment_ = this.Yalignment_0;
		if (yalignment_ != Class686.YAlignment.Center)
		{
			if (yalignment_ == Class686.YAlignment.Bottom)
			{
				num2 = size.y - num2;
			}
		}
		else
		{
			num2 = (size.y - this.Vector2_1.y) * 0.5f + num2;
		}
		this.Rect_0 = new Rect(num, num2, this.Vector2_1.x, this.Vector2_1.y);
	}

	// Token: 0x06004C97 RID: 19607 RVA: 0x001AAF8E File Offset: 0x001A918E
	public void Draw()
	{
		GUI.Label(this.Rect_0, this.Text, this.Guistyle_0);
	}

	// Token: 0x040043DE RID: 17374
	[NonSerialized]
	public GUIStyle Guistyle_0;

	// Token: 0x040043DF RID: 17375
	[NonSerialized]
	public Class686.XAlignment Xalignment_0;

	// Token: 0x040043E0 RID: 17376
	[NonSerialized]
	public Class686.YAlignment Yalignment_0;

	// Token: 0x040043E1 RID: 17377
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040043E2 RID: 17378
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x040043E3 RID: 17379
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x040043E4 RID: 17380
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040043E5 RID: 17381
	public string Text;

	// Token: 0x020025C8 RID: 9672
	public enum XAlignment
	{
		// Token: 0x0400DDFA RID: 56826
		Left,
		// Token: 0x0400DDFB RID: 56827
		Center,
		// Token: 0x0400DDFC RID: 56828
		Right
	}

	// Token: 0x020025C9 RID: 9673
	public enum YAlignment
	{
		// Token: 0x0400DDFE RID: 56830
		Top,
		// Token: 0x0400DDFF RID: 56831
		Center,
		// Token: 0x0400DE00 RID: 56832
		Bottom
	}
}
