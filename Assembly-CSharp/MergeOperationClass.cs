using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B19 RID: 6937
public class MergeOperationClass : GClass3475<GClass3417>, GInterface444, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x170023F4 RID: 9204
	// (get) Token: 0x0600D2AD RID: 53933 RVA: 0x002032B4 File Offset: 0x002014B4
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x170023F5 RID: 9205
	// (get) Token: 0x0600D2AE RID: 53934 RVA: 0x002032BC File Offset: 0x002014BC
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x170023F6 RID: 9206
	// (get) Token: 0x0600D2AF RID: 53935 RVA: 0x002032C4 File Offset: 0x002014C4
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x170023F7 RID: 9207
	// (get) Token: 0x0600D2B0 RID: 53936 RVA: 0x002032CC File Offset: 0x002014CC
	public Item Item2
	{
		get
		{
			return this.Item_1;
		}
	}

	// Token: 0x170023F8 RID: 9208
	// (get) Token: 0x0600D2B1 RID: 53937 RVA: 0x002032D4 File Offset: 0x002014D4
	public ItemAddress From2
	{
		get
		{
			return this.Item_1.CurrentAddress;
		}
	}

	// Token: 0x170023F9 RID: 9209
	// (get) Token: 0x0600D2B2 RID: 53938 RVA: 0x002032E1 File Offset: 0x002014E1
	public ItemAddress To2
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x0600D2B3 RID: 53939 RVA: 0x0056D0E4 File Offset: 0x0056B2E4
	public MergeOperationClass(ushort id, TraderControllerClass controller, GClass3417 mergeResult) : base(id, controller, mergeResult)
	{
		this.Item_0 = mergeResult.Item;
		this.ItemAddress_0 = this.Item_0.Parent;
		this.Item_1 = mergeResult.TargetItem;
		this.ItemAddress_1 = this.Item_1.Parent;
		this.Int_0 = this.Item_0.StackObjectsCount;
	}

	// Token: 0x0600D2B4 RID: 53940 RVA: 0x0056D148 File Offset: 0x0056B348
	public override Task<IResult> ExecuteInternal()
	{
		MergeOperationClass.Struct911 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.MergeOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MergeOperationClass.Struct911>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D2B5 RID: 53941 RVA: 0x002032E9 File Offset: 0x002014E9
	public override BaseDescriptorClass ToDescriptor()
	{
		return new MergeDescriptorClass
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			Item1Id = this.Item_1.Id
		};
	}

	// Token: 0x0600D2B6 RID: 53942 RVA: 0x0056D18C File Offset: 0x0056B38C
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			", \r\nItem: ",
			this.Item_0.ToFullString(),
			", \r\nTargetItem: ",
			this.Item_1.ToFullString()
		});
	}

	// Token: 0x0600D2B7 RID: 53943 RVA: 0x0056D1DC File Offset: 0x0056B3DC
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new MergeOperationClass.MergeCommand
		{
			Item = this.Item_0.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.Item_0.OriginalAddress), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_1.GetOwner(), ownerId),
			With = this.Item_1.Id
		};
	}

	// Token: 0x0400A2F5 RID: 41717
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2F6 RID: 41718
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A2F7 RID: 41719
	[NonSerialized]
	public Item Item_1;

	// Token: 0x0400A2F8 RID: 41720
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A2F9 RID: 41721
	[NonSerialized]
	public int Int_0;

	// Token: 0x02003215 RID: 12821
	[Serializable]
	public class MergeCommand : GClass3473
	{
		// Token: 0x04010DB3 RID: 69043
		[JsonProperty("Action")]
		public string Action = "Merge";

		// Token: 0x04010DB4 RID: 69044
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DB5 RID: 69045
		[JsonProperty("with")]
		public string With;
	}
}
