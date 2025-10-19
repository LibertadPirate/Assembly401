using System;
using EFT.Quests;

// Token: 0x02001EED RID: 7917
public interface GInterface487
{
	// Token: 0x0600F382 RID: 62338
	void Show<TConditional>(GClass3999<TConditional> controller, TraderControllerClass itemController, GClass1631 conditions, IConditional conditional) where TConditional : AbstractQuestClass<TConditional>;

	// Token: 0x0600F383 RID: 62339
	void CloseView();
}
