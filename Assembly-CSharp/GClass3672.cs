using System;
using EFT;
using EFT.Customization;
using EFT.InventoryLogic;

// Token: 0x02001C6E RID: 7278
public abstract class GClass3672
{
	// Token: 0x1700263C RID: 9788
	// (get) Token: 0x0600DC74 RID: 56436
	public abstract ECustomizationItemCategory Category { get; }

	// Token: 0x1700263D RID: 9789
	// (get) Token: 0x0600DC75 RID: 56437 RVA: 0x00209D5B File Offset: 0x00207F5B
	public string NameLocalizationKey
	{
		get
		{
			return string.Format("{0} Name", this.Id);
		}
	}

	// Token: 0x1700263E RID: 9790
	// (get) Token: 0x0600DC76 RID: 56438 RVA: 0x00209D72 File Offset: 0x00207F72
	public string DescriptionLocalizationKey
	{
		get
		{
			return string.Format("{0} Description", this.Id);
		}
	}

	// Token: 0x0600DC77 RID: 56439 RVA: 0x00209D89 File Offset: 0x00207F89
	public GClass3672()
	{
	}

	// Token: 0x0400A7F6 RID: 42998
	public MongoID Id;

	// Token: 0x0400A7F7 RID: 42999
	public string Name;

	// Token: 0x0400A7F8 RID: 43000
	public string Parent;

	// Token: 0x0400A7F9 RID: 43001
	public EPlayerSide[] Side;

	// Token: 0x0400A7FA RID: 43002
	public NodeType _type;
}
