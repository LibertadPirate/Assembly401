using System;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x020015D7 RID: 5591
public class ClientPlayerPrestigeControllerClass : GClass4001
{
	// Token: 0x17001B15 RID: 6933
	// (get) Token: 0x0600B0BC RID: 45244 RVA: 0x001EDA13 File Offset: 0x001EBC13
	public override bool FromServer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17001B16 RID: 6934
	// (get) Token: 0x0600B0BD RID: 45245 RVA: 0x001EDA16 File Offset: 0x001EBC16
	public override bool CanUpgrade
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600B0BE RID: 45246 RVA: 0x001EDA19 File Offset: 0x001EBC19
	public ClientPlayerPrestigeControllerClass(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, session)
	{
		this.QuestBookClass = questBook;
		this.Init();
		this.Run();
	}

	// Token: 0x0600B0BF RID: 45247 RVA: 0x001EDA38 File Offset: 0x001EBC38
	public override QuestControllerAbstractClass<GClass3994> InitConditionsConnectorsManager()
	{
		this.Gclass4030_0 = new GClass4031(this.Profile, this.InventoryController_0, this.QuestBookClass, this.IBackEndSession);
		return this.Gclass4030_0;
	}

	// Token: 0x0600B0C0 RID: 45248 RVA: 0x00515674 File Offset: 0x00513874
	public void SetConditionValue(int conditionalId, EQuestStatus status, MongoID conditionId, double value, bool notify = true)
	{
		GClass3994 conditional = base.ConditionalBook.GetConditional(conditionalId);
		if (conditional == null)
		{
			Debug.LogError(string.Format("{0} with id ({1}) is null!", "PrestigeLevel", conditionalId));
			return;
		}
		Condition condition = conditional.GetCondition(conditionId);
		if (condition == null)
		{
			condition = conditional.GetVisibilityCondition(conditionId);
			if (condition == null)
			{
				Debug.LogError(string.Format("Condition with id ({0}) for {1} ({2}) is null.", conditionId, "PrestigeLevel", conditional.Id));
				return;
			}
		}
		if (!(condition is ConditionCompleteCondition) && !conditional.CheckVisibilityStatus(condition))
		{
			return;
		}
		this.Gclass4030_0.SetConditionCurrentValue(conditional, status, condition, value, notify);
	}

	// Token: 0x04008F26 RID: 36646
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x04008F27 RID: 36647
	[NonSerialized]
	public GClass4030<GClass3994> Gclass4030_0;
}
