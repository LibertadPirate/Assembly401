using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using TMPro;
using UnityEngine;

// Token: 0x02000836 RID: 2102
public abstract class GClass942
{
	// Token: 0x06004450 RID: 17488 RVA: 0x0037C384 File Offset: 0x0037A584
	public static void RagfairValidation(string newText, TMP_InputField inputField, ref Dictionary<GInterface234, int> offers, Action<bool> setAcceptActive, Action onItemsUpdated)
	{
		bool obj = false;
		bool flag = false;
		int num;
		if (int.TryParse(newText, out num))
		{
			GClass942.Class594 @class = new GClass942.Class594();
			int num2;
			if (offers.Count <= 0)
			{
				num2 = 0;
			}
			else
			{
				num2 = offers.Min(new Func<KeyValuePair<GInterface234, int>, int>(GClass942.Class593.class593_0.method_0));
			}
			int num3 = num2;
			double num4 = offers.Keys.SelectMany(new Func<GInterface234, IEnumerable<IExchangeRequirement>>(GClass942.Class593.class593_0.method_1)).Where(new Func<IExchangeRequirement, bool>(GClass942.Class593.class593_0.method_2)).Sum(new Func<IExchangeRequirement, double>(GClass942.Class593.class593_0.method_3));
			if (num4 > 0.0)
			{
				num3 = (int)Math.Ceiling(Math.Min((double)num3, 2147483647.0 / num4));
			}
			@class.newCount = Mathf.Clamp(num, 0, num3);
			if (newText != @class.newCount.ToString() || @class.newCount != num)
			{
				inputField.text = @class.newCount.ToString();
			}
			offers = offers.ToDictionary(new Func<KeyValuePair<GInterface234, int>, GInterface234>(GClass942.Class593.class593_0.method_4), new Func<KeyValuePair<GInterface234, int>, int>(@class.method_0));
			flag = true;
		}
		else
		{
			GClass854.LogRagfair("<color=red>Bad character!</color>");
			inputField.text = ((newText.Length <= 1) ? string.Empty : newText.Remove(newText.Length - 1));
		}
		int num5;
		if (int.TryParse(inputField.text, out num5))
		{
			obj = (num5 > 0);
		}
		else
		{
			offers = offers.ToDictionary(new Func<KeyValuePair<GInterface234, int>, GInterface234>(GClass942.Class593.class593_0.method_5), new Func<KeyValuePair<GInterface234, int>, int>(GClass942.Class593.class593_0.method_6));
			flag = true;
		}
		if (setAcceptActive != null)
		{
			setAcceptActive(obj);
		}
		if (flag && onItemsUpdated != null)
		{
			onItemsUpdated();
		}
	}

	// Token: 0x0200251D RID: 9501
	[CompilerGenerated]
	[Serializable]
	public class Class593
	{
		// Token: 0x06011649 RID: 71241 RVA: 0x00234BB7 File Offset: 0x00232DB7
		public int method_0(KeyValuePair<GInterface234, int> x)
		{
			return x.Key.CurrentItemCount;
		}

		// Token: 0x0601164A RID: 71242 RVA: 0x00234BC5 File Offset: 0x00232DC5
		public IEnumerable<IExchangeRequirement> method_1(GInterface234 item)
		{
			return item.Requirements;
		}

		// Token: 0x0601164B RID: 71243 RVA: 0x00234BCD File Offset: 0x00232DCD
		public bool method_2(IExchangeRequirement requirement)
		{
			return requirement.Item is MoneyItemClass;
		}

		// Token: 0x0601164C RID: 71244 RVA: 0x00234BDD File Offset: 0x00232DDD
		public double method_3(IExchangeRequirement m)
		{
			return m.PreciseCount;
		}

		// Token: 0x0601164D RID: 71245 RVA: 0x00234BE5 File Offset: 0x00232DE5
		public GInterface234 method_4(KeyValuePair<GInterface234, int> x)
		{
			return x.Key;
		}

		// Token: 0x0601164E RID: 71246 RVA: 0x00234BEE File Offset: 0x00232DEE
		public GInterface234 method_5(KeyValuePair<GInterface234, int> x)
		{
			return x.Key;
		}

		// Token: 0x0601164F RID: 71247 RVA: 0x00234BF7 File Offset: 0x00232DF7
		public int method_6(KeyValuePair<GInterface234, int> x)
		{
			return 0;
		}

		// Token: 0x0400DAF7 RID: 56055
		public static readonly GClass942.Class593 class593_0 = new GClass942.Class593();

		// Token: 0x0400DAF8 RID: 56056
		public static Func<KeyValuePair<GInterface234, int>, int> func_0;

		// Token: 0x0400DAF9 RID: 56057
		public static Func<GInterface234, IEnumerable<IExchangeRequirement>> func_1;

		// Token: 0x0400DAFA RID: 56058
		public static Func<IExchangeRequirement, bool> func_2;

		// Token: 0x0400DAFB RID: 56059
		public static Func<IExchangeRequirement, double> func_3;

		// Token: 0x0400DAFC RID: 56060
		public static Func<KeyValuePair<GInterface234, int>, GInterface234> func_4;

		// Token: 0x0400DAFD RID: 56061
		public static Func<KeyValuePair<GInterface234, int>, GInterface234> func_5;

		// Token: 0x0400DAFE RID: 56062
		public static Func<KeyValuePair<GInterface234, int>, int> func_6;
	}

	// Token: 0x0200251E RID: 9502
	[CompilerGenerated]
	public class Class594
	{
		// Token: 0x06011651 RID: 71249 RVA: 0x00234C02 File Offset: 0x00232E02
		public int method_0(KeyValuePair<GInterface234, int> x)
		{
			return this.newCount;
		}

		// Token: 0x0400DAFF RID: 56063
		public int newCount;
	}
}
