using System;
using EFT.InventoryLogic;

// Token: 0x020019AD RID: 6573
public class KeyTemplateClass : ItemTemplate, GInterface394
{
	// Token: 0x17002163 RID: 8547
	// (get) Token: 0x0600CA24 RID: 51748 RVA: 0x001FD751 File Offset: 0x001FB951
	public int MaximumNumberOfUsage
	{
		get
		{
			return this.MaximumNumberOfUsage;
		}
	}

	// Token: 0x17002164 RID: 8548
	// (get) Token: 0x0600CA25 RID: 51749 RVA: 0x001FD759 File Offset: 0x001FB959
	public string KeyId
	{
		get
		{
			return base._id;
		}
	}

	// Token: 0x04009E29 RID: 40489
	public int MaximumNumberOfUsage;
}
