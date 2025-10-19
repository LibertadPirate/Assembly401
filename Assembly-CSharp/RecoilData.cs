using System;
using EFT;
using UnityEngine;

// Token: 0x02000499 RID: 1177
public class RecoilData
{
	// Token: 0x170006C6 RID: 1734
	// (get) Token: 0x060027B6 RID: 10166 RVA: 0x001911D7 File Offset: 0x0018F3D7
	public Vector3 RecoilOffset
	{
		get
		{
			return this.RecoilOffset_1;
		}
	}

	// Token: 0x060027B7 RID: 10167 RVA: 0x001911DF File Offset: 0x0018F3DF
	public RecoilData(BotOwner owner)
	{
		this.Owner = owner;
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x00311384 File Offset: 0x0030F584
	public void LosingRecoil()
	{
		if (this.RemainRecoilTime > 0f)
		{
			this.RemainRecoilTime -= Time.deltaTime;
			this.RemainRecoilTime = Mathf.Clamp(this.RemainRecoilTime, 0f, this.RemainRecoilTime);
			float d = this.RemainRecoilTime / this.LastRecoilSetTime;
			this.RecoilOffset_1 = this.LastRecoilFullOffset * d;
		}
	}

	// Token: 0x060027B9 RID: 10169 RVA: 0x001911EE File Offset: 0x0018F3EE
	public void CheckEndRecoil()
	{
		if (this.EndRecoilCheck && this.EndRecoilTime < Time.time)
		{
			this.RemainRecoilTime = 0f;
			this.RecoilOffset_1 = Vector3.zero;
		}
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x003113EC File Offset: 0x0030F5EC
	public void Recoil()
	{
		if (this.Owner.WeaponManager.IsNowAutomatic)
		{
			float num = this.Owner.Settings.FileSettings.Shoot.RECOIL_PER_METER * this.Owner.AimingManager.CurrentAiming.LastDist2Target;
			float num2 = num * this.Owner.Settings.FileSettings.Shoot.HORIZONT_RECOIL_COEF;
			float num3 = num * this.Owner.Settings.FileSettings.Shoot.MAX_RECOIL_PER_METER;
			float num4 = GClass856.Random(-num2, num2);
			float num5 = GClass856.Random(-num2, num2);
			float num6 = GClass856.Random(0f, num);
			Vector3 recoilOffset_ = new Vector3(this.RecoilOffset_1.x + num4, Mathf.Clamp(this.RecoilOffset_1.y + num6, -num3, num3), this.RecoilOffset_1.z + num5);
			this.RecoilOffset_1 = recoilOffset_;
			this.RemainRecoilTime += this.Owner.Settings.FileSettings.Shoot.RECOIL_TIME_NORMALIZE;
			this.LastRecoilFullOffset = this.RecoilOffset_1;
			this.LastRecoilSetTime = this.RemainRecoilTime;
			this.EndRecoilTime = Time.time + this.RemainRecoilTime;
		}
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x0031152C File Offset: 0x0030F72C
	public string Info()
	{
		if (this.RemainRecoilTime > 0f)
		{
			return "-";
		}
		return this.RecoilOffset_1.magnitude.ToString("0.00");
	}

	// Token: 0x04001B7F RID: 7039
	[NonSerialized]
	public float RemainRecoilTime;

	// Token: 0x04001B80 RID: 7040
	[NonSerialized]
	public float LastRecoilSetTime;

	// Token: 0x04001B81 RID: 7041
	[NonSerialized]
	public Vector3 RecoilOffset_1;

	// Token: 0x04001B82 RID: 7042
	[NonSerialized]
	public Vector3 LastRecoilFullOffset;

	// Token: 0x04001B83 RID: 7043
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04001B84 RID: 7044
	[NonSerialized]
	public float EndRecoilTime;

	// Token: 0x04001B85 RID: 7045
	[NonSerialized]
	public bool EndRecoilCheck;
}
