using System;
using EFT;
using UnityEngine;

// Token: 0x02000181 RID: 385
public class GClass245 : GClass200<GClass26>
{
	// Token: 0x06000973 RID: 2419 RVA: 0x0017BC17 File Offset: 0x00179E17
	public GClass245(BotOwner bot) : base(bot)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_5), false);
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x0028C8FC File Offset: 0x0028AAFC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.Sprint(false, true);
		PatrolLootPointsData lootData = this.BotOwner_0.PatrollingData.LootData;
		AILootPoint cachedLootPoint = lootData.CachedLootPoint;
		float num = Mathf.Abs(cachedLootPoint.Position.y - this.BotOwner_0.Position.y);
		this.BotOwner_0.SetPose(1f);
		if (num < 1f && this.BotOwner_0.SqrDistHorizontal(cachedLootPoint.Position) < 3f)
		{
			this.BotOwner_0.StopMove();
			BotDeadBodyWork.LookToLoot(this.BotOwner_0, cachedLootPoint.Position);
			lootData.ComeToLootPoint();
		}
		else
		{
			lootData.ResetLootState();
			this.BotOwner_0.Steering.LookToMovingDirection();
			this.Gclass25_0.Update();
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
		lootData.UpdateLootState();
		lootData.CheckWantLeave();
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x0028C9E8 File Offset: 0x0028ABE8
	public void method_5()
	{
		this.BotOwner_0.GoToPoint(this.BotOwner_0.PatrollingData.LootData.CachedLootPoint.Position, true, -1f, false, true, true, false, false);
	}

	// Token: 0x040007FF RID: 2047
	[NonSerialized]
	public GClass25 Gclass25_0;
}
