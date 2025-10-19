using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200139F RID: 5023
public class GClass2418
{
	// Token: 0x14000254 RID: 596
	// (add) Token: 0x0600A074 RID: 41076 RVA: 0x004E1900 File Offset: 0x004DFB00
	// (remove) Token: 0x0600A075 RID: 41077 RVA: 0x004E1938 File Offset: 0x004DFB38
	public event Action<Item, int> OnItemResourceEnded
	{
		[CompilerGenerated]
		add
		{
			Action<Item, int> action = this.action_0;
			Action<Item, int> action2;
			do
			{
				action2 = action;
				Action<Item, int> value2 = (Action<Item, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item, int> action = this.action_0;
			Action<Item, int> action2;
			do
			{
				action2 = action;
				Action<Item, int> value2 = (Action<Item, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000255 RID: 597
	// (add) Token: 0x0600A076 RID: 41078 RVA: 0x004E1970 File Offset: 0x004DFB70
	// (remove) Token: 0x0600A077 RID: 41079 RVA: 0x004E19A8 File Offset: 0x004DFBA8
	public event Action StateChanged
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

	// Token: 0x14000256 RID: 598
	// (add) Token: 0x0600A078 RID: 41080 RVA: 0x004E19E0 File Offset: 0x004DFBE0
	// (remove) Token: 0x0600A079 RID: 41081 RVA: 0x004E1A18 File Offset: 0x004DFC18
	public event Action BeforeResourceItemsChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000257 RID: 599
	// (add) Token: 0x0600A07A RID: 41082 RVA: 0x004E1A50 File Offset: 0x004DFC50
	// (remove) Token: 0x0600A07B RID: 41083 RVA: 0x004E1A88 File Offset: 0x004DFC88
	public event Action AfterResourceItemsChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700179F RID: 6047
	// (get) Token: 0x0600A07C RID: 41084 RVA: 0x001E2AF2 File Offset: 0x001E0CF2
	// (set) Token: 0x0600A07D RID: 41085 RVA: 0x001E2AFA File Offset: 0x001E0CFA
	public bool IsOn
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value && this.IsWorking == value)
			{
				return;
			}
			this.Bool_0 = value;
			this.IsWorking = (this.CanWork && value);
		}
	}

	// Token: 0x170017A0 RID: 6048
	// (get) Token: 0x0600A07E RID: 41086 RVA: 0x001E2B24 File Offset: 0x001E0D24
	// (set) Token: 0x0600A07F RID: 41087 RVA: 0x001E2B2C File Offset: 0x001E0D2C
	public float Consumption
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (Mathf.Abs(this.Float_0 - value) < Mathf.Epsilon)
			{
				return;
			}
			this.Float_0 = value;
			this.method_0();
		}
	}

	// Token: 0x170017A1 RID: 6049
	// (get) Token: 0x0600A080 RID: 41088 RVA: 0x001E2B50 File Offset: 0x001E0D50
	// (set) Token: 0x0600A081 RID: 41089 RVA: 0x001E2B58 File Offset: 0x001E0D58
	public float ConsumptionReduction
	{
		get
		{
			return this.Float_1;
		}
		set
		{
			if (Mathf.Abs(this.Float_1 - value) < Mathf.Epsilon)
			{
				return;
			}
			this.Float_1 = value;
			this.method_0();
		}
	}

	// Token: 0x170017A2 RID: 6050
	// (get) Token: 0x0600A082 RID: 41090 RVA: 0x001E2B7C File Offset: 0x001E0D7C
	public float ResultConsumption
	{
		get
		{
			return this.Consumption * (1f - this.ConsumptionReduction);
		}
	}

	// Token: 0x170017A3 RID: 6051
	// (get) Token: 0x0600A083 RID: 41091 RVA: 0x001E2B91 File Offset: 0x001E0D91
	// (set) Token: 0x0600A084 RID: 41092 RVA: 0x001E2B99 File Offset: 0x001E0D99
	public double TotalResourceCount { get; set; }

	// Token: 0x170017A4 RID: 6052
	// (get) Token: 0x0600A085 RID: 41093 RVA: 0x001E2BA2 File Offset: 0x001E0DA2
	// (set) Token: 0x0600A086 RID: 41094 RVA: 0x001E2BAA File Offset: 0x001E0DAA
	public double TotalResourceCountLeft { get; set; }

	// Token: 0x170017A5 RID: 6053
	// (get) Token: 0x0600A087 RID: 41095 RVA: 0x001E2BB3 File Offset: 0x001E0DB3
	// (set) Token: 0x0600A088 RID: 41096 RVA: 0x001E2BBB File Offset: 0x001E0DBB
	public BarterItemItemClass[] UsingItems { get; set; }

	// Token: 0x170017A6 RID: 6054
	// (get) Token: 0x0600A089 RID: 41097 RVA: 0x001E2BC4 File Offset: 0x001E0DC4
	// (set) Token: 0x0600A08A RID: 41098 RVA: 0x001E2BCC File Offset: 0x001E0DCC
	public GClass2420[] SupplyItems { get; set; }

	// Token: 0x170017A7 RID: 6055
	// (get) Token: 0x0600A08B RID: 41099 RVA: 0x001E2BD5 File Offset: 0x001E0DD5
	public bool CanWork
	{
		get
		{
			return this.TotalResourceCountLeft > (double)Mathf.Epsilon || this.Consumption < Mathf.Epsilon;
		}
	}

	// Token: 0x170017A8 RID: 6056
	// (get) Token: 0x0600A08C RID: 41100 RVA: 0x001E2BF4 File Offset: 0x001E0DF4
	public GClass2417 Timer { get; } = new GClass2417();

	// Token: 0x170017A9 RID: 6057
	// (get) Token: 0x0600A08D RID: 41101 RVA: 0x001E2BFC File Offset: 0x001E0DFC
	// (set) Token: 0x0600A08E RID: 41102 RVA: 0x001E2C04 File Offset: 0x001E0E04
	public bool IsWorking
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			if (this.Bool_1 == value)
			{
				return;
			}
			this.Bool_1 = value;
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
			this.method_0();
		}
	}

	// Token: 0x0600A08F RID: 41103 RVA: 0x004E1AC0 File Offset: 0x004DFCC0
	public void UpdateSlotsData(GClass1838 slots)
	{
		BarterItemItemClass[] usingItems = this.UsingItems;
		int? num = (usingItems != null) ? new int?(usingItems.Length) : null;
		int numberOfSlots = slots.NumberOfSlots;
		if (num.GetValueOrDefault() == numberOfSlots & num != null)
		{
			return;
		}
		BarterItemItemClass[] usingItems2 = this.UsingItems;
		GClass2420[] supplyItems = this.SupplyItems;
		this.UsingItems = new BarterItemItemClass[slots.NumberOfSlots];
		this.SupplyItems = new GClass2420[slots.NumberOfSlots];
		if (usingItems2 != null && usingItems2.Length != 0)
		{
			int num2 = 0;
			while (num2 < usingItems2.Length && num2 < this.UsingItems.Length)
			{
				this.UsingItems[num2] = usingItems2[num2];
				this.SupplyItems[num2] = supplyItems[num2];
				num2++;
			}
			return;
		}
	}

	// Token: 0x0600A090 RID: 41104 RVA: 0x004E1B78 File Offset: 0x004DFD78
	public void SetItems(BarterItemItemClass[] installedSupplies)
	{
		if (this.UsingItems == null || this.SupplyItems == null)
		{
			this.IsWorking = false;
			return;
		}
		Action action = this.action_2;
		if (action != null)
		{
			action();
		}
		bool flag = false;
		for (int i = 0; i < this.UsingItems.Length; i++)
		{
			if (installedSupplies.Length <= i)
			{
				this.UsingItems[i] = null;
				this.SupplyItems[i] = null;
			}
			else if (this.UsingItems[i] != installedSupplies[i])
			{
				this.UsingItems[i] = installedSupplies[i];
				if (this.UsingItems[i] != null)
				{
					ResourceComponent resourceHolderComponent = this.UsingItems[i].ResourceHolderComponent;
					float value = resourceHolderComponent.Value;
					this.SupplyItems[i] = new GClass2420
					{
						ItemId = this.UsingItems[i].Id,
						TemplateId = this.UsingItems[i].TemplateId,
						Resource = value,
						ChangeTime = EFTDateTimeClass.UtcNowUnixInt
					};
					flag |= (value > 0f || resourceHolderComponent.MaxResource <= 0f);
					if (value.IsZero() && this.Consumption.Positive())
					{
						Action<Item, int> action2 = this.action_0;
						if (action2 != null)
						{
							action2(this.UsingItems[i], i);
						}
					}
				}
				else
				{
					this.SupplyItems[i] = null;
				}
			}
			else if (this.UsingItems[i] != null)
			{
				ResourceComponent resourceHolderComponent2 = this.UsingItems[i].ResourceHolderComponent;
				float value2 = resourceHolderComponent2.Value;
				flag |= (value2 > 0f || resourceHolderComponent2.MaxResource <= 0f);
				if (value2.IsZero() && this.Consumption.Positive())
				{
					Action<Item, int> action3 = this.action_0;
					if (action3 != null)
					{
						action3(this.UsingItems[i], i);
					}
				}
			}
		}
		this.TotalResourceCountLeft = (double)this.SupplyItems.Sum(new Func<GClass2420, float>(GClass2418.Class1890.class1890_0.method_0));
		this.TotalResourceCount = (double)this.UsingItems.Sum(new Func<BarterItemItemClass, float>(GClass2418.Class1890.class1890_0.method_1));
		this.IsWorking = (this.IsOn && flag);
		this.method_0();
		Action action4 = this.action_3;
		if (action4 == null)
		{
			return;
		}
		action4();
	}

	// Token: 0x0600A091 RID: 41105 RVA: 0x004E1DD0 File Offset: 0x004DFFD0
	public bool Work(float deltaTime)
	{
		if (this.UsingItems == null || this.UsingItems.Length == 0 || !this.IsOn)
		{
			this.IsWorking = false;
			return false;
		}
		float resultConsumption = this.ResultConsumption;
		if (resultConsumption.ZeroOrNegative())
		{
			this.IsWorking = true;
			return true;
		}
		if (!this.TotalResourceCountLeft.Positive())
		{
			this.IsWorking = false;
			return false;
		}
		float num = resultConsumption * (float)this.Timer.TimeLeft;
		float num2 = (float)this.TotalResourceCountLeft - num;
		this.TotalResourceCountLeft = (double)num;
		for (int i = 0; i < this.UsingItems.Length; i++)
		{
			BarterItemItemClass barterItemItemClass = this.UsingItems[i];
			GClass2420 gclass = this.SupplyItems[i];
			if (barterItemItemClass != null && gclass != null && gclass.Resource > 0f)
			{
				if (num2 >= gclass.Resource)
				{
					num2 -= gclass.Resource;
					gclass.Resource = 0f;
				}
				float num3 = num;
				for (int j = i + 1; j < this.SupplyItems.Length; j++)
				{
					if (this.SupplyItems[j] != null)
					{
						num3 -= this.SupplyItems[j].Resource;
					}
				}
				gclass.Resource = num3;
				num2 = 0f;
				barterItemItemClass.ResourceHolderComponent.Value = gclass.Resource;
				if (barterItemItemClass.ResourceHolderComponent.Value.ZeroOrNegative())
				{
					Action<Item, int> action = this.action_0;
					if (action != null)
					{
						action(barterItemItemClass, i);
					}
				}
				if (num2 <= 0f)
				{
					break;
				}
			}
		}
		return this.IsWorking = num.Positive();
	}

	// Token: 0x0600A092 RID: 41106 RVA: 0x004E1F6C File Offset: 0x004E016C
	public void method_0()
	{
		if (this.IsWorking && this.ResultConsumption.Positive())
		{
			this.Timer.Start((int)(this.TotalResourceCountLeft / (double)this.ResultConsumption));
			HideoutClass.Class404.Instance.LogInfo("Consumption value: {0}", new object[]
			{
				this.ResultConsumption
			});
			HideoutClass.Class404.Instance.LogInfo("Time left: {0}", new object[]
			{
				this.Timer.TimeLeft
			});
			HideoutClass.Class404.Instance.LogInfo("Slots count: {0}", new object[]
			{
				this.UsingItems.Length
			});
			return;
		}
		this.Timer.Pause();
	}

	// Token: 0x040082F1 RID: 33521
	[CompilerGenerated]
	private Action<Item, int> action_0;

	// Token: 0x040082F2 RID: 33522
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040082F3 RID: 33523
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x040082F4 RID: 33524
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x040082F5 RID: 33525
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040082F6 RID: 33526
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040082F7 RID: 33527
	[NonSerialized]
	public float Float_0 = 1f;

	// Token: 0x040082F8 RID: 33528
	[NonSerialized]
	public float Float_1;

	// Token: 0x040082F9 RID: 33529
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;

	// Token: 0x040082FA RID: 33530
	[CompilerGenerated]
	[NonSerialized]
	public double Double_1;

	// Token: 0x040082FB RID: 33531
	[CompilerGenerated]
	[NonSerialized]
	public BarterItemItemClass[] Gclass3323_0;

	// Token: 0x040082FC RID: 33532
	[CompilerGenerated]
	[NonSerialized]
	public GClass2420[] Gclass2420_0;

	// Token: 0x040082FD RID: 33533
	[CompilerGenerated]
	[NonSerialized]
	public GClass2417 Gclass2417_0;

	// Token: 0x02002D46 RID: 11590
	[CompilerGenerated]
	[Serializable]
	public class Class1890
	{
		// Token: 0x0601332B RID: 78635 RVA: 0x002486CD File Offset: 0x002468CD
		public float method_0(GClass2420 supply)
		{
			if (supply == null)
			{
				return 0f;
			}
			return supply.Resource;
		}

		// Token: 0x0601332C RID: 78636 RVA: 0x006B8670 File Offset: 0x006B6870
		public float method_1(BarterItemItemClass item)
		{
			float? num;
			if (item == null)
			{
				num = null;
			}
			else
			{
				ResourceComponent resourceHolderComponent = item.ResourceHolderComponent;
				num = ((resourceHolderComponent != null) ? new float?(resourceHolderComponent.MaxResource) : null);
			}
			float? num2 = num;
			return num2.GetValueOrDefault();
		}

		// Token: 0x0400FD14 RID: 64788
		public static readonly GClass2418.Class1890 class1890_0 = new GClass2418.Class1890();

		// Token: 0x0400FD15 RID: 64789
		public static Func<GClass2420, float> func_0;

		// Token: 0x0400FD16 RID: 64790
		public static Func<BarterItemItemClass, float> func_1;
	}
}
