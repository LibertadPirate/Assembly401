using System;
using EFT;
using UnityEngine;

// Token: 0x020003FA RID: 1018
public class GClass503 : GClass429
{
	// Token: 0x0600213C RID: 8508 RVA: 0x002FBBE4 File Offset: 0x002F9DE4
	public GClass503(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x002FBC4C File Offset: 0x002F9E4C
	public void ManualUpdate()
	{
		this.VertialUpdate();
		if (this.Float_7 > Time.time)
		{
			return;
		}
		this.Bool_0 = !this.Bool_0;
		float num = (this.Bool_0 ? this.PeriodWithOffsettCoef : this.PeriodNoOffsetCoef) * GClass856.Random(this.Float_2, this.Float_3);
		this.Float_7 = Time.time + num;
		if (this.Bool_0)
		{
			this.Int_0 = ((this.Int_0 > 0) ? -1 : 1);
			this.Float_6 = (float)this.Int_0 * GClass856.Random(this.Float_0, this.Float_1);
			this.Bool_1 = false;
		}
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x002FBCF4 File Offset: 0x002F9EF4
	public void VertialUpdate()
	{
		if (this.Bool_1)
		{
			return;
		}
		if (this.Float_6 > this.Float_5)
		{
			this.Float_5 += Time.deltaTime * this.Float_4;
			if (this.Float_6 < this.Float_5)
			{
				this.Float_6 = this.Float_5;
				this.Bool_1 = true;
				return;
			}
		}
		else
		{
			this.Float_5 -= Time.deltaTime * this.Float_4;
			if (this.Float_6 > this.Float_5)
			{
				this.Float_6 = this.Float_5;
				this.Bool_1 = true;
			}
		}
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x0018CFC7 File Offset: 0x0018B1C7
	public float GetVerAng()
	{
		if (this.BotOwner_0.GetPlayer.MovementContext.PoseLevel < 0.5f)
		{
			return 0f;
		}
		return this.Float_5;
	}

	// Token: 0x040017A5 RID: 6053
	[NonSerialized]
	public float Float_0 = 8f;

	// Token: 0x040017A6 RID: 6054
	[NonSerialized]
	public float Float_1 = 12f;

	// Token: 0x040017A7 RID: 6055
	[NonSerialized]
	public float Float_2 = 10f;

	// Token: 0x040017A8 RID: 6056
	[NonSerialized]
	public float Float_3 = 11f;

	// Token: 0x040017A9 RID: 6057
	[NonSerialized]
	public float Float_4 = 1f;

	// Token: 0x040017AA RID: 6058
	public float PeriodNoOffsetCoef = 0.1f;

	// Token: 0x040017AB RID: 6059
	public float PeriodWithOffsettCoef = 2f;

	// Token: 0x040017AC RID: 6060
	[NonSerialized]
	public float Float_5;

	// Token: 0x040017AD RID: 6061
	[NonSerialized]
	public float Float_6;

	// Token: 0x040017AE RID: 6062
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040017AF RID: 6063
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040017B0 RID: 6064
	[NonSerialized]
	public float Float_7;

	// Token: 0x040017B1 RID: 6065
	[NonSerialized]
	public int Int_0 = 1;
}
