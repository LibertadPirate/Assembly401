using System;
using UnityEngine;

// Token: 0x0200093A RID: 2362
public class Class683
{
	// Token: 0x06004C7E RID: 19582 RVA: 0x001AAE0C File Offset: 0x001A900C
	public Class683(Texture texture)
	{
		this.Texture = texture;
		this.Rect_0 = GClass989.Rect;
		GClass989.OnScreenChange += this.method_0;
	}

	// Token: 0x06004C7F RID: 19583 RVA: 0x001AAE37 File Offset: 0x001A9037
	public void method_0()
	{
		this.Rect_0 = GClass989.Rect;
	}

	// Token: 0x06004C80 RID: 19584 RVA: 0x001AAE44 File Offset: 0x001A9044
	public void Draw()
	{
		GUI.DrawTexture(this.Rect_0, this.Texture);
	}

	// Token: 0x06004C81 RID: 19585 RVA: 0x001AAE57 File Offset: 0x001A9057
	public void Draw(float alpha)
	{
		Color color = GUI.color;
		GUI.color = new Color(0f, 0f, 0f, alpha);
		GUI.DrawTexture(this.Rect_0, this.Texture);
		GUI.color = color;
	}

	// Token: 0x06004C82 RID: 19586 RVA: 0x001AAE8E File Offset: 0x001A908E
	public void DrawGL(Color color)
	{
	}

	// Token: 0x040043CE RID: 17358
	public Texture Texture;

	// Token: 0x040043CF RID: 17359
	[NonSerialized]
	public Rect Rect_0;
}
