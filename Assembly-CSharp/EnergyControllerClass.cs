using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020013A2 RID: 5026
public class EnergyControllerClass : GInterface229, GInterface252
{
	// Token: 0x14000258 RID: 600
	// (add) Token: 0x0600A094 RID: 41108 RVA: 0x004E202C File Offset: 0x004E022C
	// (remove) Token: 0x0600A095 RID: 41109 RVA: 0x004E2064 File Offset: 0x004E0264
	public event Action<bool> OnEnergyGenerationChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170017AA RID: 6058
	// (get) Token: 0x0600A096 RID: 41110 RVA: 0x001E2C53 File Offset: 0x001E0E53
	// (set) Token: 0x0600A097 RID: 41111 RVA: 0x001E2C5B File Offset: 0x001E0E5B
	public bool IsEnergyGenerationOn
	{
		get
		{
			return this.Bool_2;
		}
		set
		{
			if (this.Bool_2 == value)
			{
				return;
			}
			this.Bool_2 = value;
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(value);
		}
	}

	// Token: 0x0600A098 RID: 41112 RVA: 0x004E209C File Offset: 0x004E029C
	public void AddGenerator(GInterface244 generator, bool switchedOn)
	{
		this.List_0.Add(generator);
		generator.OnWorkingStateChanged += this.method_0;
		generator.SetSwitchedStatus(this.Bool_0);
		bool isEnergyGenerationOn = this.IsEnergyGenerationOn;
		this.method_1(this.List_0.Any(new Func<GInterface244, bool>(EnergyControllerClass.Class1891.class1891_0.method_0)), switchedOn);
		if (isEnergyGenerationOn == this.IsEnergyGenerationOn)
		{
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(isEnergyGenerationOn);
		}
	}

	// Token: 0x0600A099 RID: 41113 RVA: 0x001E2C7F File Offset: 0x001E0E7F
	public void method_0(GInterface244 generator, bool isWorking)
	{
		this.method_1(this.List_0.Any(new Func<GInterface244, bool>(EnergyControllerClass.Class1891.class1891_0.method_1)), this.Bool_0);
	}

	// Token: 0x0600A09A RID: 41114 RVA: 0x004E2128 File Offset: 0x004E0328
	public void Start(float profileDecayTime)
	{
		foreach (GInterface252 ginterface in this.List_0)
		{
			if (ginterface != null)
			{
				ginterface.Start(profileDecayTime);
			}
		}
	}

	// Token: 0x0600A09B RID: 41115 RVA: 0x004E2180 File Offset: 0x004E0380
	public void Update(float deltaTime)
	{
		if (this.Bool_0 && !this.Bool_3)
		{
			bool flag = true;
			foreach (GInterface244 ginterface in this.List_0)
			{
				flag &= ginterface.Work(deltaTime);
			}
			this.method_1(flag, this.Bool_0);
			return;
		}
	}

	// Token: 0x0600A09C RID: 41116 RVA: 0x004E21F8 File Offset: 0x004E03F8
	public void SetSwitchedStatus(bool isOn)
	{
		this.method_1(this.Bool_1, isOn);
		foreach (GInterface244 ginterface in this.List_0)
		{
			ginterface.SetSwitchedStatus(isOn);
		}
	}

	// Token: 0x0600A09D RID: 41117 RVA: 0x004E2258 File Offset: 0x004E0458
	public void method_1(bool hasFuel, bool switchedOn)
	{
		if (this.Bool_3)
		{
			return;
		}
		if (this.Bool_1 == hasFuel && this.Bool_0 == switchedOn)
		{
			return;
		}
		this.Bool_1 = hasFuel;
		this.Bool_0 = switchedOn;
		this.IsEnergyGenerationOn = (this.Bool_1 && this.Bool_0);
	}

	// Token: 0x0600A09E RID: 41118 RVA: 0x001E2CB7 File Offset: 0x001E0EB7
	public void SetInfinityGeneration(bool isInfinity)
	{
		this.Bool_3 = isInfinity;
		if (isInfinity)
		{
			this.IsEnergyGenerationOn = true;
			return;
		}
		this.IsEnergyGenerationOn = (this.Bool_1 && this.Bool_0);
	}

	// Token: 0x0600A09F RID: 41119 RVA: 0x004E22A8 File Offset: 0x004E04A8
	public void Dispose()
	{
		foreach (GInterface244 ginterface in this.List_0)
		{
			ginterface.OnWorkingStateChanged -= this.method_0;
		}
		this.List_0.Clear();
	}

	// Token: 0x0400830A RID: 33546
	[NonSerialized]
	public List<GInterface244> List_0 = new List<GInterface244>();

	// Token: 0x0400830B RID: 33547
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x0400830C RID: 33548
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x0400830D RID: 33549
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400830E RID: 33550
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400830F RID: 33551
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x02002D47 RID: 11591
	[CompilerGenerated]
	[Serializable]
	public class Class1891
	{
		// Token: 0x0601332F RID: 78639 RVA: 0x002486F2 File Offset: 0x002468F2
		public bool method_0(GInterface244 registeredGenerator)
		{
			return registeredGenerator.IsWorking;
		}

		// Token: 0x06013330 RID: 78640 RVA: 0x002486FA File Offset: 0x002468FA
		public bool method_1(GInterface244 registeredGenerator)
		{
			return registeredGenerator.IsWorking;
		}

		// Token: 0x0400FD17 RID: 64791
		public static readonly EnergyControllerClass.Class1891 class1891_0 = new EnergyControllerClass.Class1891();

		// Token: 0x0400FD18 RID: 64792
		public static Func<GInterface244, bool> func_0;

		// Token: 0x0400FD19 RID: 64793
		public static Func<GInterface244, bool> func_1;
	}
}
