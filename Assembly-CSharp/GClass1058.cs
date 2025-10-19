using System;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT;

// Token: 0x02000A17 RID: 2583
public class GClass1058 : ChatRoomMember, ISerializer<UpdatableChatMember>
{
	// Token: 0x060053E0 RID: 21472 RVA: 0x001B010D File Offset: 0x001AE30D
	public UpdatableChatMember Deserialize()
	{
		UpdatableChatMember updatableChatMember = UpdatableChatMember.FindOrCreate(this.Id, new Func<string, UpdatableChatMember>(GClass1058.Class763.class763_0.method_0));
		updatableChatMember.UpdateFromChatMember(this);
		return updatableChatMember;
	}

	// Token: 0x060053E1 RID: 21473 RVA: 0x001B0140 File Offset: 0x001AE340
	public object Serialize(UpdatableChatMember t)
	{
		throw new NotImplementedException();
	}

	// Token: 0x02002666 RID: 9830
	[CompilerGenerated]
	[Serializable]
	public class Class763
	{
		// Token: 0x06011979 RID: 72057 RVA: 0x0023715F File Offset: 0x0023535F
		public UpdatableChatMember method_0(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x0400E086 RID: 57478
		public static readonly GClass1058.Class763 class763_0 = new GClass1058.Class763();

		// Token: 0x0400E087 RID: 57479
		public static Func<string, UpdatableChatMember> func_0;
	}
}
