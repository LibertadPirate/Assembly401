using System;
using Comfort.Common;
using EFT;
using EFT.Customization;
using EFT.InventoryLogic;

// Token: 0x02001C70 RID: 7280
public class GClass3674 : GClass3672
{
	// Token: 0x17002640 RID: 9792
	// (get) Token: 0x0600DC7A RID: 56442 RVA: 0x00584730 File Offset: 0x00582930
	public Item ItemBear
	{
		get
		{
			if (this.BearTemplateId == null)
			{
				return null;
			}
			Item result;
			if ((result = this.Item_0) == null)
			{
				result = (this.Item_0 = Singleton<ItemFactoryClass>.Instance.CreateItem(this.Id, this.BearTemplateId.Value, null));
			}
			return result;
		}
	}

	// Token: 0x17002641 RID: 9793
	// (get) Token: 0x0600DC7B RID: 56443 RVA: 0x00584788 File Offset: 0x00582988
	public Item ItemUsec
	{
		get
		{
			if (this.UsecTemplateId == null)
			{
				return null;
			}
			Item result;
			if ((result = this.Item_0) == null)
			{
				result = (this.Item_0 = Singleton<ItemFactoryClass>.Instance.CreateItem(this.Id, this.UsecTemplateId.Value, null));
			}
			return result;
		}
	}

	// Token: 0x17002642 RID: 9794
	// (get) Token: 0x0600DC7C RID: 56444 RVA: 0x00209D9C File Offset: 0x00207F9C
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.DogTag;
		}
	}

	// Token: 0x0600DC7D RID: 56445 RVA: 0x00209D9F File Offset: 0x00207F9F
	public Item GetItemClone(EPlayerSide side)
	{
		return ((side == EPlayerSide.Bear) ? this.ItemBear : this.ItemUsec).CloneItemWithSameId<Item>();
	}

	// Token: 0x0400A7FB RID: 43003
	public string[] ProfileVersions;

	// Token: 0x0400A7FC RID: 43004
	public MongoID? BearTemplateId;

	// Token: 0x0400A7FD RID: 43005
	public MongoID? UsecTemplateId;

	// Token: 0x0400A7FE RID: 43006
	[NonSerialized]
	public Item Item_0;
}
