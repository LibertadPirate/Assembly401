using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x020021A1 RID: 8609
public abstract class AbstractAchievementControllerClass : GClass3999<AchievementTaskClass>
{
	// Token: 0x17002C6E RID: 11374
	// (get) Token: 0x06010B8A RID: 68490 RVA: 0x0022DDF1 File Offset: 0x0022BFF1
	// (set) Token: 0x06010B8B RID: 68491 RVA: 0x0022DDF9 File Offset: 0x0022BFF9
	public GClass1638 AchievementsBook { get; set; }

	// Token: 0x06010B8C RID: 68492 RVA: 0x0022DE02 File Offset: 0x0022C002
	public AbstractAchievementControllerClass(Profile profile, InventoryController inventoryController) : base(profile, inventoryController)
	{
	}

	// Token: 0x06010B8D RID: 68493 RVA: 0x0063A19C File Offset: 0x0063839C
	public override void OnConditionalStatusChangedEvent(AchievementTaskClass achievement, bool notify)
	{
		if (achievement.IsDone())
		{
			if (this.Profile.AchievementsData.ContainsKey(achievement.Id))
			{
				return;
			}
			this.Profile.AchievementsData[achievement.Id] = EFTDateTimeClass.UtcNowUnixInt;
		}
		else if (achievement.QuestStatus == EQuestStatus.Fail)
		{
			achievement.Reset();
		}
		base.OnConditionalStatusChangedEvent(achievement, notify);
	}

	// Token: 0x06010B8E RID: 68494 RVA: 0x0063A208 File Offset: 0x00638408
	public override GClass1634<AchievementTaskClass> CreateConditionalList()
	{
		this.AchievementsBook = new GClass1638(this.Profile.Id, this.Profile.Side, this.Profile.AchievementsData, GClass3991.Instance.Data, this.Profile.TaskConditionCounters);
		return this.AchievementsBook;
	}

	// Token: 0x06010B8F RID: 68495 RVA: 0x0063A25C File Offset: 0x0063845C
	public virtual bool UnlockAchievementForced(string tpl)
	{
		AchievementTaskClass conditional = this.AchievementsBook.GetConditional(tpl);
		if (conditional != null && !conditional.IsDone())
		{
			conditional.SetStatus(EQuestStatus.Success, true, false);
			return true;
		}
		return false;
	}

	// Token: 0x0400CD0F RID: 52495
	[CompilerGenerated]
	[NonSerialized]
	public GClass1638 Gclass1638_0;
}
