using System;
using EFT;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class GClass241 : GClass236
{
	// Token: 0x060009ED RID: 2541 RVA: 0x0017C1E3 File Offset: 0x0017A3E3
	public GClass241(BotOwner bot) : base(bot, 80f, 60f)
	{
		this.BotOwner_0.Memory.OnInCoverChange += this.method_18;
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0017C212 File Offset: 0x0017A412
	public void method_18(bool arg1, CustomNavigationPoint arg2)
	{
		if (arg1 && this.CustomNavigationPoint_1 != null && arg2.Id == this.CustomNavigationPoint_1.Id)
		{
			this.CustomNavigationPoint_1 = null;
			this.method_19();
		}
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0017C240 File Offset: 0x0017A440
	public override void MoverToMainTarget(CustomNavigationPoint navigationPoint)
	{
		navigationPoint = this.method_19();
		base.MoverToMainTarget(navigationPoint);
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0017C253 File Offset: 0x0017A453
	public override void LookSimple()
	{
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0028EEBC File Offset: 0x0028D0BC
	public CustomNavigationPoint method_19()
	{
		if (this.CustomNavigationPoint_1 == null || Time.time - this.Float_14 > 150f || ((this.CustomNavigationPoint_1.Position - this.BotOwner_0.Position).sqrMagnitude < 2f && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f))
		{
			Vector3 vector = new Vector3(GClass856.Random(-1f, 1f), 0f, GClass856.Random(-1f, 1f));
			vector = GClass855.NormalizeFastSelf(vector);
			Vector3 pos = this.BotOwner_0.Position + vector * 100f;
			this.CustomNavigationPoint_1 = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_20), false, 1000);
			float magnitude = (this.BotOwner_0.Position - this.CustomNavigationPoint_1.Position).magnitude;
			this.Float_14 = Time.time;
		}
		return this.CustomNavigationPoint_1;
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0028EFDC File Offset: 0x0028D1DC
	public bool method_20(GroupPoint arg)
	{
		return (this.BotOwner_0.Position - arg.Position).sqrMagnitude >= 400f;
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0017C266 File Offset: 0x0017A466
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnInCoverChange -= this.method_18;
		base.Dispose();
	}

	// Token: 0x0400083E RID: 2110
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;

	// Token: 0x0400083F RID: 2111
	[NonSerialized]
	public float Float_14;
}
