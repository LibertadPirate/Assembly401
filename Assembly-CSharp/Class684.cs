using System;
using UnityEngine;

// Token: 0x0200093B RID: 2363
public class Class684
{
	// Token: 0x17000B38 RID: 2872
	// (get) Token: 0x06004C83 RID: 19587 RVA: 0x001AAE90 File Offset: 0x001A9090
	// (set) Token: 0x06004C84 RID: 19588 RVA: 0x001AAE98 File Offset: 0x001A9098
	public Texture Texture
	{
		get
		{
			return this.Texture_0;
		}
		set
		{
			if (value == this.Texture_0)
			{
				return;
			}
			this.Texture_0 = value;
			this.method_1();
		}
	}

	// Token: 0x06004C85 RID: 19589 RVA: 0x003B1CD4 File Offset: 0x003AFED4
	public Class684(Texture texture, float scale, bool horTile = false, bool verTile = false)
	{
		this.HorTile = horTile;
		this.VerTile = verTile;
		this.Float_0 = scale;
		this.Texture_0 = texture;
		this.Rect_0 = GClass989.Rect;
		GClass989.OnScreenChange += this.method_0;
		this.method_1();
	}

	// Token: 0x06004C86 RID: 19590 RVA: 0x001AAEB6 File Offset: 0x001A90B6
	public void method_0()
	{
		this.Rect_0 = GClass989.Rect;
		this.method_1();
	}

	// Token: 0x06004C87 RID: 19591 RVA: 0x003B1D28 File Offset: 0x003AFF28
	public void method_1()
	{
		float height = this.VerTile ? (this.Rect_0.height / ((float)this.Texture_0.height * this.Float_0)) : 1f;
		float width = this.HorTile ? (this.Rect_0.width / ((float)this.Texture_0.width * this.Float_0)) : 1f;
		this.Rect_1 = new Rect(0f, 0f, width, height);
	}

	// Token: 0x06004C88 RID: 19592 RVA: 0x001AAEC9 File Offset: 0x001A90C9
	public void Draw()
	{
		GUI.DrawTextureWithTexCoords(this.Rect_0, this.Texture_0, this.Rect_1);
	}

	// Token: 0x040043D0 RID: 17360
	[NonSerialized]
	public Texture Texture_0;

	// Token: 0x040043D1 RID: 17361
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x040043D2 RID: 17362
	[NonSerialized]
	public Rect Rect_1;

	// Token: 0x040043D3 RID: 17363
	[NonSerialized]
	public float Float_0;

	// Token: 0x040043D4 RID: 17364
	public bool HorTile;

	// Token: 0x040043D5 RID: 17365
	public bool VerTile;
}
