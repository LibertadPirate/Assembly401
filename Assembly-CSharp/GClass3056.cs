using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.HealthSystem;

// Token: 0x02001833 RID: 6195
public class GClass3056
{
	// Token: 0x17001F12 RID: 7954
	// (get) Token: 0x0600C381 RID: 50049 RVA: 0x001F93AE File Offset: 0x001F75AE
	public bool Critical { get; }

	// Token: 0x14000346 RID: 838
	// (add) Token: 0x0600C382 RID: 50050 RVA: 0x00547A88 File Offset: 0x00545C88
	// (remove) Token: 0x0600C383 RID: 50051 RVA: 0x00547AC0 File Offset: 0x00545CC0
	public event Action OnBuffsUpdated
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

	// Token: 0x17001F13 RID: 7955
	// (get) Token: 0x0600C384 RID: 50052 RVA: 0x001F93B6 File Offset: 0x001F75B6
	public float TimeLeft
	{
		get
		{
			return this.OverallDuration - this.WholeTime();
		}
	}

	// Token: 0x0600C385 RID: 50053 RVA: 0x00547AF8 File Offset: 0x00545CF8
	public GClass3056(IEffect effect, bool exactTime, List<GClass3054> buffs)
	{
		GClass3056.Class2256 @class = new GClass3056.Class2256();
		@class.effect = effect;
		base..ctor();
		this.Type = @class.effect.Type;
		this.WholeTime = new Func<float>(@class.method_0);
		this.OverallDuration = @class.effect.OverallDuration;
		this.EffectState = new Func<EEffectState>(@class.method_1);
		this.Critical = @class.effect.Critical;
		this.BuffType = ((@class.effect is GInterface331) ? GClass3056.EBuffType.Stackable : GClass3056.EBuffType.Regular);
		this.ExactTime = exactTime;
		this.Buffs = buffs;
		GInterface337 ginterface = @class.effect as GInterface337;
		if (ginterface != null)
		{
			this.HiddenByOtherEffectsAllOverBodyPart = ginterface.HiddenByTypes;
		}
	}

	// Token: 0x0600C386 RID: 50054 RVA: 0x00547BCC File Offset: 0x00545DCC
	public GClass3056(GInterface377 stimulator, Type buffType, List<GClass3054> buffs)
	{
		GClass3056.Class2257 @class = new GClass3056.Class2257();
		@class.stimulator = stimulator;
		base..ctor();
		this.Type = buffType;
		this.WholeTime = new Func<float>(@class.method_0);
		this.OverallDuration = @class.stimulator.OverallDuration;
		this.EffectState = new Func<EEffectState>(@class.method_1);
		this.BuffType = GClass3056.EBuffType.Stimulant;
		this.Buffs = buffs;
	}

	// Token: 0x0600C387 RID: 50055 RVA: 0x00547C54 File Offset: 0x00545E54
	public void Add(GClass3055 description)
	{
		GClass3056.Class2258 @class = new GClass3056.Class2258();
		@class.description = description;
		GClass3054 gclass = this.Buffs.FirstOrDefault(new Func<GClass3054, bool>(@class.method_0));
		if (gclass != null)
		{
			this.Buffs.Remove(gclass);
		}
		this.Buffs.Add(@class.description);
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600C388 RID: 50056 RVA: 0x001F93CA File Offset: 0x001F75CA
	public void Replace(List<GClass3054> newBuffs)
	{
		this.Buffs.Clear();
		this.Buffs.AddRange(newBuffs);
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600C389 RID: 50057 RVA: 0x00547CB8 File Offset: 0x00545EB8
	public void Remove(string name)
	{
		GClass3056.Class2259 @class = new GClass3056.Class2259();
		@class.name = name;
		this.Buffs.Remove(this.Buffs.FirstOrDefault(new Func<GClass3054, bool>(@class.method_0)));
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600C38A RID: 50058 RVA: 0x001F93F3 File Offset: 0x001F75F3
	public void InvokeInternalBuffChange()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x04009AA5 RID: 39589
	public Type Type;

	// Token: 0x04009AA6 RID: 39590
	public List<GClass3054> Buffs = new List<GClass3054>();

	// Token: 0x04009AA7 RID: 39591
	public float OverallDuration;

	// Token: 0x04009AA8 RID: 39592
	public Func<float> WholeTime;

	// Token: 0x04009AA9 RID: 39593
	public Func<EEffectState> EffectState;

	// Token: 0x04009AAA RID: 39594
	public GClass3056.EBuffType BuffType;

	// Token: 0x04009AAB RID: 39595
	public bool ExactTime = true;

	// Token: 0x04009AAC RID: 39596
	public Type[] HiddenByOtherEffectsAllOverBodyPart = Array.Empty<Type>();

	// Token: 0x04009AAD RID: 39597
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009AAE RID: 39598
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x020030A2 RID: 12450
	public enum EBuffType
	{
		// Token: 0x0401086F RID: 67695
		Regular,
		// Token: 0x04010870 RID: 67696
		Stackable,
		// Token: 0x04010871 RID: 67697
		Stimulant
	}

	// Token: 0x020030A3 RID: 12451
	[CompilerGenerated]
	public class Class2256
	{
		// Token: 0x06013D52 RID: 81234 RVA: 0x0024F4A6 File Offset: 0x0024D6A6
		public float method_0()
		{
			return this.effect.WholeTime;
		}

		// Token: 0x06013D53 RID: 81235 RVA: 0x0024F4B3 File Offset: 0x0024D6B3
		public EEffectState method_1()
		{
			return this.effect.State;
		}

		// Token: 0x04010872 RID: 67698
		public IEffect effect;
	}

	// Token: 0x020030A4 RID: 12452
	[CompilerGenerated]
	public class Class2257
	{
		// Token: 0x06013D55 RID: 81237 RVA: 0x0024F4C8 File Offset: 0x0024D6C8
		public float method_0()
		{
			return this.stimulator.WholeTime;
		}

		// Token: 0x06013D56 RID: 81238 RVA: 0x0024F4D5 File Offset: 0x0024D6D5
		public EEffectState method_1()
		{
			return this.stimulator.State;
		}

		// Token: 0x04010873 RID: 67699
		public GInterface377 stimulator;
	}

	// Token: 0x020030A5 RID: 12453
	[CompilerGenerated]
	public class Class2258
	{
		// Token: 0x06013D58 RID: 81240 RVA: 0x0024F4EA File Offset: 0x0024D6EA
		public bool method_0(GClass3054 x)
		{
			return x.Text == this.description.Text;
		}

		// Token: 0x04010874 RID: 67700
		public GClass3055 description;
	}

	// Token: 0x020030A6 RID: 12454
	[CompilerGenerated]
	public class Class2259
	{
		// Token: 0x06013D5A RID: 81242 RVA: 0x0024F50A File Offset: 0x0024D70A
		public bool method_0(GClass3054 x)
		{
			return x.Text == this.name;
		}

		// Token: 0x04010875 RID: 67701
		public string name;
	}
}
