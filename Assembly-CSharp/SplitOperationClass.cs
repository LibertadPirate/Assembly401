using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B2C RID: 6956
public class SplitOperationClass : GClass3475<GClass3424>, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x17002418 RID: 9240
	// (get) Token: 0x0600D330 RID: 54064 RVA: 0x00203A19 File Offset: 0x00201C19
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x17002419 RID: 9241
	// (get) Token: 0x0600D331 RID: 54065 RVA: 0x00203A21 File Offset: 0x00201C21
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x1700241A RID: 9242
	// (get) Token: 0x0600D332 RID: 54066 RVA: 0x00203A29 File Offset: 0x00201C29
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x0600D333 RID: 54067 RVA: 0x0056DF48 File Offset: 0x0056C148
	public SplitOperationClass(ushort id, TraderControllerClass controller, GClass3424 splitResult) : base(id, controller, splitResult)
	{
		this.Item_0 = splitResult.Item;
		this.ItemAddress_0 = this.Item_0.Parent;
		this.ItemAddress_1 = splitResult.To;
		this.Int_0 = splitResult.Count;
		this.String_0 = splitResult.ResultItem.Id;
	}

	// Token: 0x0600D334 RID: 54068 RVA: 0x0056DFA4 File Offset: 0x0056C1A4
	public override Task<IResult> ExecuteInternal()
	{
		SplitOperationClass.Struct918 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.SplitOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SplitOperationClass.Struct918>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D335 RID: 54069 RVA: 0x0056DFE8 File Offset: 0x0056C1E8
	public override BaseDescriptorClass ToDescriptor()
	{
		return new SplitDescriptorClass
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			CloneId = this.String_0,
			From = GClass2061.FromItemAddress(this.ItemAddress_0),
			To = GClass2061.FromItemAddress(this.ItemAddress_1),
			Count = this.Int_0
		};
	}

	// Token: 0x0600D336 RID: 54070 RVA: 0x0056E04C File Offset: 0x0056C24C
	public override string ToString()
	{
		return string.Format("{0}, \r\nFrom: {1}, \r\nTo: {2}, \r\nCount: {3}, \r\nNewId: {4}", new object[]
		{
			base.ToString(),
			this.Item_0.ToFullString(),
			this.ItemAddress_1,
			this.Int_0,
			this.String_0
		});
	}

	// Token: 0x0600D337 RID: 54071 RVA: 0x0056E0A0 File Offset: 0x0056C2A0
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new SplitOperationClass.SplitCommand
		{
			Item = this.Item_0.Id,
			NewItem = this.String_0,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.Item_0.OriginalAddress), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_1.GetOwner(), ownerId),
			Container = BaseInventoryOperationClass.smethod_0(this.ItemAddress_1),
			Count = this.Int_0
		};
	}

	// Token: 0x0400A33A RID: 41786
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A33B RID: 41787
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A33C RID: 41788
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A33D RID: 41789
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A33E RID: 41790
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A33F RID: 41791
	[NonSerialized]
	public Item Item_1;

	// Token: 0x02003224 RID: 12836
	[Serializable]
	public class SplitCommand : GClass3473
	{
		// Token: 0x04010DE3 RID: 69091
		[JsonProperty("Action")]
		public string Action = "Split";

		// Token: 0x04010DE4 RID: 69092
		[JsonProperty("splitItem")]
		public string Item;

		// Token: 0x04010DE5 RID: 69093
		[JsonProperty("newItem")]
		public string NewItem;

		// Token: 0x04010DE6 RID: 69094
		[JsonProperty("container")]
		public GClass3387.GClass3448 Container;

		// Token: 0x04010DE7 RID: 69095
		[JsonProperty("count")]
		public int Count;
	}
}
