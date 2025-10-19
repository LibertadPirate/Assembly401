using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200084A RID: 2122
public class GClass951
{
	// Token: 0x060044A3 RID: 17571 RVA: 0x0037DD08 File Offset: 0x0037BF08
	public static bool smethod_0<T>(GClass951.Class598<T> group1, GClass951.Class598<T> group2, float targetDistance, float period)
	{
		float num = group1.LeftMost;
		float num2 = group1.RightMost;
		float num3 = group2.LeftMost;
		float num4 = group2.RightMost;
		float num5 = group2.Average - group1.Average;
		if (Math.Abs(num5) >= period * 0.5f)
		{
			if (num5 > 0f)
			{
				num += period;
				num2 += period;
			}
			else
			{
				num3 += period;
				num4 += period;
			}
		}
		if (num >= num3)
		{
			return num < num4 + targetDistance;
		}
		return num2 + targetDistance > num3;
	}

	// Token: 0x060044A4 RID: 17572 RVA: 0x0037DD7C File Offset: 0x0037BF7C
	public static void SpaceOut<T>(List<KeyValuePair<float, T>> items, float targetDistance, float period)
	{
		GClass951.Class599<T> @class = new GClass951.Class599<T>();
		@class.items = items;
		@class.targetDistance = targetDistance;
		List<GClass951.Class598<T>> list = @class.items.Select(new Func<KeyValuePair<float, T>, int, GClass951.Class598<T>>(@class.method_0)).ToList<GClass951.Class598<T>>();
		bool flag;
		do
		{
			flag = false;
			foreach (GClass951.Class598<T> class2 in list)
			{
				class2.SpaceOut();
			}
			if (list.Count > 1)
			{
				GClass951.Class598<T> class3 = list[0];
				int num = 1;
				while (num <= list.Count && list.Count > 1)
				{
					int index = (num < list.Count) ? num : 0;
					GClass951.Class598<T> class4 = list[index];
					if (GClass951.smethod_0<T>(class3, class4, @class.targetDistance, period))
					{
						flag = true;
						class3.Merge(class4, period);
						list.RemoveAt(index);
						num--;
					}
					else
					{
						class3 = class4;
					}
					num++;
				}
			}
		}
		while (flag && list.Count > 1);
		foreach (GClass951.Class598<T> class5 in list)
		{
			class5.ApplySpacing();
		}
	}

	// Token: 0x02002523 RID: 9507
	public class Class598<T>
	{
		// Token: 0x17002DA1 RID: 11681
		// (get) Token: 0x0601165D RID: 71261 RVA: 0x00234CA5 File Offset: 0x00232EA5
		public float LeftMost
		{
			get
			{
				return this.Average - this.Float_0;
			}
		}

		// Token: 0x17002DA2 RID: 11682
		// (get) Token: 0x0601165E RID: 71262 RVA: 0x00234CB4 File Offset: 0x00232EB4
		public float RightMost
		{
			get
			{
				return this.Average + this.Float_0;
			}
		}

		// Token: 0x0601165F RID: 71263 RVA: 0x00234CC3 File Offset: 0x00232EC3
		public Class598(List<KeyValuePair<float, T>> values, float targetDistance)
		{
			this.List_0 = values;
			this.Float_1 = targetDistance;
		}

		// Token: 0x06011660 RID: 71264 RVA: 0x0065DF98 File Offset: 0x0065C198
		public void SpaceOut()
		{
			if (this.Items.Count < 1)
			{
				return;
			}
			this.Average = this.Items.Average(new Func<int, float>(this.method_0));
			this.Float_0 = (float)(this.Items.Count - 1) * this.Float_1 * 0.5f;
		}

		// Token: 0x06011661 RID: 71265 RVA: 0x0065DFF4 File Offset: 0x0065C1F4
		public void Merge(GClass951.Class598<T> group, float period)
		{
			float num = this.Average * (float)this.Items.Count + group.Items.Sum(new Func<int, float>(this.method_1));
			float num2 = group.Average - this.Average;
			if (Math.Abs(num2) >= period * 0.5f)
			{
				if (num2 > 0f)
				{
					num -= (float)group.Items.Count * period;
					using (List<int>.Enumerator enumerator = group.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							int index = enumerator.Current;
							KeyValuePair<float, T> value = this.List_0[index];
							value = new KeyValuePair<float, T>(value.Key - period, value.Value);
							this.List_0[index] = value;
						}
						goto IL_142;
					}
				}
				num += (float)group.Items.Count * period;
				foreach (int index2 in group.Items)
				{
					KeyValuePair<float, T> value2 = this.List_0[index2];
					value2 = new KeyValuePair<float, T>(value2.Key + period, value2.Value);
					this.List_0[index2] = value2;
				}
			}
			IL_142:
			this.Items.AddRange(group.Items);
			this.Average = num / (float)this.Items.Count;
			this.Float_0 = (float)(this.Items.Count - 1) * this.Float_1 * 0.5f;
		}

		// Token: 0x06011662 RID: 71266 RVA: 0x0065E1A8 File Offset: 0x0065C3A8
		public void ApplySpacing()
		{
			float num = this.LeftMost;
			this.Items.Sort(new Comparison<int>(this.method_2));
			foreach (int index in this.Items)
			{
				this.List_0[index] = new KeyValuePair<float, T>(num, this.List_0[index].Value);
				num += this.Float_1;
			}
		}

		// Token: 0x06011663 RID: 71267 RVA: 0x0065E244 File Offset: 0x0065C444
		[CompilerGenerated]
		public float method_0(int index)
		{
			return this.List_0[index].Key;
		}

		// Token: 0x06011664 RID: 71268 RVA: 0x0065E268 File Offset: 0x0065C468
		[CompilerGenerated]
		public float method_1(int index)
		{
			return this.List_0[index].Key;
		}

		// Token: 0x06011665 RID: 71269 RVA: 0x0065E28C File Offset: 0x0065C48C
		[CompilerGenerated]
		public int method_2(int l, int r)
		{
			return this.List_0[l].Key.CompareTo(this.List_0[r].Key);
		}

		// Token: 0x0400DB0F RID: 56079
		public float Average;

		// Token: 0x0400DB10 RID: 56080
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400DB11 RID: 56081
		[NonSerialized]
		public List<KeyValuePair<float, T>> List_0;

		// Token: 0x0400DB12 RID: 56082
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400DB13 RID: 56083
		public List<int> Items = new List<int>();
	}

	// Token: 0x02002524 RID: 9508
	[CompilerGenerated]
	public class Class599<T>
	{
		// Token: 0x06011667 RID: 71271 RVA: 0x00234CEC File Offset: 0x00232EEC
		public GClass951.Class598<T> method_0(KeyValuePair<float, T> item, int i)
		{
			return new GClass951.Class598<T>(this.items, this.targetDistance)
			{
				Items = new List<int>
				{
					i
				}
			};
		}

		// Token: 0x0400DB14 RID: 56084
		public List<KeyValuePair<float, T>> items;

		// Token: 0x0400DB15 RID: 56085
		public float targetDistance;
	}
}
