using System;
using UnityEngine;

// Token: 0x0200093C RID: 2364
public class Class685
{
	// Token: 0x17000B39 RID: 2873
	// (get) Token: 0x06004C89 RID: 19593 RVA: 0x001AAEE2 File Offset: 0x001A90E2
	// (set) Token: 0x06004C8A RID: 19594 RVA: 0x001AAEEA File Offset: 0x001A90EA
	public Texture BackGround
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

	// Token: 0x17000B3A RID: 2874
	// (get) Token: 0x06004C8B RID: 19595 RVA: 0x001AAF08 File Offset: 0x001A9108
	// (set) Token: 0x06004C8C RID: 19596 RVA: 0x001AAF10 File Offset: 0x001A9110
	public Texture ForeGround
	{
		get
		{
			return this.Texture_1;
		}
		set
		{
			if (value == this.Texture_1)
			{
				return;
			}
			this.Texture_1 = value;
			this.method_1();
		}
	}

	// Token: 0x17000B3B RID: 2875
	// (get) Token: 0x06004C8D RID: 19597 RVA: 0x001AAF2E File Offset: 0x001A912E
	// (set) Token: 0x06004C8E RID: 19598 RVA: 0x003B1DAC File Offset: 0x003AFFAC
	public float Value
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (value == this.Float_0)
			{
				return;
			}
			this.Float_0 = value;
			this.Rect_3.width = this.Float_0;
			this.Rect_2.width = this.Rect_1.width * this.Float_0;
		}
	}

	// Token: 0x06004C8F RID: 19599 RVA: 0x003B1DF8 File Offset: 0x003AFFF8
	public Class685(Texture backGround, Texture foreGround, Vector2 scale)
	{
		this.Texture_0 = backGround;
		this.Texture_1 = foreGround;
		this.Rect_0 = GClass989.Rect;
		GClass989.OnScreenChange += this.method_0;
		this.Vector2_0 = scale;
		this.method_1();
		this.Rect_3 = new Rect(0f, 0f, 1f, 1f);
	}

	// Token: 0x06004C90 RID: 19600 RVA: 0x001AAF36 File Offset: 0x001A9136
	public void method_0()
	{
		this.Rect_0 = GClass989.Rect;
		this.method_1();
	}

	// Token: 0x06004C91 RID: 19601 RVA: 0x003B1E64 File Offset: 0x003B0064
	public void method_1()
	{
		this.Rect_1 = new Rect((this.Rect_0.width - (float)this.Texture_0.width * this.Vector2_0.x) * 0.5f, this.Rect_0.height - 200f, (float)this.Texture_0.width * this.Vector2_0.x, (float)this.Texture_0.height * this.Vector2_0.y);
		this.Rect_2 = this.Rect_1;
	}

	// Token: 0x06004C92 RID: 19602 RVA: 0x001AAF49 File Offset: 0x001A9149
	public void Draw()
	{
		GUI.DrawTexture(this.Rect_1, this.Texture_0);
		GUI.DrawTextureWithTexCoords(this.Rect_2, this.Texture_1, this.Rect_3);
	}

	// Token: 0x040043D6 RID: 17366
	[NonSerialized]
	public Texture Texture_0;

	// Token: 0x040043D7 RID: 17367
	[NonSerialized]
	public Texture Texture_1;

	// Token: 0x040043D8 RID: 17368
	[NonSerialized]
	public float Float_0;

	// Token: 0x040043D9 RID: 17369
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x040043DA RID: 17370
	[NonSerialized]
	public Rect Rect_1;

	// Token: 0x040043DB RID: 17371
	[NonSerialized]
	public Rect Rect_2;

	// Token: 0x040043DC RID: 17372
	[NonSerialized]
	public Rect Rect_3;

	// Token: 0x040043DD RID: 17373
	[NonSerialized]
	public Vector2 Vector2_0;
}
