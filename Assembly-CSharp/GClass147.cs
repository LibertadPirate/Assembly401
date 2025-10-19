using System;
using EFT;
using UnityEngine;

// Token: 0x02000351 RID: 849
public class GClass147 : GClass146
{
	// Token: 0x06001B31 RID: 6961 RVA: 0x00188D4B File Offset: 0x00186F4B
	public GClass147(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x00188D55 File Offset: 0x00186F55
	public override bool ShallUseNow()
	{
		return this.Ginterface7_0 != null && this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x00188D71 File Offset: 0x00186F71
	public override string Name()
	{
		return "BossSanitarFight";
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x002DDA00 File Offset: 0x002DBC00
	public override void OnActivate()
	{
		GInterface7 ginterface = this.BotOwner_0.Boss.BossLogic as GInterface7;
		if (ginterface != null)
		{
			base.SetBossData(ginterface);
		}
		this.BotOwner_0.HealAnotherTarget.OnHealAsked += this.method_38;
		base.OnActivate();
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x00188D78 File Offset: 0x00186F78
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.Bool_12)
		{
			this.Bool_12 = false;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healAnotherTarget, "_healAsked", null);
		}
		return base.GetDecision();
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x002DDA50 File Offset: 0x002DBC50
	public override CustomNavigationPoint FindPointForFight(bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			checkCurrent = false;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		PointsArrayType arrayType = base.method_14() ? PointsArrayType.covers : PointsArrayType.both;
		float maxDistSqr = this.Bool_5 ? 256f : 900f;
		int value = this.Bool_5 ? 6 : 14;
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, shootType, maxDistSqr, 0f, CoverSearchType.closerToSelectedPoint, shootPointClass, null, new Vector3?(this.BotOwner_0.Position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, new int?(value), "Default");
		coverSearchData.UseSelfFindPoint = checkCurrent;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, checkCurrent);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.Bool_4 = true;
		return coverPointMain;
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x00188D9D File Offset: 0x00186F9D
	public void method_38(IPlayer obj)
	{
		this.Bool_12 = true;
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x00188DA6 File Offset: 0x00186FA6
	public override void Dispose()
	{
		this.BotOwner_0.HealAnotherTarget.OnHealAsked -= this.method_38;
		base.Dispose();
	}

	// Token: 0x040012BA RID: 4794
	[NonSerialized]
	public bool Bool_12;
}
