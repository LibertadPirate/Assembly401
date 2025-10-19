using System;
using EFT;
using UnityEngine;

// Token: 0x02000364 RID: 868
public class GClass164 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001C72 RID: 7282 RVA: 0x00189BE0 File Offset: 0x00187DE0
	public GClass164(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C73 RID: 7283 RVA: 0x00189BEA File Offset: 0x00187DEA
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "TstSuppress", null);
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x00189BF9 File Offset: 0x00187DF9
	public override AICoreActionEndStruct EndSuppressFire()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C75 RID: 7285 RVA: 0x00189C01 File Offset: 0x00187E01
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001C76 RID: 7286 RVA: 0x00189C09 File Offset: 0x00187E09
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return base.EndAttackMoving();
	}

	// Token: 0x06001C77 RID: 7287 RVA: 0x002E6A1C File Offset: 0x002E4C1C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
		Vector3 vector = (this.BotOwner_0.Memory.GoalEnemy != null) ? this.BotOwner_0.Memory.GoalEnemy.CurrPosition : this.BotOwner_0.Position;
		data = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, data.MaxDistSqr, 0f, CoverSearchType.distToToCenter, data.Shoot2Point, null, new Vector3?(vector), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL, 999), PointsArrayType.byShootType, true, null, null, "Default");
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001C78 RID: 7288 RVA: 0x00189C11 File Offset: 0x00187E11
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001C79 RID: 7289 RVA: 0x00189C14 File Offset: 0x00187E14
	public override string Name()
	{
		return "TestLayer";
	}

	// Token: 0x04001392 RID: 5010
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001393 RID: 5011
	[NonSerialized]
	public bool Bool_5;
}
