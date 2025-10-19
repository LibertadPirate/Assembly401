using System;
using EFT.NextObservedPlayer;

// Token: 0x02001754 RID: 5972
public interface ICommandMessage : GInterface382, IDisposable
{
	// Token: 0x17001DF8 RID: 7672
	// (get) Token: 0x0600BBDC RID: 48092
	CommandMessageType Type { get; }

	// Token: 0x0600BBDD RID: 48093
	ICommandMessage CloneCommand();
}
