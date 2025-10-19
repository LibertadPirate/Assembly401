using System;
using EFT.NextObservedPlayer;

// Token: 0x02001779 RID: 6009
public interface GInterface321
{
	// Token: 0x0600BCF7 RID: 48375
	void Entry(GInterface322 from);

	// Token: 0x0600BCF8 RID: 48376
	void Exit(GInterface322 to);

	// Token: 0x0600BCF9 RID: 48377
	void FastForward();

	// Token: 0x0600BCFA RID: 48378
	void Transition(Type toOperation, GInterface322 operation);

	// Token: 0x0600BCFB RID: 48379
	void CheckAbort(CommandMessageType messageType);
}
