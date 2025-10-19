using System;
using EFT.UI;

// Token: 0x020021A8 RID: 8616
public interface GInterface519 : GInterface489, IDisposable
{
	// Token: 0x17002C7F RID: 11391
	// (get) Token: 0x06010BC4 RID: 68548
	AchievementTaskClass Achievement { get; }

	// Token: 0x06010BC5 RID: 68549
	void Show(AchievementTaskClass model, AbstractAchievementControllerClass achievementsController, NotesTaskDescriptionShort description, IBackEndSession session);
}
