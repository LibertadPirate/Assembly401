using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200153B RID: 5435
public class GClass2597
{
	// Token: 0x140002A4 RID: 676
	// (add) Token: 0x0600AC92 RID: 44178 RVA: 0x00503358 File Offset: 0x00501558
	// (remove) Token: 0x0600AC93 RID: 44179 RVA: 0x00503390 File Offset: 0x00501590
	public event Action SearchStopped
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002A5 RID: 677
	// (add) Token: 0x0600AC94 RID: 44180 RVA: 0x005033C8 File Offset: 0x005015C8
	// (remove) Token: 0x0600AC95 RID: 44181 RVA: 0x00503400 File Offset: 0x00501600
	public event Action<CompoundItem> SearchComplete
	{
		[CompilerGenerated]
		add
		{
			Action<CompoundItem> action = this.action_1;
			Action<CompoundItem> action2;
			do
			{
				action2 = action;
				Action<CompoundItem> value2 = (Action<CompoundItem>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<CompoundItem>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<CompoundItem> action = this.action_1;
			Action<CompoundItem> action2;
			do
			{
				action2 = action;
				Action<CompoundItem> value2 = (Action<CompoundItem>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<CompoundItem>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001A35 RID: 6709
	// (set) Token: 0x0600AC96 RID: 44182 RVA: 0x001EAB2E File Offset: 0x001E8D2E
	public bool Boolean_0
	{
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			this.GameObject_0.SetActive(value);
		}
	}

	// Token: 0x17001A36 RID: 6710
	// (get) Token: 0x0600AC97 RID: 44183 RVA: 0x001EAB4D File Offset: 0x001E8D4D
	// (set) Token: 0x0600AC98 RID: 44184 RVA: 0x001EAB55 File Offset: 0x001E8D55
	public bool IsSearchActive { get; set; }

	// Token: 0x0600AC99 RID: 44185 RVA: 0x00503438 File Offset: 0x00501638
	public GClass2597(ItemFactoryClass itemFactory, GameObject loader)
	{
		this.GameObject_0 = loader;
		this.StashItemClass = itemFactory.CreateFakeStash(null);
		this.List_0 = itemFactory.CreateAllItemsEver().ToList<Item>();
		new TraderControllerClass(this.StashItemClass, "fake stash", "fake name", false, EOwnerType.Profile);
	}

	// Token: 0x0600AC9A RID: 44186 RVA: 0x00503490 File Offset: 0x00501690
	public Task Search(string searchText)
	{
		GClass2597.Struct789 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2597_0 = this;
		@struct.searchText = searchText;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2597.Struct789>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AC9B RID: 44187 RVA: 0x005034DC File Offset: 0x005016DC
	public void Stop(bool silent = false)
	{
		if (!this.IsSearchActive)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		this.CancellationTokenSource_0 = null;
		this.Boolean_0 = false;
		this.IsSearchActive = false;
		if (!silent)
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x04008ACD RID: 35533
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04008ACE RID: 35534
	[CompilerGenerated]
	private Action<CompoundItem> action_1;

	// Token: 0x04008ACF RID: 35535
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04008AD0 RID: 35536
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04008AD1 RID: 35537
	[NonSerialized]
	public List<Item> List_0;

	// Token: 0x04008AD2 RID: 35538
	[NonSerialized]
	public StashItemClass StashItemClass;

	// Token: 0x04008AD3 RID: 35539
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008AD4 RID: 35540
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002ED0 RID: 11984
	[CompilerGenerated]
	public class Class2083
	{
		// Token: 0x06013758 RID: 79704 RVA: 0x006CAD20 File Offset: 0x006C8F20
		public void method_0()
		{
			this.gclass2597_0.StashItemClass.Grids[0] = new StashGridClass("searchGrid" + Guid.NewGuid().ToString(), 8, 1, true, Array.Empty<ItemFilter>(), this.gclass2597_0.StashItemClass);
			IEnumerable<Item> list_ = this.gclass2597_0.List_0;
			Func<Item, bool> predicate;
			if ((predicate = this.func_0) == null)
			{
				predicate = (this.func_0 = new Func<Item, bool>(this.method_1));
			}
			foreach (Item item in list_.Where(predicate).Distinct<Item>())
			{
				item.CurrentAddress = null;
				item.StackObjectsCount = item.StackMaxSize;
				this.token.ThrowIfCancellationRequested();
				this.gclass2597_0.StashItemClass.Grid.AddAnywhere(item, EErrorHandlingType.Log);
			}
		}

		// Token: 0x06013759 RID: 79705 RVA: 0x0024B513 File Offset: 0x00249713
		public bool method_1(Item x)
		{
			return x.Prefab.path.ToLower().Contains(this.searchLower);
		}

		// Token: 0x04010336 RID: 66358
		public GClass2597 gclass2597_0;

		// Token: 0x04010337 RID: 66359
		public string searchLower;

		// Token: 0x04010338 RID: 66360
		public CancellationToken token;

		// Token: 0x04010339 RID: 66361
		public Func<Item, bool> func_0;
	}
}
