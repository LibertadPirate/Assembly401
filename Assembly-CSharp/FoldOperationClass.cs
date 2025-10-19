using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B15 RID: 6933
public class FoldOperationClass : GClass3475<GClass3428>, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x170023EE RID: 9198
	// (get) Token: 0x0600D297 RID: 53911 RVA: 0x002031B0 File Offset: 0x002013B0
	public FoldableComponent Foldable { get; }

	// Token: 0x170023EF RID: 9199
	// (get) Token: 0x0600D298 RID: 53912 RVA: 0x002031B8 File Offset: 0x002013B8
	public bool NewValue { get; }

	// Token: 0x170023F0 RID: 9200
	// (get) Token: 0x0600D299 RID: 53913 RVA: 0x002031C0 File Offset: 0x002013C0
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x170023F1 RID: 9201
	// (get) Token: 0x0600D29A RID: 53914 RVA: 0x002031C8 File Offset: 0x002013C8
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x170023F2 RID: 9202
	// (get) Token: 0x0600D29B RID: 53915 RVA: 0x002031D0 File Offset: 0x002013D0
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x0600D29C RID: 53916 RVA: 0x0056CF4C File Offset: 0x0056B14C
	public FoldOperationClass(ushort id, TraderControllerClass controller, GClass3428 foldResult) : base(id, controller, foldResult)
	{
		this.Foldable = foldResult.Foldable;
		Slot foldedSlot = this.Foldable.FoldedSlot;
		Item item_;
		if (foldedSlot != null)
		{
			if ((item_ = foldedSlot.ContainedItem) != null)
			{
				goto IL_3C;
			}
		}
		item_ = this.Foldable.Item;
		IL_3C:
		this.Item_0 = item_;
		this.ItemAddress_0 = this.Foldable.Item.Parent;
		this.NewValue = foldResult.NewValue;
	}

	// Token: 0x0600D29D RID: 53917 RVA: 0x0056CFBC File Offset: 0x0056B1BC
	public override Task<IResult> ExecuteInternal()
	{
		FoldOperationClass.Struct910 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.FoldOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<FoldOperationClass.Struct910>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D29E RID: 53918 RVA: 0x002031D8 File Offset: 0x002013D8
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1970
		{
			Operation = this,
			ItemId = this.Foldable.Item.Id,
			Value = this.NewValue
		};
	}

	// Token: 0x0600D29F RID: 53919 RVA: 0x0056D000 File Offset: 0x0056B200
	public override string ToString()
	{
		return string.Format("{0} folding {1} at {2} to {3}", new object[]
		{
			base.GetType().Name,
			this.Foldable.Item,
			this.ItemAddress_0,
			this.NewValue
		});
	}

	// Token: 0x0600D2A0 RID: 53920 RVA: 0x0056D050 File Offset: 0x0056B250
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new FoldOperationClass.FoldCommand
		{
			Item = this.Foldable.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.Foldable.Item.OriginalAddress), ownerId),
			Value = this.NewValue
		};
	}

	// Token: 0x0400A2F0 RID: 41712
	[CompilerGenerated]
	[NonSerialized]
	public FoldableComponent FoldableComponent_0;

	// Token: 0x0400A2F1 RID: 41713
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A2F2 RID: 41714
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A2F3 RID: 41715
	[NonSerialized]
	public Item Item_0;

	// Token: 0x02003212 RID: 12818
	[Serializable]
	public class FoldCommand : GClass3472
	{
		// Token: 0x04010DAA RID: 69034
		[JsonProperty("Action")]
		public string Action = "Fold";

		// Token: 0x04010DAB RID: 69035
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DAC RID: 69036
		[JsonProperty("value")]
		public bool Value;
	}
}
