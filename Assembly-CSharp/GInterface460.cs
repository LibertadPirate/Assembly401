using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001C30 RID: 7216
public interface GInterface460 : GInterface461
{
	// Token: 0x170025BE RID: 9662
	// (get) Token: 0x0600DAE0 RID: 56032
	Profile Profile { get; }

	// Token: 0x170025BF RID: 9663
	// (get) Token: 0x0600DAE1 RID: 56033
	Dictionary<MongoID, Profile.TraderInfo> TradersInfo { get; }

	// Token: 0x170025C0 RID: 9664
	// (get) Token: 0x0600DAE2 RID: 56034
	IReadOnlyDictionary<MongoID, TaskConditionCounterClass> TaskConditionCounters { get; }

	// Token: 0x170025C1 RID: 9665
	// (get) Token: 0x0600DAE3 RID: 56035
	List<QuestDataClass> QuestsData { get; }

	// Token: 0x170025C2 RID: 9666
	// (get) Token: 0x0600DAE4 RID: 56036
	Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData { get; }

	// Token: 0x0600DAE5 RID: 56037
	int GetRandomValue(GClass3664 condition);

	// Token: 0x170025C3 RID: 9667
	// (get) Token: 0x0600DAE6 RID: 56038
	AbstractQuestControllerClass QuestController { get; }

	// Token: 0x170025C4 RID: 9668
	// (get) Token: 0x0600DAE7 RID: 56039
	InventoryController InventoryController { get; }

	// Token: 0x170025C5 RID: 9669
	// (get) Token: 0x0600DAE8 RID: 56040
	Profile.TraderInfo Trader { get; }

	// Token: 0x170025C6 RID: 9670
	// (get) Token: 0x0600DAE9 RID: 56041
	string SelectedQuestId { get; }

	// Token: 0x170025C7 RID: 9671
	// (get) Token: 0x0600DAEA RID: 56042
	ETraderServiceType SelectedServiceType { get; }

	// Token: 0x170025C8 RID: 9672
	// (get) Token: 0x0600DAEB RID: 56043
	string SelectedSubServiceId { get; }

	// Token: 0x0600DAEC RID: 56044
	void StartDialog(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null);
}
