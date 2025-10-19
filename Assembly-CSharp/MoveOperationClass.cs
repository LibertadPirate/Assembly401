using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02001B1A RID: 6938
public class MoveOperationClass : GClass3476<GClass3411>, GInterface443, GInterface438
{
	// Token: 0x170023FA RID: 9210
	// (get) Token: 0x0600D2B8 RID: 53944 RVA: 0x00203319 File Offset: 0x00201519
	public override Item Item { get; }

	// Token: 0x170023FB RID: 9211
	// (get) Token: 0x0600D2B9 RID: 53945 RVA: 0x00203321 File Offset: 0x00201521
	public override ItemAddress From { get; }

	// Token: 0x170023FC RID: 9212
	// (get) Token: 0x0600D2BA RID: 53946 RVA: 0x00203329 File Offset: 0x00201529
	public ItemAddress To { get; }

	// Token: 0x170023FD RID: 9213
	// (get) Token: 0x0600D2BB RID: 53947 RVA: 0x00203331 File Offset: 0x00201531
	public Item Item1
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x170023FE RID: 9214
	// (get) Token: 0x0600D2BC RID: 53948 RVA: 0x00203339 File Offset: 0x00201539
	public ItemAddress From1
	{
		get
		{
			return this.From;
		}
	}

	// Token: 0x170023FF RID: 9215
	// (get) Token: 0x0600D2BD RID: 53949 RVA: 0x00203341 File Offset: 0x00201541
	public ItemAddress To1
	{
		get
		{
			return this.To;
		}
	}

	// Token: 0x17002400 RID: 9216
	// (get) Token: 0x0600D2BE RID: 53950 RVA: 0x0056D24C File Offset: 0x0056B44C
	public override bool DestroysMainItem
	{
		get
		{
			foreach (DestroyedItemsStruct destroyedItemsStruct in base.IEnumerable_1.EmptyIfNull<DestroyedItemsStruct>())
			{
				Item item;
				int num;
				int num2;
				destroyedItemsStruct.Deconstruct(out item, out num, out num2);
				Item item2 = item;
				int num3 = num2;
				if (item2 == this.Item && num3 == 0)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x0600D2BF RID: 53951 RVA: 0x00203349 File Offset: 0x00201549
	public MoveOperationClass(ushort id, TraderControllerClass controller, GClass3411 moveResult, [CanBeNull] IEnumerable<DestroyedItemsStruct> itemsToDestroy) : base(id, controller, moveResult, itemsToDestroy)
	{
		this.Item = moveResult.Item;
		this.From = this.Item.Parent;
		this.To = moveResult.To;
	}

	// Token: 0x0600D2C0 RID: 53952 RVA: 0x0056D2C0 File Offset: 0x0056B4C0
	public override Task<IResult> ExecuteInternal()
	{
		MoveOperationClass.Struct912 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.MoveOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<MoveOperationClass.Struct912>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D2C1 RID: 53953 RVA: 0x0056D304 File Offset: 0x0056B504
	public override BaseDescriptorClass ToDescriptor()
	{
		return new MoveDescriptorClass
		{
			Operation = this,
			ItemId = this.Item.Id,
			From = this.From.ToDescriptor(),
			To = this.To.ToDescriptor(),
			DestroyedItems = GClass2061.ToItemsDescriptorData(base.IEnumerable_1)
		};
	}

	// Token: 0x0600D2C2 RID: 53954 RVA: 0x0020337F File Offset: 0x0020157F
	public override string ToString()
	{
		return string.Format("{0}, \r\nItem: {1}, \r\nFrom: {2}, \r\nTo: {3}", new object[]
		{
			base.ToString(),
			this.Item.ToFullString(),
			this.From,
			this.To
		});
	}

	// Token: 0x0600D2C3 RID: 53955 RVA: 0x0056D364 File Offset: 0x0056B564
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new MoveOperationClass.MoveCommand
		{
			Item = this.Item.Id,
			FromOwner = BaseInventoryOperationClass.smethod_2(BaseInventoryOperationClass.smethod_1(this.From, this.Item.OriginalAddress), ownerId),
			ToOwner = BaseInventoryOperationClass.smethod_2(this.To.GetOwner(), ownerId),
			To = BaseInventoryOperationClass.smethod_0(this.To)
		};
	}

	// Token: 0x0400A2FA RID: 41722
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2FB RID: 41723
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A2FC RID: 41724
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_1;

	// Token: 0x02003217 RID: 12823
	[Serializable]
	public class MoveCommand : GClass3473
	{
		// Token: 0x04010DBA RID: 69050
		[JsonProperty("Action")]
		public string Action = "Move";

		// Token: 0x04010DBB RID: 69051
		[JsonProperty("item")]
		public string Item;

		// Token: 0x04010DBC RID: 69052
		[JsonProperty("to")]
		public GClass3387.GClass3448 To;
	}
}
