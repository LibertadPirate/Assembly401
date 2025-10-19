using System;
using EFT;
using UnityEngine;

// Token: 0x02000148 RID: 328
public class GClass193 : GClass177<GClass26>
{
	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06000896 RID: 2198 RVA: 0x0017B145 File Offset: 0x00179345
	public BotHalloweenEvent BotHalloweenEvent_0
	{
		get
		{
			return this.BotOwner_0.BotsController.EventsController.BotHalloweenEvent;
		}
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0017B15C File Offset: 0x0017935C
	public GClass193(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x002887E8 File Offset: 0x002869E8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		this.BotOwner_0.SetPose(1f);
		if (!this.BotOwner_0.WeaponManager.IsMelee && this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
		}
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2f;
			this.BotOwner_0.GetPlayer.SetAnimatorLayerWeight(17, 1);
			this.BotHalloweenEvent_0.UpdateFromBoss();
		}
	}

	// Token: 0x04000788 RID: 1928
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000789 RID: 1929
	[NonSerialized]
	public bool Bool_0;
}
