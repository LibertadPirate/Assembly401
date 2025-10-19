using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Trading;

// Token: 0x0200150F RID: 5391
public class GClass2570
{
	// Token: 0x14000290 RID: 656
	// (add) Token: 0x0600AB43 RID: 43843 RVA: 0x004FEFF4 File Offset: 0x004FD1F4
	// (remove) Token: 0x0600AB44 RID: 43844 RVA: 0x004FF02C File Offset: 0x004FD22C
	public event Action OnReadyStatusChanged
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

	// Token: 0x170019F5 RID: 6645
	// (get) Token: 0x0600AB45 RID: 43845 RVA: 0x001EA050 File Offset: 0x001E8250
	// (set) Token: 0x0600AB46 RID: 43846 RVA: 0x001EA058 File Offset: 0x001E8258
	public bool Ready
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600AB47 RID: 43847 RVA: 0x001EA07B File Offset: 0x001E827B
	public GClass2570(ITraderInteractions session)
	{
		this.ITraderInteractions = session;
		this.method_0().HandleExceptions();
	}

	// Token: 0x0600AB48 RID: 43848 RVA: 0x004FF064 File Offset: 0x004FD264
	public Task method_0()
	{
		GClass2570.Struct777 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2570_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2570.Struct777>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AB49 RID: 43849 RVA: 0x004FF0A8 File Offset: 0x004FD2A8
	public Task<bool> SellItems(IEnumerable<Item> items, int price)
	{
		GClass2570.Class2064 @class = new GClass2570.Class2064();
		@class.source = new TaskCompletionSource<bool>();
		this.ITraderInteractions.ConfirmSell(this.TraderClass.Settings.Id, items.Select(new Func<Item, TradingItemReference>(GClass2570.Class2063.class2063_0.method_1)).ToArray<TradingItemReference>(), price, new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x040089F0 RID: 35312
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040089F1 RID: 35313
	[NonSerialized]
	public ITraderInteractions ITraderInteractions;

	// Token: 0x040089F2 RID: 35314
	[NonSerialized]
	public TraderClass TraderClass;

	// Token: 0x040089F3 RID: 35315
	[NonSerialized]
	public TraderAssortmentControllerClass TraderAssortmentControllerClass;

	// Token: 0x040089F4 RID: 35316
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002EAB RID: 11947
	[CompilerGenerated]
	[Serializable]
	public class Class2063
	{
		// Token: 0x060136DB RID: 79579 RVA: 0x0024AFCD File Offset: 0x002491CD
		public bool method_0(TraderClass trader)
		{
			return trader.Settings.BuyerUp;
		}

		// Token: 0x060136DC RID: 79580 RVA: 0x006C9084 File Offset: 0x006C7284
		public TradingItemReference method_1(Item x)
		{
			return new TradingItemReference
			{
				Item = x,
				Count = x.StackObjectsCount
			};
		}

		// Token: 0x040102AA RID: 66218
		public static readonly GClass2570.Class2063 class2063_0 = new GClass2570.Class2063();

		// Token: 0x040102AB RID: 66219
		public static Func<TraderClass, bool> func_0;

		// Token: 0x040102AC RID: 66220
		public static Func<Item, TradingItemReference> func_1;
	}

	// Token: 0x02002EAC RID: 11948
	[CompilerGenerated]
	public class Class2064
	{
		// Token: 0x060136DE RID: 79582 RVA: 0x0024AFE2 File Offset: 0x002491E2
		public void method_0(IResult result)
		{
			this.source.SetResult(result.Succeed);
		}

		// Token: 0x040102AD RID: 66221
		public TaskCompletionSource<bool> source;
	}
}
