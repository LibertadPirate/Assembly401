using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B33 RID: 6963
public class TransferOperationClass : GClass3475<GClass3425>, GInterface444, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x1700242A RID: 9258
	// (get) Token: 0x0600D362 RID: 54114 RVA: 0x00203CB0 File Offset: 0x00201EB0
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x1700242B RID: 9259
	// (get) Token: 0x0600D363 RID: 54115 RVA: 0x00203CB8 File Offset: 0x00201EB8
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x1700242C RID: 9260
	// (get) Token: 0x0600D364 RID: 54116 RVA: 0x00203CC0 File Offset: 0x00201EC0
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x1700242D RID: 9261
	// (get) Token: 0x0600D365 RID: 54117 RVA: 0x00203CC8 File Offset: 0x00201EC8
	public Item Item2
	{
		get
		{
			return this.Item_1;
		}
	}

	// Token: 0x1700242E RID: 9262
	// (get) Token: 0x0600D366 RID: 54118 RVA: 0x00203CD0 File Offset: 0x00201ED0
	public ItemAddress From2
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x1700242F RID: 9263
	// (get) Token: 0x0600D367 RID: 54119 RVA: 0x00203CD8 File Offset: 0x00201ED8
	public ItemAddress To2
	{
		get
		{
			return this.ItemAddress_1;
		}
	}

	// Token: 0x0600D368 RID: 54120 RVA: 0x0056E670 File Offset: 0x0056C870
	public TransferOperationClass(ushort id, TraderControllerClass controller, GClass3425 transferResult) : base(id, controller, transferResult)
	{
		this.Item_0 = transferResult.Item;
		this.ItemAddress_0 = this.Item_0.Parent;
		this.Item_1 = transferResult.TargetItem;
		this.ItemAddress_1 = this.Item_1.Parent;
		this.Int_0 = transferResult.Count;
	}

	// Token: 0x0600D369 RID: 54121 RVA: 0x0056E6CC File Offset: 0x0056C8CC
	public override Task<IResult> ExecuteInternal()
	{
		TransferOperationClass.Struct921 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TransferOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TransferOperationClass.Struct921>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D36A RID: 54122 RVA: 0x00203CE0 File Offset: 0x00201EE0
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1987
		{
			Operation = this,
			ItemId = this.Item_0.Id,
			Item1Id = this.Item_1.Id,
			Count = this.Int_0
		};
	}

	// Token: 0x0600D36B RID: 54123 RVA: 0x0056E710 File Offset: 0x0056C910
	public override string ToString()
	{
		return string.Format("{0}, \r\nItem: {1}, \r\nTargetItem: {2}, \r\nTransferCount: {3}", new object[]
		{
			base.ToString(),
			this.Item_0.ToFullString(),
			this.Item_1.ToFullString(),
			this.Int_0
		});
	}

	// Token: 0x0600D36C RID: 54124 RVA: 0x0056E760 File Offset: 0x0056C960
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new TransferOperationClass.TransferCommand
		{
			Item = this.Item_0.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.ItemAddress_0, this.Item_0.OriginalAddress), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.ItemAddress_1.GetOwner(), ownerId),
			With = this.Item_1.Id,
			Count = this.Int_0
		};
	}

	// Token: 0x0400A355 RID: 41813
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A356 RID: 41814
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A357 RID: 41815
	[NonSerialized]
	public Item Item_1;

	// Token: 0x0400A358 RID: 41816
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x0400A359 RID: 41817
	[NonSerialized]
	public int Int_0;

	// Token: 0x0200322B RID: 12843
	[Serializable]
	public class TransferCommand : GClass3473
	{
		// Token: 0x04010E02 RID: 69122
		[JsonProperty("Action")]
		public string Action = "Transfer";

		// Token: 0x04010E03 RID: 69123
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010E04 RID: 69124
		[JsonProperty("with")]
		public string With;

		// Token: 0x04010E05 RID: 69125
		[JsonProperty("count")]
		public int Count;
	}
}
