using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001AFF RID: 6911
public class GClass3481 : GClass3475<GClass3530>
{
	// Token: 0x0600D23F RID: 53823 RVA: 0x00202A5A File Offset: 0x00200C5A
	public GClass3481(ushort id, TraderControllerClass controller, GClass3530 addToWishlistResult) : base(id, controller, addToWishlistResult)
	{
		this.MongoID_1 = addToWishlistResult.TemplateId;
		this.EwishlistGroup_0 = addToWishlistResult.GroupType;
	}

	// Token: 0x0600D240 RID: 53824 RVA: 0x00202A7D File Offset: 0x00200C7D
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D241 RID: 53825 RVA: 0x00202A8A File Offset: 0x00200C8A
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1994
		{
			Operation = this,
			TemplateId = this.MongoID_1,
			GroupType = this.EwishlistGroup_0
		};
	}

	// Token: 0x0600D242 RID: 53826 RVA: 0x00202AB0 File Offset: 0x00200CB0
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3481.AddToWishlistCommand
		{
			Items = new Dictionary<MongoID, int>
			{
				{
					this.MongoID_1,
					(int)this.EwishlistGroup_0
				}
			}
		};
	}

	// Token: 0x0400A2B7 RID: 41655
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A2B8 RID: 41656
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;

	// Token: 0x02003206 RID: 12806
	[Serializable]
	public class AddToWishlistCommand : GClass3471
	{
		// Token: 0x04010D86 RID: 68998
		[JsonProperty("Action")]
		public string Action = "AddToWishList";

		// Token: 0x04010D87 RID: 68999
		[JsonProperty("items")]
		public Dictionary<MongoID, int> Items;
	}
}
