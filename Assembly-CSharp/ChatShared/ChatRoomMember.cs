using System;
using EFT;
using Newtonsoft.Json;

namespace ChatShared
{
	// Token: 0x02000A14 RID: 2580
	public class ChatRoomMember
	{
		// Token: 0x04004A28 RID: 18984
		[JsonProperty("_id")]
		public string Id;

		// Token: 0x04004A29 RID: 18985
		[JsonProperty("aid")]
		public string Aid;

		// Token: 0x04004A2A RID: 18986
		public ChatRoomMember.MemberInfo Info;

		// Token: 0x02002665 RID: 9829
		public class MemberInfo
		{
			// Token: 0x0400E07F RID: 57471
			public string Nickname;

			// Token: 0x0400E080 RID: 57472
			public EChatMemberSide Side;

			// Token: 0x0400E081 RID: 57473
			public int Level;

			// Token: 0x0400E082 RID: 57474
			public int PrestigeLevel;

			// Token: 0x0400E083 RID: 57475
			public EMemberCategory MemberCategory;

			// Token: 0x0400E084 RID: 57476
			public EMemberCategory SelectedMemberCategory;

			// Token: 0x0400E085 RID: 57477
			public DateTime GlobalMuteTime;
		}
	}
}
