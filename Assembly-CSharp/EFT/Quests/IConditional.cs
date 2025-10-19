using System;
using System.Collections.Generic;

namespace EFT.Quests
{
	// Token: 0x0200217B RID: 8571
	public interface IConditional
	{
		// Token: 0x17002C25 RID: 11301
		// (get) Token: 0x06010A6F RID: 68207
		string Id { get; }

		// Token: 0x17002C26 RID: 11302
		// (get) Token: 0x06010A70 RID: 68208
		ConditionsDict Conditions { get; }

		// Token: 0x17002C27 RID: 11303
		// (get) Token: 0x06010A71 RID: 68209
		ConditionCounterManager ConditionCountersManager { get; }

		// Token: 0x17002C28 RID: 11304
		// (get) Token: 0x06010A72 RID: 68210
		Dictionary<Condition, ConditionProgressChecker> ProgressCheckers { get; }

		// Token: 0x17002C29 RID: 11305
		// (get) Token: 0x06010A73 RID: 68211
		HashSet<MongoID> CompletedConditions { get; }

		// Token: 0x17002C2A RID: 11306
		// (get) Token: 0x06010A74 RID: 68212
		EQuestStatus QuestStatus { get; }

		// Token: 0x17002C2B RID: 11307
		// (get) Token: 0x06010A75 RID: 68213
		EQuestStatus[] CurrentStatusTransitions { get; }

		// Token: 0x17002C2C RID: 11308
		// (get) Token: 0x06010A76 RID: 68214
		ETaskPlayerSide PlayerSide { get; }

		// Token: 0x06010A77 RID: 68215
		void SetStatus(EQuestStatus status, bool notify, bool fromServer);

		// Token: 0x06010A78 RID: 68216
		void CheckForStatusChange(bool fromServer, bool canFail);

		// Token: 0x06010A79 RID: 68217
		bool CheckVisibilityStatus(Condition condition);

		// Token: 0x06010A7A RID: 68218
		void DisconnectConditions();
	}
}
