using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x0200138A RID: 5002
public class GClass2414 : GInterface241
{
	// Token: 0x06009FF9 RID: 40953
	[DllImport("user32.dll")]
	public static extern bool SetCursorPos(int X, int Y);

	// Token: 0x06009FFA RID: 40954
	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out GClass2414.GStruct295 pos);

	// Token: 0x06009FFB RID: 40955 RVA: 0x004E0C18 File Offset: 0x004DEE18
	public static GClass2414 GetUpdater(int axisIndex)
	{
		GClass2414 gclass;
		if (!GClass2414.Dictionary_0.TryGetValue(axisIndex, out gclass))
		{
			gclass = new GClass2414(axisIndex);
			GClass2414.Dictionary_0.Add(axisIndex, gclass);
		}
		return gclass;
	}

	// Token: 0x06009FFC RID: 40956 RVA: 0x004E0C48 File Offset: 0x004DEE48
	public void Update()
	{
		if (GClass3746.IsLockedState(GClass2414.CursorLockMode_0))
		{
			Cursor.lockState = CursorLockMode.None;
			GClass2414.CursorLockMode_0 = Cursor.lockState;
		}
		float num = Input.mousePosition[this.Int_0];
		float num2 = num - this.Float_0;
		if (num2 > Mathf.Epsilon)
		{
			this.Float_1 = 1f;
		}
		else if (num2 < -Mathf.Epsilon)
		{
			this.Float_1 = -1f;
		}
		else
		{
			this.Float_1 = 0f;
		}
		this.Float_0 = num;
		if (!GClass3746.IsLockedState(GClass2414.CursorLockMode_1))
		{
			return;
		}
		if (Time.frameCount % 20 == 0)
		{
			Vector2 vector = new Vector2((float)Screen.width, (float)Screen.height);
			if (this.Float_0 <= 10f || vector[this.Int_0] - this.Float_0 <= 10f)
			{
				float deltaValue = vector[this.Int_0] / 2f - this.Float_0;
				this.method_0(deltaValue);
			}
		}
	}

	// Token: 0x06009FFD RID: 40957 RVA: 0x001E2661 File Offset: 0x001E0861
	public float GetValue()
	{
		return this.Float_1;
	}

	// Token: 0x06009FFE RID: 40958 RVA: 0x004E0D44 File Offset: 0x004DEF44
	public void method_0(float deltaValue)
	{
		GClass2414.GStruct295 gstruct;
		GClass2414.GetCursorPos(out gstruct);
		Vector2 vector = new Vector2((float)gstruct.X, (float)gstruct.Y);
		vector[this.Int_0] = vector[this.Int_0] + (float)((this.Int_0 == 0) ? 1 : -1) * deltaValue;
		GClass2414.SetCursorPos((int)vector.x, (int)vector.y);
		this.Float_0 += deltaValue;
	}

	// Token: 0x06009FFF RID: 40959 RVA: 0x001E2669 File Offset: 0x001E0869
	public static void smethod_0()
	{
		GClass2414.CursorLockMode_0 = Cursor.lockState;
		GClass2414.CursorLockMode_1 = GClass2414.CursorLockMode_0;
	}

	// Token: 0x0600A000 RID: 40960 RVA: 0x001E267F File Offset: 0x001E087F
	public GClass2414(int axisIndex)
	{
		this.Int_0 = axisIndex;
		GClass3746.LockModeChanged += GClass2414.smethod_0;
	}

	// Token: 0x040082C2 RID: 33474
	[NonSerialized]
	public static Dictionary<int, GClass2414> Dictionary_0 = new Dictionary<int, GClass2414>();

	// Token: 0x040082C3 RID: 33475
	[NonSerialized]
	public static CursorLockMode CursorLockMode_0;

	// Token: 0x040082C4 RID: 33476
	[NonSerialized]
	public static CursorLockMode CursorLockMode_1;

	// Token: 0x040082C5 RID: 33477
	[NonSerialized]
	public int Int_0;

	// Token: 0x040082C6 RID: 33478
	[NonSerialized]
	public float Float_0;

	// Token: 0x040082C7 RID: 33479
	[NonSerialized]
	public float Float_1;

	// Token: 0x02002D27 RID: 11559
	public struct GStruct295
	{
		// Token: 0x060132CD RID: 78541 RVA: 0x0024831C File Offset: 0x0024651C
		public GStruct295(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x0400FCA2 RID: 64674
		public int X;

		// Token: 0x0400FCA3 RID: 64675
		public int Y;
	}
}
