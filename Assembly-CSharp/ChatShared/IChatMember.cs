using System;

namespace ChatShared
{
	// Token: 0x02000A0B RID: 2571
	[ChatRPC]
	public interface IChatMember
	{
		// Token: 0x060053B5 RID: 21429
		void Receive(Message message);

		// Token: 0x060053B6 RID: 21430
		void ReceiveReplay(Message message, Message replayMessage);

		// Token: 0x060053B7 RID: 21431
		void Add(ChatRoomMember[] members);

		// Token: 0x060053B8 RID: 21432
		void Remove(string[] members);

		// Token: 0x060053B9 RID: 21433
		void SetBanned(string memberId, DateTime toDateTime);

		// Token: 0x060053BA RID: 21434
		void SetUnbanned(string memberId);

		// Token: 0x060053BB RID: 21435
		void Drop();
	}
}
