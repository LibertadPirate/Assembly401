using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Quests;
using JetBrains.Annotations;

// Token: 0x02002137 RID: 8503
public class GClass1631 : GClass1630<Condition>
{
	// Token: 0x17002BFD RID: 11261
	// (get) Token: 0x0601098D RID: 67981 RVA: 0x0022CAD6 File Offset: 0x0022ACD6
	public IEnumerable<Condition> IEnumerable_0
	{
		get
		{
			return this.List_0.Where(new Func<Condition, bool>(GClass1631.Class3553.class3553_0.method_0));
		}
	}

	// Token: 0x0601098E RID: 67982 RVA: 0x00633170 File Offset: 0x00631370
	[CanBeNull]
	public Condition method_8(int identity)
	{
		GClass1631.Class3554 @class = new GClass1631.Class3554();
		@class.identity = identity;
		return this.List_0.FirstOrDefault(new Func<Condition, bool>(@class.method_0));
	}

	// Token: 0x0601098F RID: 67983 RVA: 0x006331A4 File Offset: 0x006313A4
	public bool TestAll(IConditional conditional, out bool canResetProgress, params GStruct458[] checks)
	{
		canResetProgress = true;
		bool result = true;
		using (IEnumerator<Condition> enumerator = this.IEnumerable_0.GetEnumerator())
		{
			IL_84:
			while (enumerator.MoveNext())
			{
				Condition condition = enumerator.Current;
				bool flag = false;
				GStruct458 gstruct = default(GStruct458);
				int i = 0;
				while (i < checks.Length)
				{
					GStruct458 gstruct2 = checks[i];
					if (!condition.HasIdentity(gstruct2.identity))
					{
						i++;
					}
					else
					{
						gstruct = gstruct2;
						flag = true;
						IL_5D:
						if (!flag)
						{
							canResetProgress = false;
							return false;
						}
						if (conditional.ProgressCheckers[condition].Test(gstruct.testValue))
						{
							goto IL_84;
						}
						if (condition is GInterface517)
						{
							result = false;
							goto IL_84;
						}
						canResetProgress = false;
						return false;
					}
				}
				goto IL_5D;
			}
		}
		return result;
	}

	// Token: 0x06010990 RID: 67984 RVA: 0x00633270 File Offset: 0x00631470
	public bool TestAll(IConditional conditional)
	{
		GClass1631.Class3555 @class = new GClass1631.Class3555();
		@class.conditional = conditional;
		return this.IEnumerable_0.All(new Func<Condition, bool>(@class.method_0));
	}

	// Token: 0x06010991 RID: 67985 RVA: 0x006332A4 File Offset: 0x006314A4
	public bool TestAny(IConditional conditional)
	{
		GClass1631.Class3556 @class = new GClass1631.Class3556();
		@class.conditional = conditional;
		return this.IEnumerable_0.Any(new Func<Condition, bool>(@class.method_0));
	}

	// Token: 0x06010992 RID: 67986 RVA: 0x006332D8 File Offset: 0x006314D8
	public bool MatchIdentities(GStruct458[] checks)
	{
		using (List<Condition>.Enumerator enumerator = this.List_0.GetEnumerator())
		{
			IL_4D:
			while (enumerator.MoveNext())
			{
				Condition condition = enumerator.Current;
				bool flag = false;
				int i = 0;
				while (i < checks.Length)
				{
					GStruct458 gstruct = checks[i];
					if (!condition.HasIdentity(gstruct.identity))
					{
						i++;
					}
					else
					{
						flag = true;
						IL_4A:
						if (flag)
						{
							goto IL_4D;
						}
						return false;
					}
				}
				goto IL_4A;
			}
		}
		return true;
	}

	// Token: 0x06010993 RID: 67987 RVA: 0x0022CB02 File Offset: 0x0022AD02
	[CanBeNull]
	public Condition GetCondition(GStruct458 check)
	{
		return this.method_8(check.identity);
	}

	// Token: 0x06010994 RID: 67988 RVA: 0x00633364 File Offset: 0x00631564
	public IEnumerable<Condition> GetCompletedConditionTemplates(IConditional conditional)
	{
		HashSet<Condition> hashSet = new HashSet<Condition>();
		foreach (Condition condition in this.IEnumerable_0)
		{
			if (conditional.ProgressCheckers[condition].Test())
			{
				hashSet.Add(condition);
			}
		}
		return hashSet;
	}

	// Token: 0x0200388F RID: 14479
	[CompilerGenerated]
	[Serializable]
	public class Class3553
	{
		// Token: 0x06015860 RID: 88160 RVA: 0x002622DD File Offset: 0x002604DD
		public bool method_0(Condition x)
		{
			return x.IsNecessary;
		}

		// Token: 0x04012483 RID: 74883
		public static readonly GClass1631.Class3553 class3553_0 = new GClass1631.Class3553();

		// Token: 0x04012484 RID: 74884
		public static Func<Condition, bool> func_0;
	}

	// Token: 0x02003890 RID: 14480
	[CompilerGenerated]
	public class Class3554
	{
		// Token: 0x06015862 RID: 88162 RVA: 0x002622ED File Offset: 0x002604ED
		public bool method_0(Condition condition)
		{
			return condition.HasIdentity(this.identity);
		}

		// Token: 0x04012485 RID: 74885
		public int identity;
	}

	// Token: 0x02003891 RID: 14481
	[CompilerGenerated]
	public class Class3555
	{
		// Token: 0x06015864 RID: 88164 RVA: 0x00262303 File Offset: 0x00260503
		public bool method_0(Condition condition)
		{
			return this.conditional.ProgressCheckers[condition].Test();
		}

		// Token: 0x04012486 RID: 74886
		public IConditional conditional;
	}

	// Token: 0x02003892 RID: 14482
	[CompilerGenerated]
	public class Class3556
	{
		// Token: 0x06015866 RID: 88166 RVA: 0x00262323 File Offset: 0x00260523
		public bool method_0(Condition condition)
		{
			return this.conditional.ProgressCheckers[condition].Test();
		}

		// Token: 0x04012487 RID: 74887
		public IConditional conditional;
	}
}
