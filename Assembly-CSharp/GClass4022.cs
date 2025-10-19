using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;

// Token: 0x0200216A RID: 8554
public class GClass4022 : Dictionary<EQuestStatus, GClass1631>, ISerializer<ConditionsDict>
{
	// Token: 0x06010A12 RID: 68114 RVA: 0x00634BE8 File Offset: 0x00632DE8
	public ConditionsDict Deserialize()
	{
		ConditionsDict conditionsDict = new ConditionsDict();
		foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in this)
		{
			EQuestStatus equestStatus;
			GClass1631 gclass;
			keyValuePair.Deconstruct(out equestStatus, out gclass);
			EQuestStatus key = equestStatus;
			GClass1631 gclass2 = gclass;
			conditionsDict.Add(key, gclass2);
			using (IEnumerator<Condition> enumerator2 = gclass2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					GClass4022.Class3566 @class = new GClass4022.Class3566();
					@class.condition = enumerator2.Current;
					if (@class.condition.ParentId != null)
					{
						Condition condition = gclass2.FirstOrDefault(new Func<Condition, bool>(@class.method_0));
						if (condition != null)
						{
							condition.ChildConditions.Add(@class.condition);
						}
					}
				}
			}
		}
		return conditionsDict;
	}

	// Token: 0x06010A13 RID: 68115 RVA: 0x00634CDC File Offset: 0x00632EDC
	public object Serialize(ConditionsDict t)
	{
		return t.ToDictionary(new Func<KeyValuePair<EQuestStatus, GClass1631>, EQuestStatus>(GClass4022.Class3565.class3565_0.method_0), new Func<KeyValuePair<EQuestStatus, GClass1631>, GClass1631>(GClass4022.Class3565.class3565_0.method_1));
	}

	// Token: 0x0200389E RID: 14494
	[CompilerGenerated]
	[Serializable]
	public class Class3565
	{
		// Token: 0x06015889 RID: 88201 RVA: 0x002624C3 File Offset: 0x002606C3
		public EQuestStatus method_0(KeyValuePair<EQuestStatus, GClass1631> x)
		{
			return x.Key;
		}

		// Token: 0x0601588A RID: 88202 RVA: 0x002624CC File Offset: 0x002606CC
		public GClass1631 method_1(KeyValuePair<EQuestStatus, GClass1631> x)
		{
			return x.Value;
		}

		// Token: 0x040124AD RID: 74925
		public static readonly GClass4022.Class3565 class3565_0 = new GClass4022.Class3565();

		// Token: 0x040124AE RID: 74926
		public static Func<KeyValuePair<EQuestStatus, GClass1631>, EQuestStatus> func_0;

		// Token: 0x040124AF RID: 74927
		public static Func<KeyValuePair<EQuestStatus, GClass1631>, GClass1631> func_1;
	}

	// Token: 0x0200389F RID: 14495
	[CompilerGenerated]
	public class Class3566
	{
		// Token: 0x0601588C RID: 88204 RVA: 0x0071AD30 File Offset: 0x00718F30
		public bool method_0(Condition x)
		{
			return x.id == this.condition.ParentId;
		}

		// Token: 0x040124B0 RID: 74928
		public Condition condition;
	}
}
