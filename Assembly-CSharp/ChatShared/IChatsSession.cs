using System;
using Comfort.Common;

namespace ChatShared
{
	// Token: 0x02000A09 RID: 2569
	[ChatRPC]
	public interface IChatsSession
	{
		// Token: 0x060053AF RID: 21423
		void Start(IChatMember member, Callback<IChatHandle, ChatInfo> callback);

		// Token: 0x060053B0 RID: 21424
		void Start(IChatMember member, string chatId, Callback<IChatHandle, ChatInfo> callback);

		// Token: 0x060053B1 RID: 21425
		void Close(Action callback);

		// Token: 0x060053B2 RID: 21426
		void Ban(string profileId, TimeSpan timeSpan, string description, Callback<DateTime> callback);

		// Token: 0x060053B3 RID: 21427
		void Unban(string profileId, string description, Callback callback);
	}
}
