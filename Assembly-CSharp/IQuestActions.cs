using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x02001266 RID: 4710
public interface IQuestActions : IBackEndSession, GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221
{
	// Token: 0x060095DA RID: 38362
	Task<List<RawQuestClass>> RequestQuestsTemplates(bool withCompleted);

	// Token: 0x060095DB RID: 38363
	Task<DailyQuestClass[]> GetDailyQuests();

	// Token: 0x060095DC RID: 38364
	Task<IResult> QuestChange(string qid);

	// Token: 0x060095DD RID: 38365
	Task<IResult> QuestAccept(string questId, bool isRepeatable);

	// Token: 0x060095DE RID: 38366
	Task<IResult> QuestComplete(string questId, bool removeExcessItems, bool isRepeatable);

	// Token: 0x060095DF RID: 38367
	Task<IResult> AchievementComplete(string qid, bool removeExcessItems);

	// Token: 0x060095E0 RID: 38368
	Task<IResult> QuestHandover(string qid, string conditionId, GClass1433[] items);

	// Token: 0x060095E1 RID: 38369
	Task<IEnumerable<GClass4061>> RequestAchievementsTemplates(bool withCompleted);

	// Token: 0x060095E2 RID: 38370
	Task<Dictionary<MongoID, float>> RequestAchievementsGlobalProgress();
}
