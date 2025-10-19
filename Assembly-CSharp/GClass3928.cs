using System;
using System.Runtime.CompilerServices;

// Token: 0x02001FE9 RID: 8169
public class GClass3928
{
	// Token: 0x17002A2B RID: 10795
	// (get) Token: 0x0600FCC5 RID: 64709 RVA: 0x00222C07 File Offset: 0x00220E07
	// (set) Token: 0x0600FCC6 RID: 64710 RVA: 0x00222C0F File Offset: 0x00220E0F
	public string Id { get; set; }

	// Token: 0x17002A2C RID: 10796
	// (get) Token: 0x0600FCC7 RID: 64711 RVA: 0x00222C18 File Offset: 0x00220E18
	public string OwnerAccountId
	{
		get
		{
			BindableStateClass<GroupPlayerViewModelClass> owner = this.Owner;
			if (owner == null)
			{
				return null;
			}
			GroupPlayerViewModelClass value = owner.Value;
			if (value == null)
			{
				return null;
			}
			return value.AccountId;
		}
	}

	// Token: 0x0600FCC8 RID: 64712 RVA: 0x00222C36 File Offset: 0x00220E36
	public GClass3928(GroupPlayerViewModelClass owner)
	{
		this.Id = owner.AccountId;
		this.Owner.Value = null;
	}

	// Token: 0x0600FCC9 RID: 64713 RVA: 0x00222C61 File Offset: 0x00220E61
	public void UpdateOwner(GroupPlayerViewModelClass owner)
	{
		this.Owner.Value = owner;
		this.Id = owner.AccountId;
	}

	// Token: 0x0600FCCA RID: 64714 RVA: 0x00222C7B File Offset: 0x00220E7B
	public void RemoveOwner()
	{
		this.Owner.Value = null;
	}

	// Token: 0x0400C206 RID: 49670
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400C207 RID: 49671
	public readonly BindableStateClass<GroupPlayerViewModelClass> Owner = new BindableStateClass<GroupPlayerViewModelClass>();
}
