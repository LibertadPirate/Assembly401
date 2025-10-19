using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using JetBrains.Annotations;

// Token: 0x0200211A RID: 8474
public abstract class GClass1634<T> : GClass1628<T>, IDisposable where T : IConditional
{
	// Token: 0x060108F8 RID: 67832 RVA: 0x0022C54A File Offset: 0x0022A74A
	public GClass1634(string profileId, EPlayerSide profileSide, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters)
	{
		this.String_0 = profileId;
		this.EplayerSide_0 = profileSide;
		this.Dictionary_0 = conditionCounters;
	}

	// Token: 0x060108F9 RID: 67833
	public abstract void LoadAll();

	// Token: 0x060108FA RID: 67834
	public abstract void RemoveConditionalsWithoutTemplate();

	// Token: 0x060108FB RID: 67835 RVA: 0x00631378 File Offset: 0x0062F578
	[CanBeNull]
	public T GetConditional(string id)
	{
		GClass1634<T>.Class3543 @class = new GClass1634<T>.Class3543();
		@class.id = id;
		return this.FirstOrDefault(new Func<T, bool>(@class.method_0));
	}

	// Token: 0x060108FC RID: 67836 RVA: 0x006313A4 File Offset: 0x0062F5A4
	[CanBeNull]
	public T GetConditional(int id)
	{
		GClass1634<T>.Class3544 @class = new GClass1634<T>.Class3544();
		@class.id = id;
		return this.FirstOrDefault(new Func<T, bool>(@class.method_0));
	}

	// Token: 0x060108FD RID: 67837 RVA: 0x006313D0 File Offset: 0x0062F5D0
	public void ResetNullableConditions()
	{
		foreach (T t in this)
		{
			t.ConditionCountersManager.ResetNullableConditions();
		}
	}

	// Token: 0x060108FE RID: 67838 RVA: 0x00631424 File Offset: 0x0062F624
	public void TestConditions(int valueToAdd, params GStruct458[] checks)
	{
		foreach (T t in this)
		{
			if (t.PlayerSide.CheckSide(this.EplayerSide_0))
			{
				t.ConditionCountersManager.Test(valueToAdd, checks);
			}
		}
	}

	// Token: 0x060108FF RID: 67839
	public abstract void Dispose();

	// Token: 0x0400CBC3 RID: 52163
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CBC4 RID: 52164
	[NonSerialized]
	public EPlayerSide EplayerSide_0;

	// Token: 0x0400CBC5 RID: 52165
	[NonSerialized]
	public Dictionary<MongoID, TaskConditionCounterClass> Dictionary_0;

	// Token: 0x02003883 RID: 14467
	[CompilerGenerated]
	public class Class3543
	{
		// Token: 0x0601583B RID: 88123 RVA: 0x002620FE File Offset: 0x002602FE
		public bool method_0(T conditional)
		{
			return conditional.Id == this.id;
		}

		// Token: 0x04012465 RID: 74853
		public string id;
	}

	// Token: 0x02003884 RID: 14468
	[CompilerGenerated]
	public class Class3544
	{
		// Token: 0x0601583D RID: 88125 RVA: 0x00262120 File Offset: 0x00260320
		public bool method_0(T conditional)
		{
			return conditional.Id.GetHashCode() == this.id;
		}

		// Token: 0x04012466 RID: 74854
		public int id;
	}
}
