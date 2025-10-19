using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B43 RID: 6979
public class GClass3506 : GClass3475<GClass3429>
{
	// Token: 0x0600D3C0 RID: 54208 RVA: 0x002041E8 File Offset: 0x002023E8
	public GClass3506(ushort id, TraderControllerClass controller, GClass3429 recodeResult) : base(id, controller, recodeResult)
	{
		this.RecodableComponent_0 = recodeResult.Recodable;
		this.ItemAddress_0 = this.RecodableComponent_0.Item.Parent;
		this.Bool_0 = recodeResult.NewValue;
	}

	// Token: 0x0600D3C1 RID: 54209 RVA: 0x0056F03C File Offset: 0x0056D23C
	public override Task<IResult> ExecuteInternal()
	{
		GClass3506.Struct929 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3506_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3506.Struct929>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D3C2 RID: 54210 RVA: 0x00204221 File Offset: 0x00202421
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException22(this);
	}

	// Token: 0x0600D3C3 RID: 54211 RVA: 0x0056F080 File Offset: 0x0056D280
	public override string ToString()
	{
		return string.Format("{0} encode {1} at {2} to {3}", new object[]
		{
			base.GetType().Name,
			this.RecodableComponent_0.Item,
			this.ItemAddress_0,
			this.Bool_0
		});
	}

	// Token: 0x0600D3C4 RID: 54212 RVA: 0x0056F0D0 File Offset: 0x0056D2D0
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3506.RecodeCommand
		{
			Item = this.RecodableComponent_0.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.RecodableComponent_0.Item.OriginalAddress), ownerId),
			Value = this.Bool_0
		};
	}

	// Token: 0x0400A383 RID: 41859
	[NonSerialized]
	public RecodableComponent RecodableComponent_0;

	// Token: 0x0400A384 RID: 41860
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A385 RID: 41861
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200323F RID: 12863
	[Serializable]
	public class RecodeCommand : GClass3472
	{
		// Token: 0x04010E43 RID: 69187
		[JsonProperty("Action")]
		public string Action = "Recode";

		// Token: 0x04010E44 RID: 69188
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E45 RID: 69189
		[JsonProperty("value")]
		public bool Value;
	}
}
