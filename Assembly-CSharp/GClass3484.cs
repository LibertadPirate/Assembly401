using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001B08 RID: 6920
public class GClass3484 : GClass3475<GClass3531>
{
	// Token: 0x0600D25B RID: 53851 RVA: 0x00202C47 File Offset: 0x00200E47
	public GClass3484(ushort id, TraderControllerClass controller, GClass3531 changeCategoryResult) : base(id, controller, changeCategoryResult)
	{
		this.MongoID_1 = changeCategoryResult.TemplateId;
		this.EwishlistGroup_0 = changeCategoryResult.GroupType;
	}

	// Token: 0x0600D25C RID: 53852 RVA: 0x00202C6A File Offset: 0x00200E6A
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D25D RID: 53853 RVA: 0x00202C77 File Offset: 0x00200E77
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1998
		{
			Operation = this,
			TemplateId = this.MongoID_1,
			GroupType = this.EwishlistGroup_0
		};
	}

	// Token: 0x0600D25E RID: 53854 RVA: 0x00202C9D File Offset: 0x00200E9D
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3484.ChangeWishlistGroupCommand
		{
			Item = this.MongoID_1,
			Category = (int)this.EwishlistGroup_0
		};
	}

	// Token: 0x0400A2CE RID: 41678
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A2CF RID: 41679
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;

	// Token: 0x0200320B RID: 12811
	[Serializable]
	public class ChangeWishlistGroupCommand : GClass3471
	{
		// Token: 0x04010D93 RID: 69011
		[JsonProperty("Action")]
		public string Action = "ChangeWishlistItemCategory";

		// Token: 0x04010D94 RID: 69012
		[JsonProperty("item")]
		public MongoID Item;

		// Token: 0x04010D95 RID: 69013
		[JsonProperty("category")]
		public int Category;
	}
}
