using System;
using EFT;
using UnityEngine;

// Token: 0x02000319 RID: 793
public class GClass96 : GClass95
{
	// Token: 0x06001869 RID: 6249 RVA: 0x001864D8 File Offset: 0x001846D8
	public GClass96(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x002CEF48 File Offset: 0x002CD148
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		Vector3 position = base.GClass444_0.GetPosition(this.BotOwner_0.Id);
		Vector3 vector = position - this.BotOwner_0.Position;
		if (Mathf.Abs(vector.y) < 0.5f)
		{
			vector.y = 0f;
		}
		if (vector.sqrMagnitude > 1f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "notAtPlace", new GClass30(position));
		}
		this.BotOwner_0.Steering.LookToPoint(base.GClass444_0.GetSummonCenter());
		base.GClass444_0.StartRitual();
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.summon, "atPlace", null);
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x001864E2 File Offset: 0x001846E2
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x001864EA File Offset: 0x001846EA
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x001864F2 File Offset: 0x001846F2
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x002CEFF0 File Offset: 0x002CD1F0
	public override AICoreActionEndStruct EndSummon()
	{
		if ((base.GClass444_0.GetPosition(this.BotOwner_0.Id) - this.BotOwner_0.Position).sqrMagnitude > 1f)
		{
			return new AICoreActionEndStruct("not my pos", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x001864FA File Offset: 0x001846FA
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x00186520 File Offset: 0x00184720
	public override bool ShallUseNow()
	{
		return base.GClass444_0 != null && base.GClass444_0.ShouldCast(this.BotOwner_0.Id);
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x00186542 File Offset: 0x00184742
	public override string Name()
	{
		return "PrstSummon";
	}
}
