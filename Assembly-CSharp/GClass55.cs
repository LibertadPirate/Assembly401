using System;
using EFT;
using UnityEngine;

// Token: 0x020002EA RID: 746
public abstract class GClass55 : GClass50
{
	// Token: 0x0600165A RID: 5722 RVA: 0x00184C96 File Offset: 0x00182E96
	public GClass55(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x002C336C File Offset: 0x002C156C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || (this.Bool_4 && this.CustomNavigationPoint_0.Special.HasFlag(ECoverPointSpecial.forFollowers)) || this.CustomNavigationPoint_0.IsSpotted))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		if ((this.Vector3_0 - this.BotOwner_0.Position).magnitude < 50f)
		{
			data.CenterPos = this.BotOwner_0.Position;
		}
		else
		{
			data.CenterPos = this.Vector3_0;
		}
		if (this.Bool_4)
		{
			data.Special = ECoverPointSpecial.forFollowers;
		}
		data.SearchType = CoverSearchType.distToToCenter;
		CustomNavigationPoint customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		if (customNavigationPoint == null)
		{
			data.CheckShootHide = ECheckSHootHide.hide;
			data.ArrayType = PointsArrayType.covers;
			customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		}
		return customNavigationPoint;
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x00184CA0 File Offset: 0x00182EA0
	public override AICoreActionEndStruct EndRunAwayGrenade()
	{
		return base.EndRunAwayGrenade();
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x002C3464 File Offset: 0x002C1664
	public void method_15()
	{
		if (this.Float_3 < Time.time)
		{
			if (this.CustomNavigationPoint_0 != null && ((!this.CustomNavigationPoint_0.CanIShootToEnemy && this.BotOwner_0.Memory.HaveEnemy) || !this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || this.CustomNavigationPoint_0.IsSpotted))
			{
				this.CustomNavigationPoint_0 = null;
			}
			CoverSearchData data = this.method_16();
			this.Float_3 = 1f + Time.time;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
	}

	// Token: 0x0600165E RID: 5726 RVA: 0x002C350C File Offset: 0x002C170C
	public CoverSearchData method_16()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 5625f, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
		if (this.Bool_4)
		{
			coverSearchData.Special = ECoverPointSpecial.forFollowers;
		}
		return coverSearchData;
	}

	// Token: 0x04001063 RID: 4195
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001064 RID: 4196
	[NonSerialized]
	public float Float_3;
}
