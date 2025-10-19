using System;
using UnityEngine;

// Token: 0x02000939 RID: 2361
public class Class682
{
	// Token: 0x17000B37 RID: 2871
	// (get) Token: 0x06004C78 RID: 19576 RVA: 0x001AAD82 File Offset: 0x001A8F82
	// (set) Token: 0x06004C79 RID: 19577 RVA: 0x001AAD8A File Offset: 0x001A8F8A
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

	// Token: 0x06004C7A RID: 19578 RVA: 0x001AADA8 File Offset: 0x001A8FA8
	public Class682(Texture texture, bool horAlign = false)
	{
		this.HorAlign = horAlign;
		this.Texture_0 = texture;
		this.Rect_0 = GClass989.Rect;
		GClass989.OnScreenChange += this.method_0;
		this.method_1();
	}

	// Token: 0x06004C7B RID: 19579 RVA: 0x001AADE0 File Offset: 0x001A8FE0
	public void method_0()
	{
		this.Rect_0 = GClass989.Rect;
		this.method_1();
	}

	// Token: 0x06004C7C RID: 19580 RVA: 0x003B1C3C File Offset: 0x003AFE3C
	public void method_1()
	{
		float num = this.Rect_0.width / (float)this.Texture_0.width;
		float num2 = this.Rect_0.height / (float)this.Texture_0.height;
		if (this.HorAlign)
		{
			float num3 = num / num2;
			this.Rect_1 = new Rect((1f - num3) * 0.5f, 0f, num3, 1f);
			return;
		}
		float num4 = num2 / num;
		this.Rect_1 = new Rect(0f, (1f - num4) * 0.5f, 1f, num4);
	}

	// Token: 0x06004C7D RID: 19581 RVA: 0x001AADF3 File Offset: 0x001A8FF3
	public void Draw()
	{
		GUI.DrawTextureWithTexCoords(this.Rect_0, this.Texture_0, this.Rect_1);
	}

	// Token: 0x040043C9 RID: 17353
	[NonSerialized]
	public Material Material_0;

	// Token: 0x040043CA RID: 17354
	[NonSerialized]
	public Texture Texture_0;

	// Token: 0x040043CB RID: 17355
	[NonSerialized]
	public Rect Rect_0;

	// Token: 0x040043CC RID: 17356
	[NonSerialized]
	public Rect Rect_1;

	// Token: 0x040043CD RID: 17357
	public bool HorAlign;
}
