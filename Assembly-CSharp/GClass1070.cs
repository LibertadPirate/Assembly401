using System;
using ChatShared;
using Diz.Binding;

// Token: 0x02000A22 RID: 2594
public class GClass1070 : IUpdatable<GClass1070>
{
	// Token: 0x0600541C RID: 21532 RVA: 0x001B043B File Offset: 0x001AE63B
	public GClass1070()
	{
	}

	// Token: 0x0600541D RID: 21533 RVA: 0x003DA654 File Offset: 0x003D8854
	public GClass1070(GClass1056 invitation, bool input)
	{
		this._id = invitation._id;
		this.From = invitation.From;
		this.To = invitation.To;
		this.Date = invitation.Date;
		this.Profile = invitation.Profile;
		this.InputInvitation = input;
	}

	// Token: 0x0600541E RID: 21534 RVA: 0x001B0443 File Offset: 0x001AE643
	public bool Compare(GClass1070 other)
	{
		return this._id == other._id;
	}

	// Token: 0x0600541F RID: 21535 RVA: 0x001B0456 File Offset: 0x001AE656
	public void UpdateFromAnotherItem(GClass1070 other)
	{
		this.From = other.From;
		this.To = other.To;
		this.Date = other.Date;
		this.Profile = other.Profile;
		this.InputInvitation = other.InputInvitation;
	}

	// Token: 0x04004A91 RID: 19089
	public string _id;

	// Token: 0x04004A92 RID: 19090
	public UpdatableChatMember From;

	// Token: 0x04004A93 RID: 19091
	public UpdatableChatMember To;

	// Token: 0x04004A94 RID: 19092
	public double Date;

	// Token: 0x04004A95 RID: 19093
	public UpdatableChatMember Profile;

	// Token: 0x04004A96 RID: 19094
	public bool InputInvitation;
}
