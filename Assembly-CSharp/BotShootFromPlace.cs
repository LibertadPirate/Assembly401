using System;
using EFT;
using UnityEngine;

// Token: 0x020002B3 RID: 691
public class BotShootFromPlace : GClass429
{
	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06001342 RID: 4930 RVA: 0x00182AD7 File Offset: 0x00180CD7
	// (set) Token: 0x06001343 RID: 4931 RVA: 0x00182ADF File Offset: 0x00180CDF
	public bool CanShootSit { get; set; }

	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x06001344 RID: 4932 RVA: 0x00182AE8 File Offset: 0x00180CE8
	// (set) Token: 0x06001345 RID: 4933 RVA: 0x00182AF0 File Offset: 0x00180CF0
	public bool CanShootLay { get; set; }

	// Token: 0x06001346 RID: 4934 RVA: 0x00182AF9 File Offset: 0x00180CF9
	public BotShootFromPlace(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x002B6B9C File Offset: 0x002B4D9C
	public void CheckTarget(Vector3 target)
	{
		if (this.NextPosibleCheck < Time.time)
		{
			this.NextPosibleCheck = Time.time + 2f;
			Vector3 vector = this.BotOwner_0.Position + Vector3.up * 0.6f;
			this.CanShootSit = GClass369.CanShootToTarget(new ShootPointClass(target, 1f), vector, this.BotOwner_0.LookSensor.Mask, false);
			if (this.CanShootSit)
			{
				this.CanShootSit = !this.BotOwner_0.ShootData.CheckFriendlyFire(vector, target);
			}
			this.CanShootLay = this.BotOwner_0.BotLay.CanShootPos(target, true, true);
		}
	}

	// Token: 0x04000ED5 RID: 3797
	[NonSerialized]
	public float NextPosibleCheck;
}
