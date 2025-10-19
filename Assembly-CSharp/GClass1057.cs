using System;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT;

// Token: 0x02000A12 RID: 2578
public class GClass1057 : ISerializer<GClass1056>
{
	// Token: 0x060053D9 RID: 21465 RVA: 0x003D9434 File Offset: 0x003D7634
	public GClass1056 Deserialize()
	{
		GClass1056 gclass = new GClass1056();
		gclass._id = this._id;
		gclass.Date = this.date;
		gclass.From = UpdatableChatMember.FindOrCreate(this.from, new Func<string, UpdatableChatMember>(GClass1057.Class762.class762_0.method_0));
		gclass.To = UpdatableChatMember.FindOrCreate(this.to, new Func<string, UpdatableChatMember>(GClass1057.Class762.class762_0.method_1));
		gclass.Profile = this.profile;
		return gclass;
	}

	// Token: 0x060053DA RID: 21466 RVA: 0x001B00DE File Offset: 0x001AE2DE
	public object Serialize(GClass1056 t)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04004A20 RID: 18976
	public string _id;

	// Token: 0x04004A21 RID: 18977
	public string from;

	// Token: 0x04004A22 RID: 18978
	public string to;

	// Token: 0x04004A23 RID: 18979
	public double date;

	// Token: 0x04004A24 RID: 18980
	public UpdatableChatMember profile;

	// Token: 0x02002664 RID: 9828
	[CompilerGenerated]
	[Serializable]
	public class Class762
	{
		// Token: 0x06011974 RID: 72052 RVA: 0x00237133 File Offset: 0x00235333
		public UpdatableChatMember method_0(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x06011975 RID: 72053 RVA: 0x0023713B File Offset: 0x0023533B
		public UpdatableChatMember method_1(string id)
		{
			return new UpdatableChatMember(id);
		}

		// Token: 0x0400E07C RID: 57468
		public static readonly GClass1057.Class762 class762_0 = new GClass1057.Class762();

		// Token: 0x0400E07D RID: 57469
		public static Func<string, UpdatableChatMember> func_0;

		// Token: 0x0400E07E RID: 57470
		public static Func<string, UpdatableChatMember> func_1;
	}
}
