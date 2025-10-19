using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001D46 RID: 7494
public class GClass3735
{
	// Token: 0x170027A3 RID: 10147
	// (get) Token: 0x0600E583 RID: 58755 RVA: 0x00210ABE File Offset: 0x0020ECBE
	public int MaxAllowedLength
	{
		get
		{
			return this.Gstruct442_1.Length;
		}
	}

	// Token: 0x170027A4 RID: 10148
	// (get) Token: 0x0600E584 RID: 58756 RVA: 0x00210AC8 File Offset: 0x0020ECC8
	// (set) Token: 0x0600E585 RID: 58757 RVA: 0x00210AD0 File Offset: 0x0020ECD0
	public GStruct442 Current { get; set; }

	// Token: 0x0600E586 RID: 58758 RVA: 0x005A95C8 File Offset: 0x005A77C8
	public void Initialize(Vector3 zeroPosition, Vector3 zeroVelocity, float bulletMassGram, float bulletDiameterMilimeters, float ballisticCoefficient, bool isBotShot = false)
	{
		this.Int_0 = 0;
		GStruct442 gstruct = new GStruct442(0, 0f, zeroPosition, zeroVelocity);
		this.Current = gstruct;
		this.Gstruct442_0 = gstruct;
		this.Gstruct442_1 = GClass3736.Withdraw;
		this.Gstruct442_1[this.Int_0] = this.Gstruct442_0;
		this.Float_0 = bulletMassGram / 1000f;
		this.Float_2 = this.Float_0 * 2f;
		this.Float_1 = bulletDiameterMilimeters / 1000f;
		this.Float_3 = this.Float_0 * 0.0014223f / (this.Float_1 * this.Float_1 * ballisticCoefficient);
		this.Float_4 = this.Float_1 * this.Float_1 * 3.1415927f / 4f;
		this.Float_5 = 1.2f * this.Float_4;
		this.Vector3_0 = Physics.gravity;
		this.Bool_0 = isBotShot;
	}

	// Token: 0x0600E587 RID: 58759 RVA: 0x00210AD9 File Offset: 0x0020ECD9
	public GStruct442 method_0()
	{
		if (this.Bool_0)
		{
			return this.method_2();
		}
		return this.method_1();
	}

	// Token: 0x0600E588 RID: 58760 RVA: 0x005A96B0 File Offset: 0x005A78B0
	public GStruct442 method_1()
	{
		this.Int_0++;
		GStruct442 gstruct = this.Current;
		Vector3 velocity = gstruct.velocity;
		Vector3 position = gstruct.position;
		float magnitude = velocity.magnitude;
		float num = EftBulletClass.CalculateG1DragCoefficient(magnitude) * this.Float_3;
		Vector3 a = this.Vector3_0 + this.Float_5 * -num * magnitude * magnitude / this.Float_2 * velocity.normalized;
		Vector3 position2 = position + velocity * 0.01f + 5E-05f * a;
		Vector3 velocity2 = velocity + a * 0.01f;
		GStruct442[] gstruct442_ = this.Gstruct442_1;
		int int_ = this.Int_0;
		GStruct442 gstruct2 = new GStruct442(this.Int_0, gstruct.time + 0.01f, position2, velocity2);
		this.Current = gstruct2;
		gstruct442_[int_] = gstruct2;
		return this.Current;
	}

	// Token: 0x0600E589 RID: 58761 RVA: 0x005A9798 File Offset: 0x005A7998
	public GStruct442 method_2()
	{
		this.Int_0++;
		GStruct442 gstruct = this.Current;
		Vector3 velocity = gstruct.velocity;
		Vector3 position = gstruct.position;
		float magnitude = velocity.magnitude;
		float num = EftBulletClass.CalculateG1DragCoefficient(magnitude) * this.Float_3;
		Vector3 a = this.Float_5 * -num * magnitude * magnitude / this.Float_2 * velocity.normalized;
		Vector3 position2 = position + velocity * 0.01f + 5E-05f * a;
		Vector3 velocity2 = velocity + a * 0.01f;
		GStruct442[] gstruct442_ = this.Gstruct442_1;
		int int_ = this.Int_0;
		GStruct442 gstruct2 = new GStruct442(this.Int_0, gstruct.time + 0.01f, position2, velocity2);
		this.Current = gstruct2;
		gstruct442_[int_] = gstruct2;
		return this.Current;
	}

	// Token: 0x170027A5 RID: 10149
	public GStruct442 this[int index]
	{
		get
		{
			GStruct442 result = this.Current;
			if (index < this.Int_0)
			{
				result = this.Gstruct442_1[index];
			}
			else if (this.Int_0 < index)
			{
				while (this.Int_0 < index)
				{
					result = this.method_0();
				}
			}
			return result;
		}
	}

	// Token: 0x0600E58B RID: 58763 RVA: 0x00210AF0 File Offset: 0x0020ECF0
	public void Reset()
	{
		this.Current = this.Gstruct442_0;
		this.Int_0 = -1;
	}

	// Token: 0x0600E58C RID: 58764 RVA: 0x00210B05 File Offset: 0x0020ED05
	public void ClearClass()
	{
		GClass3736.Return(this.Gstruct442_1);
		this.Gstruct442_1 = null;
	}

	// Token: 0x0400AD98 RID: 44440
	[NonSerialized]
	public GStruct442 Gstruct442_0;

	// Token: 0x0400AD99 RID: 44441
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400AD9A RID: 44442
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400AD9B RID: 44443
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400AD9C RID: 44444
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400AD9D RID: 44445
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400AD9E RID: 44446
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400AD9F RID: 44447
	[NonSerialized]
	public float Float_5;

	// Token: 0x0400ADA0 RID: 44448
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400ADA1 RID: 44449
	[NonSerialized]
	public GStruct442[] Gstruct442_1;

	// Token: 0x0400ADA2 RID: 44450
	[CompilerGenerated]
	[NonSerialized]
	public GStruct442 Gstruct442_2;

	// Token: 0x0400ADA3 RID: 44451
	[NonSerialized]
	public bool Bool_0;
}
