using System;
using UnityEngine;

// Token: 0x02000830 RID: 2096
public class GClass938
{
	// Token: 0x17000A76 RID: 2678
	public float this[int index]
	{
		get
		{
			return this.Class589_0[index].val;
		}
		set
		{
			this.Bool_0 = true;
			this.Class589_0[index].val = value;
		}
	}

	// Token: 0x06004432 RID: 17458 RVA: 0x0037BAEC File Offset: 0x00379CEC
	public GClass938(Rect rect, float scale, params Color[] colors)
	{
		this.Rect = rect;
		this.Int_1 = (int)rect.height;
		this.Int_3 = (int)rect.width;
		this.Int_2 = (int)(rect.height / 2f);
		this.Scale = scale;
		this.Texture2D_0 = new Texture2D((int)rect.width, (int)rect.height);
		this.Texture2D_0.name = "DebugGraph";
		if (colors.Length == 0)
		{
			return;
		}
		this.Class589_0 = new GClass938.Class589[colors.Length];
		for (int i = 0; i < this.Class589_0.Length; i++)
		{
			this.Class589_0[i] = new GClass938.Class589(colors[i]);
		}
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x001A50B2 File Offset: 0x001A32B2
	public void OnGUI()
	{
		if (this.Bool_0)
		{
			this.Update();
			this.Bool_0 = false;
		}
		GUI.DrawTexture(this.Rect, this.Texture2D_0);
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x0037BBC0 File Offset: 0x00379DC0
	public int method_0(float value)
	{
		int num = (int)(value * this.Scale) + this.Int_2;
		if (num >= this.Int_1)
		{
			num = this.Int_1 - 1;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	// Token: 0x06004435 RID: 17461 RVA: 0x0037BBF8 File Offset: 0x00379DF8
	public void Update()
	{
		Color[] array = new Color[this.Int_1];
		for (int i = 0; i < this.Int_1; i++)
		{
			array[i] = this.BackGround;
		}
		if (this.DrawCenterLine)
		{
			array[this.Int_2] = this.CenterLine;
		}
		for (int j = 0; j < this.Class589_0.Length; j++)
		{
			this.Class589_0[j].Drawe(array, this);
		}
		this.Texture2D_0.SetPixels(this.Int_0, 0, 1, this.Int_1, array);
		this.Texture2D_0.Apply();
		this.Int_0++;
		if (this.Int_0 >= this.Int_3)
		{
			this.Int_0 = 0;
		}
	}

	// Token: 0x04003803 RID: 14339
	public Color BackGround = Color.white;

	// Token: 0x04003804 RID: 14340
	public Color CenterLine = Color.black;

	// Token: 0x04003805 RID: 14341
	public float Scale;

	// Token: 0x04003806 RID: 14342
	public Rect Rect;

	// Token: 0x04003807 RID: 14343
	public bool DrawCenterLine = true;

	// Token: 0x04003808 RID: 14344
	[NonSerialized]
	public Texture2D Texture2D_0;

	// Token: 0x04003809 RID: 14345
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400380A RID: 14346
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400380B RID: 14347
	[NonSerialized]
	public int Int_2;

	// Token: 0x0400380C RID: 14348
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400380D RID: 14349
	[NonSerialized]
	public GClass938.Class589[] Class589_0;

	// Token: 0x0400380E RID: 14350
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002517 RID: 9495
	public class Class589
	{
		// Token: 0x0601163F RID: 71231 RVA: 0x00234B51 File Offset: 0x00232D51
		public Class589(Color color)
		{
			this.color = color;
		}

		// Token: 0x06011640 RID: 71232 RVA: 0x0065DEB4 File Offset: 0x0065C0B4
		public void Drawe(Color[] colors, GClass938 G)
		{
			int num = G.method_0(this.val);
			int num2;
			int num3;
			if (num > this.Int_0)
			{
				num2 = this.Int_0;
				num3 = num;
			}
			else
			{
				num2 = num;
				num3 = this.Int_0;
			}
			for (int i = num2; i <= num3; i++)
			{
				colors[i] = this.color;
			}
			this.Int_0 = num;
		}

		// Token: 0x0400DAE7 RID: 56039
		public Color color;

		// Token: 0x0400DAE8 RID: 56040
		public float val;

		// Token: 0x0400DAE9 RID: 56041
		[NonSerialized]
		public int Int_0;
	}
}
