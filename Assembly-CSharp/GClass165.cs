using System;
using EFT;
using UnityEngine;

// Token: 0x02000365 RID: 869
public class GClass165 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001C7A RID: 7290 RVA: 0x00189C1B File Offset: 0x00187E1B
	public GClass165(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x00189C25 File Offset: 0x00187E25
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "HoldPos", null);
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x00189C33 File Offset: 0x00187E33
	public override AICoreActionEndStruct EndSuppressFire()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C7D RID: 7293 RVA: 0x00189C3B File Offset: 0x00187E3B
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001C7E RID: 7294 RVA: 0x00189C43 File Offset: 0x00187E43
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return base.EndAttackMoving();
	}

	// Token: 0x06001C7F RID: 7295 RVA: 0x002E6B7C File Offset: 0x002E4D7C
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

	// Token: 0x06001C80 RID: 7296 RVA: 0x00189C4B File Offset: 0x00187E4B
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001C81 RID: 7297 RVA: 0x00189C4E File Offset: 0x00187E4E
	public override string Name()
	{
		return "TestLayer";
	}

	// Token: 0x04001394 RID: 5012
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001395 RID: 5013
	[NonSerialized]
	public bool Bool_5;
}
