using System;

namespace ChatShared
{
	// Token: 0x02000A0C RID: 2572
	[ChatRPC]
	public interface IChatHandle
	{
		// Token: 0x060053BC RID: 21436
		void Send(string text);

		// Token: 0x060053BD RID: 21437
		void Replay(string text, string replayMessageId);

		// Token: 0x060053BE RID: 21438
		void Close(Action callback);
	}
}
