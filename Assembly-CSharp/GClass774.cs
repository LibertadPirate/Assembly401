using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000628 RID: 1576
public class GClass774
{
	// Token: 0x17000887 RID: 2183
	// (get) Token: 0x060034DF RID: 13535 RVA: 0x00199FE5 File Offset: 0x001981E5
	// (set) Token: 0x060034E0 RID: 13536 RVA: 0x00199FED File Offset: 0x001981ED
	public float BuffRestoration { get; set; }

	// Token: 0x17000888 RID: 2184
	// (get) Token: 0x060034E1 RID: 13537 RVA: 0x00199FF6 File Offset: 0x001981F6
	// (set) Token: 0x060034E2 RID: 13538 RVA: 0x00199FFE File Offset: 0x001981FE
	public float Multiplier { get; set; } = 1f;

	// Token: 0x140000A3 RID: 163
	// (add) Token: 0x060034E3 RID: 13539 RVA: 0x003416DC File Offset: 0x0033F8DC
	// (remove) Token: 0x060034E4 RID: 13540 RVA: 0x00341714 File Offset: 0x0033F914
	public event Action OnExpired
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

	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x060034E5 RID: 13541 RVA: 0x0034174C File Offset: 0x0033F94C
	// (remove) Token: 0x060034E6 RID: 13542 RVA: 0x00341784 File Offset: 0x0033F984
	public event Action OnThresholdPass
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

	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x060034E7 RID: 13543 RVA: 0x003417BC File Offset: 0x0033F9BC
	// (remove) Token: 0x060034E8 RID: 13544 RVA: 0x003417F4 File Offset: 0x0033F9F4
	public event Action OnChanged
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

	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x060034E9 RID: 13545 RVA: 0x0034182C File Offset: 0x0033FA2C
	// (remove) Token: 0x060034EA RID: 13546 RVA: 0x00341864 File Offset: 0x0033FA64
	public event Action OnValueChanged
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

	// Token: 0x17000889 RID: 2185
	// (get) Token: 0x060034EB RID: 13547 RVA: 0x0019A007 File Offset: 0x00198207
	public float NormalValue
	{
		get
		{
			return this.Current / this.TotalCapacity;
		}
	}

	// Token: 0x1700088A RID: 2186
	// (get) Token: 0x060034EC RID: 13548 RVA: 0x0019A01B File Offset: 0x0019821B
	// (set) Token: 0x060034ED RID: 13549 RVA: 0x0019A023 File Offset: 0x00198223
	public bool ForceMode
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			this.DisableRestoration = 0f;
		}
	}

	// Token: 0x1700088B RID: 2187
	// (get) Token: 0x060034EE RID: 13550 RVA: 0x0019A037 File Offset: 0x00198237
	public float Single_0
	{
		get
		{
			return 1f - this.NormalValue;
		}
	}

	// Token: 0x1700088C RID: 2188
	// (get) Token: 0x060034EF RID: 13551 RVA: 0x0019A045 File Offset: 0x00198245
	public bool Exhausted
	{
		get
		{
			return this.Current < 15f;
		}
	}

	// Token: 0x060034F0 RID: 13552 RVA: 0x0034189C File Offset: 0x0033FA9C
	public GClass774(GClass848<float> capacityFunc, GClass848<float> restorationFunc)
	{
		this.TotalCapacity = capacityFunc;
		this.SelfRestoration = restorationFunc;
		this.Consumptions.ItemsChanged.Bind(new Action(this.InvokeChangedAction));
		this.Current = this.TotalCapacity;
	}

	// Token: 0x060034F1 RID: 13553 RVA: 0x0019A054 File Offset: 0x00198254
	public void InvokeChangedAction()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060034F2 RID: 13554 RVA: 0x00341904 File Offset: 0x0033FB04
	public float Consume(PlayerPhysicalClass.GClass773 consumption, bool fromDamage = false)
	{
		if (this.Multiplier <= 0f)
		{
			return this.Current;
		}
		float result = 0f;
		if (!this.ForceMode)
		{
			float current = this.Current;
			float num = consumption.Delta.Value * this.Multiplier;
			result = Mathf.Max(0f, num - this.Current);
			this.Current -= num;
			if (this.Current < 0f && !fromDamage)
			{
				this.Overuse -= this.Current;
			}
			this.Current = Mathf.Max(this.Current, 0f);
			if (num > 0f)
			{
				Action action = this.action_3;
				if (action != null)
				{
					action();
				}
				if (!consumption.AllowsRestoration)
				{
					this.DisableRestoration = Time.time + consumption.Downtime + this.Single_0;
				}
				if (this.Current < 15f ^ current < 15f)
				{
					Action action2 = this.action_1;
					if (action2 != null)
					{
						action2();
					}
				}
				if (this.Current <= 0f)
				{
					this.HandleExpiration();
				}
			}
		}
		this.InvokeChangedAction();
		return result;
	}

	// Token: 0x060034F3 RID: 13555 RVA: 0x00341A28 File Offset: 0x0033FC28
	public Action AddConsumption(PlayerPhysicalClass.GClass773 consumption)
	{
		GClass774.Class437 @class = new GClass774.Class437();
		@class.gclass774_0 = this;
		@class.consumption = consumption;
		if (!this.Consumptions.Contains(@class.consumption))
		{
			this.Consumptions.Add(@class.consumption);
			return new Action(@class.method_0);
		}
		return null;
	}

	// Token: 0x060034F4 RID: 13556 RVA: 0x0019A066 File Offset: 0x00198266
	public void RemoveConsumption(PlayerPhysicalClass.GClass773 consumption)
	{
		this.Consumptions.Remove(consumption);
	}

	// Token: 0x060034F5 RID: 13557 RVA: 0x0019A075 File Offset: 0x00198275
	public void HandleExpiration()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060034F6 RID: 13558 RVA: 0x00341A7C File Offset: 0x0033FC7C
	public void Process(float dt)
	{
		if (this.Multiplier <= 0f)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		float current = this.Current;
		if (!this.ForceMode)
		{
			for (int i = 0; i < this.Consumptions.Count; i++)
			{
				PlayerPhysicalClass.GClass773 gclass = this.Consumptions[i];
				num += gclass.Delta;
				bool flag2 = gclass.Delta > 0f && !gclass.AllowsRestoration;
				flag = (flag || flag2);
				if (flag2)
				{
					num2 = Mathf.Max(num2, gclass.Downtime);
				}
			}
		}
		if (flag)
		{
			this.DisableRestoration = Time.time + num2 + this.Single_0;
			this.DisableRestoration = Time.time + num2 + this.Single_0;
		}
		if (num > 0f)
		{
			this.Current -= num * dt * this.Multiplier;
			if (this.Current < 0f)
			{
				this.Overuse -= this.Current;
			}
			this.Current = Mathf.Max(this.Current, 0f);
			if (Mathf.Approximately(this.Current, 0f))
			{
				this.HandleExpiration();
			}
		}
		GClass848<float> totalCapacity = this.TotalCapacity;
		if (this.Current < totalCapacity)
		{
			this.Current += this.BuffRestoration * dt;
			if (Time.time > this.DisableRestoration)
			{
				float num3 = this.SelfRestoration * dt * this.Multiplier;
				this.Current += num3;
				this.Current = Mathf.Min(this.Current, totalCapacity);
				this.Overuse = 0f;
			}
		}
		if (this.Current > totalCapacity)
		{
			this.Current = Mathf.Clamp(this.Current, 0f, totalCapacity);
		}
		if (this.Int_0 != (int)this.Current)
		{
			this.Int_0 = (int)this.Current;
			Action action = this.action_3;
			if (action != null)
			{
				action();
			}
			if (this.Current < 15f ^ current < 15f)
			{
				Action action2 = this.action_1;
				if (action2 == null)
				{
					return;
				}
				action2();
			}
		}
	}

	// Token: 0x060034F7 RID: 13559 RVA: 0x0019A087 File Offset: 0x00198287
	public bool CanAdd(PlayerPhysicalClass.GClass773 consumption)
	{
		return this.ForceMode || (this.Current > consumption.StartThreshold && (consumption.Availability == null || consumption.Availability));
	}

	// Token: 0x060034F8 RID: 13560 RVA: 0x00341CC0 File Offset: 0x0033FEC0
	public void UpdateStamina(float stamina)
	{
		float current = this.Current;
		if (Math.Abs(current - stamina) < 1f)
		{
			return;
		}
		this.Current = stamina;
		Action action = this.action_3;
		if (action != null)
		{
			action();
		}
		if (this.Current < 15f ^ current < 15f)
		{
			Action action2 = this.action_1;
			if (action2 != null)
			{
				action2();
			}
		}
		this.InvokeChangedAction();
	}

	// Token: 0x0400290D RID: 10509
	public const float EXHAUSTED_THRESHOLD = 15f;

	// Token: 0x0400290E RID: 10510
	public float Current;

	// Token: 0x0400290F RID: 10511
	public float Overuse;

	// Token: 0x04002910 RID: 10512
	public readonly GClass848<float> TotalCapacity;

	// Token: 0x04002911 RID: 10513
	public readonly GClass848<float> SelfRestoration;

	// Token: 0x04002912 RID: 10514
	public float DisableRestoration;

	// Token: 0x04002913 RID: 10515
	public GClass1628<PlayerPhysicalClass.GClass773> Consumptions = new GClass1628<PlayerPhysicalClass.GClass773>();

	// Token: 0x04002914 RID: 10516
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002915 RID: 10517
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002916 RID: 10518
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04002917 RID: 10519
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04002918 RID: 10520
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04002919 RID: 10521
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x0400291A RID: 10522
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400291B RID: 10523
	[NonSerialized]
	public int Int_0;

	// Token: 0x020023E1 RID: 9185
	[CompilerGenerated]
	public class Class437
	{
		// Token: 0x0601128F RID: 70287 RVA: 0x002326C5 File Offset: 0x002308C5
		public void method_0()
		{
			this.gclass774_0.RemoveConsumption(this.consumption);
		}

		// Token: 0x0400D5DD RID: 54749
		public GClass774 gclass774_0;

		// Token: 0x0400D5DE RID: 54750
		public PlayerPhysicalClass.GClass773 consumption;
	}
}
