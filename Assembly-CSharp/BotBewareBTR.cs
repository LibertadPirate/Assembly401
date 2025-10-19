using System;
using EFT;
using EFT.Vehicle;
using UnityEngine;

// Token: 0x02000248 RID: 584
public class BotBewareBTR : GClass429
{
	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0017F497 File Offset: 0x0017D697
	public BTRVehicle BTRVehicle_0
	{
		get
		{
			if (BTRControllerClass.Instance != null)
			{
				return BTRControllerClass.Instance.BtrVehicle;
			}
			return null;
		}
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0017F4AC File Offset: 0x0017D6AC
	public BotBewareBTR(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x002A123C File Offset: 0x0029F43C
	public bool ShallRunAway()
	{
		return !(this.BTRVehicle_0 == null) && this.BotOwner_0.Position.SqrDistance(this.BTRVehicle_0.transform.position) < this.BotOwner_0.Settings.FileSettings.Mind.AVOID_BTR_RADIUS_SQR;
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0017F4CB File Offset: 0x0017D6CB
	public void UpdateByNode()
	{
		this.method_0();
		this.BotOwner_0.BotRun.RunAwayGrenade(-1f);
	}

	// Token: 0x06000E5E RID: 3678 RVA: 0x002A1298 File Offset: 0x0029F498
	public void method_0()
	{
		bool flag = false;
		Vector3 position = this.BTRVehicle_0.transform.position;
		if (this.NextPossibleRunTime < Time.time | false)
		{
			CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 100f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.allWithBush, true, null, null, "Default");
			this.NextPossibleRunTime = Time.time + (flag ? 0.5f : this.DELTA_CALC_TIME);
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (customNavigationPoint == null || (customNavigationPoint.Position - position).sqrMagnitude < LocalBotSettingsProviderClass.Core.DELTA_GRENADE_BEWARE_DIST_SQRT || !customNavigationPoint.IsFreeById(this.BotOwner_0.Id))
			{
				customNavigationPoint = this.method_1();
			}
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
			this.BotOwner_0.GoToPoint(customNavigationPoint);
		}
	}

	// Token: 0x06000E5F RID: 3679 RVA: 0x002A13C4 File Offset: 0x0029F5C4
	public CustomNavigationPoint method_1()
	{
		return this.BotOwner_0.Covers.FindHidePoint(this.BotOwner_0.Position, -1f, null, false, null, false);
	}

	// Token: 0x04000C49 RID: 3145
	public Action<Grenade> OnBewareGrenade;

	// Token: 0x04000C4A RID: 3146
	[NonSerialized]
	public float EndPeriodOfIgnore;

	// Token: 0x04000C4B RID: 3147
	[NonSerialized]
	public float NextPossibleRunTime;

	// Token: 0x04000C4C RID: 3148
	[NonSerialized]
	public float DELTA_CALC_TIME = 2f;

	// Token: 0x04000C4D RID: 3149
	[NonSerialized]
	public float DeltaGoCheck = 2f;
}
