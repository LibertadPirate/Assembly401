using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class GClass221 : GClass200<GClass26>
{
	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000912 RID: 2322 RVA: 0x0017B75A File Offset: 0x0017995A
	public GClass597 GClass597_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass597;
		}
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0017B771 File Offset: 0x00179971
	public GClass221(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(bot);
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0028AEC8 File Offset: 0x002890C8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_6();
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null))
		{
			this.method_5();
			return;
		}
		if (this.GClass597_0.CanShootNow())
		{
			this.BotOwner_0.StopMove();
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
			return;
		}
		this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0017B786 File Offset: 0x00179986
	public void method_5()
	{
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0028AF84 File Offset: 0x00289184
	public void method_6()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		ShootPointClass shootPos = this.GClass597_0.GetShootPos();
		this.BotOwner_0.BotAttackManager.TryPointGetting(true, CoverSearchType.shoot_toCover_toBot_Distances, shootPos, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, new Action<CustomNavigationPoint>(this.method_7), new Action(this.method_8), true);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0017B7A4 File Offset: 0x001799A4
	[CompilerGenerated]
	public void method_7(CustomNavigationPoint point)
	{
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.GoToPoint(point);
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0017B7C7 File Offset: 0x001799C7
	[CompilerGenerated]
	public void method_8()
	{
		this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.BadWork);
		this.BotOwner_0.BotRequestController.DoNotAcceptRequests(this.GClass597_0);
		this.GClass597_0.Dispose();
	}

	// Token: 0x040007D2 RID: 2002
	[NonSerialized]
	public float Float_0;

	// Token: 0x040007D3 RID: 2003
	[NonSerialized]
	public GClass178 Gclass178_0;
}
