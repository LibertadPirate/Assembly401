using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02001B2E RID: 6958
public class SwapOperationClass : GClass3476<GClass3426>, GInterface444, GInterface443, GInterface438
{
	// Token: 0x1700241B RID: 9243
	// (get) Token: 0x0600D33D RID: 54077 RVA: 0x00203A6B File Offset: 0x00201C6B
	public override Item Item { get; }

	// Token: 0x1700241C RID: 9244
	// (get) Token: 0x0600D33E RID: 54078 RVA: 0x00203A73 File Offset: 0x00201C73
	public override ItemAddress From { get; }

	// Token: 0x1700241D RID: 9245
	// (get) Token: 0x0600D33F RID: 54079 RVA: 0x00203A7B File Offset: 0x00201C7B
	public Item Item1
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x1700241E RID: 9246
	// (get) Token: 0x0600D340 RID: 54080 RVA: 0x00203A83 File Offset: 0x00201C83
	public ItemAddress From1
	{
		get
		{
			return this.From;
		}
	}

	// Token: 0x1700241F RID: 9247
	// (get) Token: 0x0600D341 RID: 54081 RVA: 0x00203A8B File Offset: 0x00201C8B
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002420 RID: 9248
	// (get) Token: 0x0600D342 RID: 54082 RVA: 0x00203A93 File Offset: 0x00201C93
	public Item Item2
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002421 RID: 9249
	// (get) Token: 0x0600D343 RID: 54083 RVA: 0x00203A9B File Offset: 0x00201C9B
	public ItemAddress From2
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x17002422 RID: 9250
	// (get) Token: 0x0600D344 RID: 54084 RVA: 0x00203AA3 File Offset: 0x00201CA3
	public ItemAddress To2
	{
		get
		{
			return this.ItemAddress_2;
		}
	}

	// Token: 0x17002423 RID: 9251
	// (get) Token: 0x0600D345 RID: 54085 RVA: 0x00203AAB File Offset: 0x00201CAB
	public override bool DestroysMainItem
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600D346 RID: 54086 RVA: 0x0056E1A0 File Offset: 0x0056C3A0
	public SwapOperationClass(ushort id, TraderControllerClass controller, GClass3426 swapResult, [CanBeNull] IEnumerable<DestroyedItemsStruct> itemsToDestroy) : base(id, controller, swapResult, itemsToDestroy)
	{
		this.Item = swapResult.Item;
		this.From = this.Item.Parent;
		this.ItemAddress_0 = swapResult.To;
		this.Item_0 = swapResult.Item2;
		this.ItemAddress_1 = this.Item_0.Parent;
		this.ItemAddress_2 = swapResult.To2;
	}

	// Token: 0x0600D347 RID: 54087 RVA: 0x0056E20C File Offset: 0x0056C40C
	public override Task<IResult> ExecuteInternal()
	{
		SwapOperationClass.Struct919 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.SwapOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SwapOperationClass.Struct919>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D348 RID: 54088 RVA: 0x0056E250 File Offset: 0x0056C450
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1983
		{
			Operation = this,
			ItemId = this.Item.Id,
			To = GClass2061.FromItemAddress(this.ItemAddress_0),
			Item1Id = this.Item_0.Id,
			To1 = GClass2061.FromItemAddress(this.ItemAddress_2),
			DestroyedItems = GClass2061.ToItemsDescriptorData(base.IEnumerable_1)
		};
	}

	// Token: 0x0600D349 RID: 54089 RVA: 0x0056E2C0 File Offset: 0x0056C4C0
	public override string ToString()
	{
		return string.Format("{0}, \r\nItem1: {1}, \r\nAddress1: {2}, \r\nItem2: {3}, \r\nAddress2: {4}", new object[]
		{
			base.ToString(),
			this.Item.ToFullString(),
			this.ItemAddress_0,
			this.Item_0.ToFullString(),
			this.ItemAddress_2
		});
	}

	// Token: 0x0600D34A RID: 54090 RVA: 0x0056E314 File Offset: 0x0056C514
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new SwapOperationClass.SwapCommand
		{
			Item = this.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.From, this.Item.OriginalAddress), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_0.GetOwner(), ownerId),
			To = BaseInventoryOperationClass.smethod_0(this.ItemAddress_0),
			Item2 = this.Item_0.Id,
			FromOwner2 = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_1, this.Item.OriginalAddress), ownerId),
			ToOwner2 = BaseInventoryOperationClass.smethod_2(this.ItemAddress_2.GetOwner(), ownerId),
			To2 = BaseInventoryOperationClass.smethod_0(this.ItemAddress_2)
		};
	}

	// Token: 0x0400A341 RID: 41793
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A342 RID: 41794
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A343 RID: 41795
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A344 RID: 41796
	[NonSerialized]
	public ItemAddress ItemAddress_2;

	// Token: 0x0400A345 RID: 41797
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_1;

	// Token: 0x0400A346 RID: 41798
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_3;

	// Token: 0x02003226 RID: 12838
	[Serializable]
	public class SwapCommand : GClass3473
	{
		// Token: 0x04010DEC RID: 69100
		[JsonProperty("Action")]
		public string Action = "Swap";

		// Token: 0x04010DED RID: 69101
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DEE RID: 69102
		[JsonProperty("to")]
		public GClass3387.GClass3448 To;

		// Token: 0x04010DEF RID: 69103
		[JsonProperty("item2")]
		public string Item2;

		// Token: 0x04010DF0 RID: 69104
		[JsonProperty("to2")]
		public GClass3387.GClass3448 To2;

		// Token: 0x04010DF1 RID: 69105
		[JsonProperty("fromOwner2", NullValueHandling = NullValueHandling.Ignore)]
		public OwnerInfo FromOwner2;

		// Token: 0x04010DF2 RID: 69106
		[JsonProperty("toOwner2", NullValueHandling = NullValueHandling.Ignore)]
		public OwnerInfo ToOwner2;
	}
}
