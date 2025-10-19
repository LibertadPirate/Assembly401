using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001B30 RID: 6960
public class ThrowOperationClass : GClass3476<GClass3406>, GInterface443, GInterface438
{
	// Token: 0x17002424 RID: 9252
	// (get) Token: 0x0600D34F RID: 54095 RVA: 0x00203B5B File Offset: 0x00201D5B
	public override Item Item { get; }

	// Token: 0x17002425 RID: 9253
	// (get) Token: 0x0600D350 RID: 54096 RVA: 0x00203B63 File Offset: 0x00201D63
	public override ItemAddress From { get; }

	// Token: 0x17002426 RID: 9254
	// (get) Token: 0x0600D351 RID: 54097 RVA: 0x00203B6B File Offset: 0x00201D6B
	public Item Item1
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x17002427 RID: 9255
	// (get) Token: 0x0600D352 RID: 54098 RVA: 0x00203B73 File Offset: 0x00201D73
	public ItemAddress From1
	{
		get
		{
			return this.From;
		}
	}

	// Token: 0x17002428 RID: 9256
	// (get) Token: 0x0600D353 RID: 54099 RVA: 0x00203B7B File Offset: 0x00201D7B
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002429 RID: 9257
	// (get) Token: 0x0600D354 RID: 54100 RVA: 0x0056E3DC File Offset: 0x0056C5DC
	public override bool DestroysMainItem
	{
		get
		{
			if (base.IEnumerable_1 == null)
			{
				return false;
			}
			foreach (DestroyedItemsStruct destroyedItemsStruct in base.IEnumerable_1)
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

	// Token: 0x0600D355 RID: 54101 RVA: 0x00203B7E File Offset: 0x00201D7E
	public ThrowOperationClass(ushort id, TraderControllerClass controller, GClass3406 throwResult, [CanBeNull] IEnumerable<DestroyedItemsStruct> destroyedItems, IPlayer player, bool downDirection = false) : base(id, controller, throwResult, destroyedItems)
	{
		this.Item = throwResult.Item;
		this.From = this.Item.Parent;
		this.Bool_0 = downDirection;
		this.Iplayer_0 = player;
	}

	// Token: 0x0600D356 RID: 54102 RVA: 0x0056E454 File Offset: 0x0056C654
	public override Task<IResult> ExecuteInternal()
	{
		ThrowOperationClass.Struct920 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.ThrowOperationClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ThrowOperationClass.Struct920>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D357 RID: 54103 RVA: 0x00203BB8 File Offset: 0x00201DB8
	public override BaseDescriptorClass ToDescriptor()
	{
		return new ThrowDescriptorClass
		{
			Operation = this,
			ItemId = this.Item.Id,
			DownDirection = this.Bool_0,
			DestroyedItems = GClass2061.ToItemsDescriptorData(base.IEnumerable_1)
		};
	}

	// Token: 0x0600D358 RID: 54104 RVA: 0x00203BF4 File Offset: 0x00201DF4
	public override string ToString()
	{
		return base.ToString() + ", \r\nItem: " + this.Item.ToFullString();
	}

	// Token: 0x0600D359 RID: 54105 RVA: 0x0056E498 File Offset: 0x0056C698
	public override void Dispose()
	{
		if (base.Status == EOperationStatus.Succeeded && Singleton<GInterface169>.Instantiated && !this.DestroysMainItem)
		{
			Singleton<GInterface169>.Instance.ThrowItem(this.Item, this.Iplayer_0, this.Bool_0 ? new Vector3?(Vector3.down) : null);
		}
		base.Dispose();
	}

	// Token: 0x0600D35A RID: 54106 RVA: 0x00203C11 File Offset: 0x00201E11
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A34A RID: 41802
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A34B RID: 41803
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A34C RID: 41804
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A34D RID: 41805
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
