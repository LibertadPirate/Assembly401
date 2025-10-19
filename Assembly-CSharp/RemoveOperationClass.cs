using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B22 RID: 6946
public class RemoveOperationClass : GClass3475<GClass3408>, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x17002407 RID: 9223
	// (get) Token: 0x0600D2E9 RID: 53993 RVA: 0x0020363C File Offset: 0x0020183C
	public Item Item
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002408 RID: 9224
	// (get) Token: 0x0600D2EA RID: 53994 RVA: 0x00203644 File Offset: 0x00201844
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002409 RID: 9225
	// (get) Token: 0x0600D2EB RID: 53995 RVA: 0x0020364C File Offset: 0x0020184C
	public ItemAddress From1
	{
		get
		{
			return this.Item_0.CurrentAddress;
		}
	}

	// Token: 0x1700240A RID: 9226
	// (get) Token: 0x0600D2EC RID: 53996 RVA: 0x00203659 File Offset: 0x00201859
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600D2ED RID: 53997 RVA: 0x0020365C File Offset: 0x0020185C
	public RemoveOperationClass(ushort id, TraderControllerClass controller, GClass3408 discardResult) : base(id, controller, discardResult)
	{
		this.Item_0 = discardResult.Item;
		this.ItemAddress_0 = this.Item_0.Parent;
	}

	// Token: 0x0600D2EE RID: 53998 RVA: 0x0056D7B4 File Offset: 0x0056B9B4
	public override Task<IResult> ExecuteInternal()
	{
		RemoveOperationClass.Struct913 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.RemoveOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RemoveOperationClass.Struct913>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D2EF RID: 53999 RVA: 0x00203684 File Offset: 0x00201884
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1977(this);
	}

	// Token: 0x0600D2F0 RID: 54000 RVA: 0x0020368C File Offset: 0x0020188C
	public override string ToString()
	{
		return string.Format("{0}, \r\nItem: {1}, \r\nFrom: {2}", base.ToString(), this.Item_0.ToFullString(), this.ItemAddress_0);
	}

	// Token: 0x0600D2F1 RID: 54001 RVA: 0x002036AF File Offset: 0x002018AF
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new RemoveOperationClass.RemoveCommand
		{
			Item = this.Item_0.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.Item_0.OriginalAddress), ownerId)
		};
	}

	// Token: 0x0400A315 RID: 41749
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A316 RID: 41750
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0200321A RID: 12826
	[Serializable]
	public class RemoveCommand : GClass3472
	{
		// Token: 0x04010DC3 RID: 69059
		[JsonProperty("Action")]
		public string Action = "Remove";

		// Token: 0x04010DC4 RID: 69060
		[JsonProperty("item")]
		public string Item;
	}
}
