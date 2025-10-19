using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B31 RID: 6961
public class ToggleOperationClass : GClass3475<GClass3430>
{
	// Token: 0x0600D35B RID: 54107 RVA: 0x0056E4F8 File Offset: 0x0056C6F8
	public ToggleOperationClass(ushort id, TraderControllerClass controller, GClass3430 toggleResult) : base(id, controller, toggleResult)
	{
		this.TogglableComponent_0 = toggleResult.Togglable;
		this.ItemAddress_0 = this.TogglableComponent_0.Item.Parent;
		this.Bool_0 = !this.TogglableComponent_0.On;
	}

	// Token: 0x0600D35C RID: 54108 RVA: 0x00203C19 File Offset: 0x00201E19
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D35D RID: 54109 RVA: 0x00203C26 File Offset: 0x00201E26
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1986
		{
			Operation = this,
			ItemId = this.TogglableComponent_0.Item.Id,
			Value = this.Bool_0
		};
	}

	// Token: 0x0600D35E RID: 54110 RVA: 0x00203C56 File Offset: 0x00201E56
	public override string ToString()
	{
		return string.Format("{0} toggling {1} at {2} to {3}", new object[]
		{
			base.ToString(),
			this.TogglableComponent_0.Item,
			this.ItemAddress_0,
			this.Bool_0
		});
	}

	// Token: 0x0600D35F RID: 54111 RVA: 0x0056E544 File Offset: 0x0056C744
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new ToggleOperationClass.ToggleCommand
		{
			Item = this.TogglableComponent_0.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.TogglableComponent_0.Item.OriginalAddress), ownerId),
			Value = this.Bool_0
		};
	}

	// Token: 0x0400A34E RID: 41806
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x0400A34F RID: 41807
	[NonSerialized]
	public const int Int_1 = 400;

	// Token: 0x0400A350 RID: 41808
	[NonSerialized]
	public TogglableComponent TogglableComponent_0;

	// Token: 0x0400A351 RID: 41809
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A352 RID: 41810
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200322A RID: 12842
	[Serializable]
	public class ToggleCommand : GClass3472
	{
		// Token: 0x04010DFF RID: 69119
		[JsonProperty("Action")]
		public string Action = "Toggle";

		// Token: 0x04010E00 RID: 69120
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E01 RID: 69121
		[JsonProperty("value")]
		public bool Value;
	}
}
