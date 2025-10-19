using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Trading;
using UnityEngine;

// Token: 0x02001510 RID: 5392
public class GClass2571
{
	// Token: 0x14000291 RID: 657
	// (add) Token: 0x0600AB4A RID: 43850 RVA: 0x004FF124 File Offset: 0x004FD324
	// (remove) Token: 0x0600AB4B RID: 43851 RVA: 0x004FF15C File Offset: 0x004FD35C
	public event Action<GClass2571> OnChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2571> action = this.action_0;
			Action<GClass2571> action2;
			do
			{
				action2 = action;
				Action<GClass2571> value2 = (Action<GClass2571>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2571>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2571> action = this.action_0;
			Action<GClass2571> action2;
			do
			{
				action2 = action;
				Action<GClass2571> value2 = (Action<GClass2571>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2571>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000292 RID: 658
	// (add) Token: 0x0600AB4C RID: 43852 RVA: 0x004FF194 File Offset: 0x004FD394
	// (remove) Token: 0x0600AB4D RID: 43853 RVA: 0x004FF1CC File Offset: 0x004FD3CC
	public event Action OnChangedFromInventory
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170019F6 RID: 6646
	// (get) Token: 0x0600AB4E RID: 43854 RVA: 0x001EA095 File Offset: 0x001E8295
	public int PreparedItemsCount
	{
		get
		{
			return this.PreparedItems.Sum(new Func<TradingItemReference, int>(GClass2571.Class2065.class2065_0.method_0));
		}
	}

	// Token: 0x170019F7 RID: 6647
	// (get) Token: 0x0600AB4F RID: 43855 RVA: 0x001EA0C1 File Offset: 0x001E82C1
	public int RequiredItemsCount
	{
		get
		{
			if (this.Quantity != 0)
			{
				return (int)Math.Ceiling(this.Count * (double)this.Quantity);
			}
			return (int)Math.Ceiling(this.Count);
		}
	}

	// Token: 0x170019F8 RID: 6648
	// (get) Token: 0x0600AB50 RID: 43856 RVA: 0x001EA0EC File Offset: 0x001E82EC
	public bool Enough
	{
		get
		{
			return this.RequiredItemsCount > 0 && this.PreparedItemsCount >= this.RequiredItemsCount;
		}
	}

	// Token: 0x170019F9 RID: 6649
	// (get) Token: 0x0600AB51 RID: 43857 RVA: 0x001EA10A File Offset: 0x001E830A
	public bool IsDogtagRequired
	{
		get
		{
			return this.RequiredItem.GetItemComponent<DogtagComponent>() != null;
		}
	}

	// Token: 0x170019FA RID: 6650
	// (get) Token: 0x0600AB52 RID: 43858 RVA: 0x001EA11A File Offset: 0x001E831A
	// (set) Token: 0x0600AB53 RID: 43859 RVA: 0x001EA122 File Offset: 0x001E8322
	public int Quantity
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = value;
			this.Clear();
		}
	}

	// Token: 0x0600AB54 RID: 43860 RVA: 0x004FF204 File Offset: 0x004FD404
	public GClass2571(Item requiredItem, double count, int level, EDogtagExchangeSide side, bool isEncoded, bool onlyFunctional = true)
	{
		this.RequiredItem = requiredItem;
		this.Count = count;
		this.Level = level;
		this.Side = side;
		this.OnlyFunctional = onlyFunctional;
		this.IsEncoded = isEncoded;
	}

	// Token: 0x0600AB55 RID: 43861 RVA: 0x004FF268 File Offset: 0x004FD468
	public bool IsRequired(Item item)
	{
		if (this.IsDogtagRequired)
		{
			DogtagComponent itemComponent = item.GetItemComponent<DogtagComponent>();
			if (itemComponent == null)
			{
				return false;
			}
			if (this.Level > itemComponent.Level)
			{
				return false;
			}
			if (this.Side != EDogtagExchangeSide.Any && this.Side.ToString() != itemComponent.Side.ToString())
			{
				return false;
			}
		}
		else if (this.RequiredItem.TemplateId != item.TemplateId)
		{
			return false;
		}
		if (this.OnlyFunctional)
		{
			CompoundItem compoundItem = item as CompoundItem;
			if (compoundItem != null && compoundItem.MissingVitalParts.Any<Slot>())
			{
				return false;
			}
		}
		GInterface412 ginterface = item as GInterface412;
		return ginterface == null || !(this.RequiredItem is GInterface412) || ginterface.IsEncoded() == this.IsEncoded;
	}

	// Token: 0x0600AB56 RID: 43862 RVA: 0x004FF330 File Offset: 0x004FD530
	public void PrepareItem(Item item)
	{
		GClass2571.Class2066 @class = new GClass2571.Class2066();
		@class.item = item;
		if (@class.item.PinLockState == EItemPinLockState.Locked)
		{
			return;
		}
		if (this.PreparedItems.Any(new Func<TradingItemReference, bool>(@class.method_0)))
		{
			return;
		}
		this.PreparedItems.Add(new TradingItemReference
		{
			Item = @class.item,
			Count = Mathf.Min(this.RequiredItemsCount - this.PreparedItemsCount, @class.item.StackObjectsCount)
		});
		BindableEvent preparedChanged = this.PreparedChanged;
		if (preparedChanged != null)
		{
			preparedChanged.Invoke();
		}
		Action<GClass2571> action = this.action_0;
		if (action != null)
		{
			action(this);
		}
		IItemOwner owner = @class.item.Owner;
		if (owner != null && !this.HashSet_0.Contains(owner))
		{
			owner.AddItemEvent += this.method_0;
			owner.RemoveItemEvent += this.method_1;
			this.HashSet_0.Add(owner);
		}
	}

	// Token: 0x0600AB57 RID: 43863 RVA: 0x004FF42C File Offset: 0x004FD62C
	public void RemoveItem(Item item)
	{
		GClass2571.Class2067 @class = new GClass2571.Class2067();
		@class.item = item;
		TradingItemReference item2 = this.PreparedItems.Find(new Predicate<TradingItemReference>(@class.method_0));
		this.PreparedItems.Remove(item2);
		IItemOwner owner = @class.item.Owner;
		if (owner != null)
		{
			if (!this.PreparedItems.Select(new Func<TradingItemReference, IItemOwner>(GClass2571.Class2065.class2065_0.method_1)).Contains(owner))
			{
				owner.AddItemEvent -= this.method_0;
				owner.RemoveItemEvent -= this.method_1;
				this.HashSet_0.Remove(owner);
			}
		}
		BindableEvent preparedChanged = this.PreparedChanged;
		if (preparedChanged != null)
		{
			preparedChanged.Invoke();
		}
		Action<GClass2571> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600AB58 RID: 43864 RVA: 0x004FF500 File Offset: 0x004FD700
	public void method_0(GEventArgs2 args)
	{
		if (args.Status != CommandStatus.Succeed)
		{
			return;
		}
		foreach (TradingItemReference tradingItemReference in this.PreparedItems)
		{
			if (args.To.Container.ParentItem == tradingItemReference.Item)
			{
				this.RemoveItem(tradingItemReference.Item);
				Action action = this.action_1;
				if (action == null)
				{
					break;
				}
				action();
				break;
			}
		}
	}

	// Token: 0x0600AB59 RID: 43865 RVA: 0x004FF590 File Offset: 0x004FD790
	public void method_1(GEventArgs3 args)
	{
		if (args.Status != CommandStatus.Succeed)
		{
			return;
		}
		foreach (TradingItemReference tradingItemReference in this.PreparedItems)
		{
			if (args.Item == tradingItemReference.Item)
			{
				this.RemoveItem(tradingItemReference.Item);
				Action action = this.action_1;
				if (action == null)
				{
					break;
				}
				action();
				break;
			}
		}
	}

	// Token: 0x0600AB5A RID: 43866 RVA: 0x004FF618 File Offset: 0x004FD818
	public void Clear()
	{
		foreach (IItemOwner itemOwner in this.HashSet_0)
		{
			itemOwner.AddItemEvent -= this.method_0;
			itemOwner.RemoveItemEvent -= this.method_1;
		}
		this.HashSet_0.Clear();
		this.PreparedItems.Clear();
		this.PreparedChanged.Invoke();
		Action<GClass2571> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600AB5B RID: 43867 RVA: 0x004FF6BC File Offset: 0x004FD8BC
	public bool IsEqual(GClass2571 requisite)
	{
		if (this.RequiredItem.TemplateId != requisite.RequiredItem.TemplateId)
		{
			return false;
		}
		if (this.OnlyFunctional != requisite.OnlyFunctional)
		{
			return false;
		}
		if (this.Count != requisite.Count)
		{
			return false;
		}
		if (this.IsDogtagRequired)
		{
			if (!requisite.IsDogtagRequired)
			{
				return false;
			}
			if (this.Level != requisite.Level)
			{
				return false;
			}
			if (this.Side != requisite.Side)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600AB5C RID: 43868 RVA: 0x004FF73C File Offset: 0x004FD93C
	public void Consume(GClass2571 requisite)
	{
		this.Quantity += requisite.Quantity;
		foreach (TradingItemReference tradingItemReference in requisite.PreparedItems)
		{
			if (!this.IsPreparedForTrade(tradingItemReference.Item))
			{
				this.PrepareItem(tradingItemReference.Item);
			}
		}
	}

	// Token: 0x0600AB5D RID: 43869 RVA: 0x004FF7B8 File Offset: 0x004FD9B8
	public bool IsPreparedForTrade(Item item)
	{
		GClass2571.Class2068 @class = new GClass2571.Class2068();
		@class.item = item;
		return this.PreparedItems.Any(new Func<TradingItemReference, bool>(@class.method_0));
	}

	// Token: 0x040089F5 RID: 35317
	[NonSerialized]
	public HashSet<IItemOwner> HashSet_0 = new HashSet<IItemOwner>();

	// Token: 0x040089F6 RID: 35318
	[CompilerGenerated]
	private Action<GClass2571> action_0;

	// Token: 0x040089F7 RID: 35319
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040089F8 RID: 35320
	public readonly Item RequiredItem;

	// Token: 0x040089F9 RID: 35321
	public readonly double Count;

	// Token: 0x040089FA RID: 35322
	public readonly int Level;

	// Token: 0x040089FB RID: 35323
	public readonly bool OnlyFunctional;

	// Token: 0x040089FC RID: 35324
	public readonly bool IsEncoded;

	// Token: 0x040089FD RID: 35325
	public readonly EDogtagExchangeSide Side;

	// Token: 0x040089FE RID: 35326
	public readonly List<TradingItemReference> PreparedItems = new List<TradingItemReference>();

	// Token: 0x040089FF RID: 35327
	[NonSerialized]
	public readonly BindableEvent PreparedChanged = new BindableEvent();

	// Token: 0x04008A00 RID: 35328
	[NonSerialized]
	public int Int_0;

	// Token: 0x02002EAE RID: 11950
	[CompilerGenerated]
	[Serializable]
	public class Class2065
	{
		// Token: 0x060136E3 RID: 79587 RVA: 0x0024B017 File Offset: 0x00249217
		public int method_0(TradingItemReference x)
		{
			return x.Count;
		}

		// Token: 0x060136E4 RID: 79588 RVA: 0x0024B01F File Offset: 0x0024921F
		public IItemOwner method_1(TradingItemReference itemRef)
		{
			return itemRef.Item.Owner;
		}

		// Token: 0x040102B2 RID: 66226
		public static readonly GClass2571.Class2065 class2065_0 = new GClass2571.Class2065();

		// Token: 0x040102B3 RID: 66227
		public static Func<TradingItemReference, int> func_0;

		// Token: 0x040102B4 RID: 66228
		public static Func<TradingItemReference, IItemOwner> func_1;
	}

	// Token: 0x02002EAF RID: 11951
	[CompilerGenerated]
	public class Class2066
	{
		// Token: 0x060136E6 RID: 79590 RVA: 0x0024B034 File Offset: 0x00249234
		public bool method_0(TradingItemReference itemRef)
		{
			return itemRef.Item == this.item;
		}

		// Token: 0x040102B5 RID: 66229
		public Item item;
	}

	// Token: 0x02002EB0 RID: 11952
	[CompilerGenerated]
	public class Class2067
	{
		// Token: 0x060136E8 RID: 79592 RVA: 0x0024B04C File Offset: 0x0024924C
		public bool method_0(TradingItemReference itemReference)
		{
			return itemReference.Item.Id == this.item.Id;
		}

		// Token: 0x040102B6 RID: 66230
		public Item item;
	}

	// Token: 0x02002EB1 RID: 11953
	[CompilerGenerated]
	public class Class2068
	{
		// Token: 0x060136EA RID: 79594 RVA: 0x0024B071 File Offset: 0x00249271
		public bool method_0(TradingItemReference itemReference)
		{
			return itemReference.Item.Id == this.item.Id;
		}

		// Token: 0x040102B7 RID: 66231
		public Item item;
	}
}
