using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02001DE2 RID: 7650
public abstract class GClass3747
{
	// Token: 0x0600EA6C RID: 60012 RVA: 0x005B9BC4 File Offset: 0x005B7DC4
	public static bool DoFilter(List<GClass3056> effectDescriptions, IEnumerable<IEffect> allEffects = null)
	{
		bool result = false;
		HashSet<Type> hashSet;
		if (allEffects == null)
		{
			hashSet = new HashSet<Type>(effectDescriptions.Select(new Func<GClass3056, Type>(GClass3747.Class2818.class2818_0.method_1)));
		}
		else
		{
			hashSet = new HashSet<Type>(allEffects.Select(new Func<IEffect, Type>(GClass3747.Class2818.class2818_0.method_0)));
		}
		HashSet<Type> hashSet2 = hashSet;
		for (int i = 0; i < effectDescriptions.Count; i++)
		{
			GClass3056 gclass = effectDescriptions[i];
			if (gclass.HiddenByOtherEffectsAllOverBodyPart.Length != 0)
			{
				result = true;
				bool flag = false;
				int num = 0;
				while (num < gclass.HiddenByOtherEffectsAllOverBodyPart.Length && !flag)
				{
					flag = hashSet2.Contains(gclass.HiddenByOtherEffectsAllOverBodyPart[num]);
					num++;
				}
				if (flag)
				{
					effectDescriptions.RemoveAt(i);
					i--;
				}
			}
		}
		return result;
	}

	// Token: 0x0200344D RID: 13389
	[CompilerGenerated]
	[Serializable]
	public class Class2818
	{
		// Token: 0x06014B27 RID: 84775 RVA: 0x002589AE File Offset: 0x00256BAE
		public Type method_0(IEffect e)
		{
			return e.Type;
		}

		// Token: 0x06014B28 RID: 84776 RVA: 0x002589B6 File Offset: 0x00256BB6
		public Type method_1(GClass3056 el)
		{
			return el.Type;
		}

		// Token: 0x04011627 RID: 71207
		public static readonly GClass3747.Class2818 class2818_0 = new GClass3747.Class2818();

		// Token: 0x04011628 RID: 71208
		public static Func<IEffect, Type> func_0;

		// Token: 0x04011629 RID: 71209
		public static Func<GClass3056, Type> func_1;
	}
}
