using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B03 RID: 6915
public class GClass3483 : GClass3475<GClass3431>
{
	// Token: 0x0600D24F RID: 53839 RVA: 0x00202B94 File Offset: 0x00200D94
	public GClass3483(ushort id, TraderControllerClass controller, GClass3431 bindResult) : base(id, controller, bindResult)
	{
		this.Item_0 = bindResult.Item;
		this.EboundItem_0 = bindResult.Index;
	}

	// Token: 0x0600D250 RID: 53840 RVA: 0x00202BB7 File Offset: 0x00200DB7
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D251 RID: 53841 RVA: 0x00202BC4 File Offset: 0x00200DC4
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1959
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			Index = this.EboundItem_0
		};
	}

	// Token: 0x0600D252 RID: 53842 RVA: 0x00202BEF File Offset: 0x00200DEF
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3483.BindCommand
		{
			Item = this.Item_0.Id,
			Index = this.EboundItem_0,
			FromOwner = BaseInventoryOperationClass.smethod_2(this.Item_0.Parent.GetOwner(), ownerId)
		};
	}

	// Token: 0x0400A2C2 RID: 41666
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2C3 RID: 41667
	[NonSerialized]
	public EBoundItem EboundItem_0;

	// Token: 0x02003209 RID: 12809
	[Serializable]
	public class BindCommand : GClass3472
	{
		// Token: 0x04010D8F RID: 69007
		[JsonProperty("Action")]
		public string Action = "Bind";

		// Token: 0x04010D90 RID: 69008
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010D91 RID: 69009
		[JsonProperty("index")]
		public EBoundItem Index;
	}
}
