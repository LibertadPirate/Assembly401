using System;
using EFT;
using UnityEngine;

// Token: 0x02000149 RID: 329
public class GClass188 : GClass178
{
	// Token: 0x06000899 RID: 2201 RVA: 0x0017B165 File Offset: 0x00179365
	public static void DrawCross(Vector3 v, Color c)
	{
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0017B167 File Offset: 0x00179367
	public GClass188(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0028888C File Offset: 0x00286A8C
	public override void UpdateNodeByBrain(GClass27 data)
	{
		this.BotOwner_0.Mover.Stop();
		if (Time.time > this.Float_2)
		{
			this.method_2();
			this.Float_1 = 0f;
		}
		else
		{
			this.Float_1 = 1f - (this.Float_2 - Time.time) / this.Float_3;
		}
		this.Float_1 = Mathf.Clamp01(this.Float_1);
		this.Vector3_3 = Vector3.Lerp(this.Vector3_1, this.Vector3_2, this.Float_1);
		GClass188.DrawCross(this.Vector3_3, new Color(0.9f, 0.2f, 0f));
		GClass188.DrawCross(this.Vector3_1, new Color(0.1f, 0.9f, 0f));
		GClass188.DrawCross(this.Vector3_2, new Color(0.1f, 0.2f, 0.9f));
		base.UpdateNodeByBrain(data);
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0017B189 File Offset: 0x00179389
	public override Vector3? GetTarget()
	{
		return new Vector3?(this.Vector3_3);
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0028897C File Offset: 0x00286B7C
	public void method_2()
	{
		if (this.Vector3_2 == Vector3.zero)
		{
			Vector3 b = this.method_3();
			this.Vector3_1 = this.BotOwner_0.Position + b;
		}
		else
		{
			this.Vector3_1 = this.Vector3_2;
		}
		Vector3 b2 = this.method_3();
		this.Vector3_2 = this.BotOwner_0.Position + b2;
		this.Float_3 = GClass856.Random(0.3f, 0.65f);
		this.Float_2 = Time.time + this.Float_3;
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x00288A0C File Offset: 0x00286C0C
	public Vector3 method_3()
	{
		this.Int_0 *= ((GClass856.RandomInclude(0, 100) < 70) ? -1 : 1);
		this.Int_1 *= ((GClass856.RandomInclude(0, 100) < 70) ? -1 : 1);
		float x = (float)this.Int_0 * GClass856.Random(0f, this.Float_4);
		float z = (float)this.Int_1 * GClass856.Random(0f, this.Float_4);
		Vector3 result = this.BotOwner_0.LookDirection.normalized * 1.6f + new Vector3(x, 0f, z);
		result.y = GClass856.Random(0.9f, 2.1f);
		return result;
	}

	// Token: 0x0400078A RID: 1930
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400078B RID: 1931
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400078C RID: 1932
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x0400078D RID: 1933
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x0400078E RID: 1934
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400078F RID: 1935
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000790 RID: 1936
	[NonSerialized]
	public float Float_4 = 0.6f;

	// Token: 0x04000791 RID: 1937
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x04000792 RID: 1938
	[NonSerialized]
	public int Int_1 = 1;
}
