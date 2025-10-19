using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B34 RID: 6964
public class GClass3504 : GClass3475<GClass3432>
{
	// Token: 0x0600D36D RID: 54125 RVA: 0x0056E7DC File Offset: 0x0056C9DC
	public GClass3504(ushort id, InventoryController controller, GClass3432 simulatedResult, bool removeFromHands = true) : base(id, controller, simulatedResult)
	{
		this.InventoryController_0 = controller;
		this.Item_0 = simulatedResult.Item;
		this.ItemAddress_0 = this.Item_0.Parent;
		this.EboundItem_0 = simulatedResult.Index;
		this.Bool_0 = removeFromHands;
	}

	// Token: 0x0600D36E RID: 54126 RVA: 0x0056E82C File Offset: 0x0056CA2C
	public override Task<IResult> ExecuteInternal()
	{
		GClass3504.Struct922 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3504_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3504.Struct922>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D36F RID: 54127 RVA: 0x00203D1C File Offset: 0x00201F1C
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1988
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			Index = this.EboundItem_0
		};
	}

	// Token: 0x0600D370 RID: 54128 RVA: 0x00203D47 File Offset: 0x00201F47
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3504.UnbindCommand
		{
			Item = this.Item_0.Id,
			Index = this.EboundItem_0,
			FromOwner = BaseInventoryOperationClass.smethod_2(this.Item_0.Parent.GetOwner(), ownerId)
		};
	}

	// Token: 0x0400A35A RID: 41818
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A35B RID: 41819
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A35C RID: 41820
	[NonSerialized]
	public EBoundItem EboundItem_0;

	// Token: 0x0400A35D RID: 41821
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A35E RID: 41822
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200322D RID: 12845
	[Serializable]
	public class UnbindCommand : GClass3472
	{
		// Token: 0x04010E0A RID: 69130
		[JsonProperty("Action")]
		public string Action = "Unbind";

		// Token: 0x04010E0B RID: 69131
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E0C RID: 69132
		[JsonProperty("index")]
		public EBoundItem Index;
	}
}
