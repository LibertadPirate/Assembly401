using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001B1F RID: 6943
public class GClass3494 : GClass3475<GClass3533>
{
	// Token: 0x0600D2DD RID: 53981 RVA: 0x00203560 File Offset: 0x00201760
	public GClass3494(ushort id, TraderControllerClass controller, GClass3533 removeFromWishlistResult) : base(id, controller, removeFromWishlistResult)
	{
		this.MongoID_1 = removeFromWishlistResult.TemplateId;
		this.EwishlistGroup_0 = removeFromWishlistResult.GroupType;
	}

	// Token: 0x0600D2DE RID: 53982 RVA: 0x00203583 File Offset: 0x00201783
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D2DF RID: 53983 RVA: 0x00203590 File Offset: 0x00201790
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass2000
		{
			Operation = this,
			TemplateId = this.MongoID_1,
			GroupType = this.EwishlistGroup_0
		};
	}

	// Token: 0x0600D2E0 RID: 53984 RVA: 0x0056D72C File Offset: 0x0056B92C
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3494.RemoveFromWishlistOperationCommand
		{
			Items = new MongoID[]
			{
				this.MongoID_1
			}
		};
	}

	// Token: 0x0400A30E RID: 41742
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A30F RID: 41743
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;

	// Token: 0x02003219 RID: 12825
	[Serializable]
	public class RemoveFromWishlistOperationCommand : GClass3471
	{
		// Token: 0x04010DC1 RID: 69057
		[JsonProperty("Action")]
		public string Action = "RemoveFromWishList";

		// Token: 0x04010DC2 RID: 69058
		[JsonProperty("items")]
		public MongoID[] Items;
	}
}
