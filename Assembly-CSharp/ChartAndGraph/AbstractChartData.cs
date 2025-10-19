using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000ECA RID: 3786
	[Serializable]
	public abstract class AbstractChartData
	{
		// Token: 0x06007494 RID: 29844 RVA: 0x004541F8 File Offset: 0x004523F8
		public void RemoveSliderForGroup(string group)
		{
			AbstractChartData.Class1060 @class = new AbstractChartData.Class1060();
			@class.group = group;
			this.MSliders.RemoveAll(new Predicate<AbstractChartData.Slider>(@class.method_0));
		}

		// Token: 0x06007495 RID: 29845 RVA: 0x0045422C File Offset: 0x0045242C
		public void RemoveSliderForCategory(string category)
		{
			AbstractChartData.Class1061 @class = new AbstractChartData.Class1061();
			@class.category = category;
			this.MSliders.RemoveAll(new Predicate<AbstractChartData.Slider>(@class.method_0));
		}

		// Token: 0x06007496 RID: 29846 RVA: 0x00454260 File Offset: 0x00452460
		public void RemoveSlider(string category, string group)
		{
			AbstractChartData.Class1062 @class = new AbstractChartData.Class1062();
			@class.category = category;
			@class.group = group;
			this.MSliders.RemoveAll(new Predicate<AbstractChartData.Slider>(@class.method_0));
		}

		// Token: 0x06007497 RID: 29847 RVA: 0x001C6253 File Offset: 0x001C4453
		public bool method_0(AbstractChartData.Slider s)
		{
			return s.UpdateSlider(this);
		}

		// Token: 0x06007498 RID: 29848 RVA: 0x001C625C File Offset: 0x001C445C
		public void UpdateSliders()
		{
			this.MSliders.RemoveAll(new Predicate<AbstractChartData.Slider>(this.method_0));
		}

		// Token: 0x06007499 RID: 29849
		public abstract void SetValueInternal(string column, string row, double value);

		// Token: 0x0600749A RID: 29850 RVA: 0x001C6276 File Offset: 0x001C4476
		public AbstractChartData()
		{
		}

		// Token: 0x04006464 RID: 25700
		[NonSerialized]
		public List<AbstractChartData.Slider> MSliders = new List<AbstractChartData.Slider>();

		// Token: 0x02002866 RID: 10342
		public class Slider
		{
			// Token: 0x06011FF1 RID: 73713 RVA: 0x006792CC File Offset: 0x006774CC
			public bool UpdateSlider(AbstractChartData data)
			{
				float num = Time.time - this.startTime;
				num *= this.timeScale;
				if (num > this.totalTime)
				{
					data.SetValueInternal(this.category, this.group, this.to);
					return true;
				}
				float num2 = num / this.totalTime;
				if (this.curve != null)
				{
					num2 = this.curve.Evaluate(num2);
				}
				double value = this.from * (1.0 - (double)num2) + this.to * (double)num2;
				data.SetValueInternal(this.category, this.group, value);
				return false;
			}

			// Token: 0x0400E83C RID: 59452
			public string category;

			// Token: 0x0400E83D RID: 59453
			public string group;

			// Token: 0x0400E83E RID: 59454
			public double from;

			// Token: 0x0400E83F RID: 59455
			public double to;

			// Token: 0x0400E840 RID: 59456
			public float startTime;

			// Token: 0x0400E841 RID: 59457
			public float totalTime;

			// Token: 0x0400E842 RID: 59458
			public float timeScale = 1f;

			// Token: 0x0400E843 RID: 59459
			public AnimationCurve curve;
		}

		// Token: 0x02002867 RID: 10343
		[CompilerGenerated]
		public class Class1060
		{
			// Token: 0x06011FF4 RID: 73716 RVA: 0x0023B991 File Offset: 0x00239B91
			public bool method_0(AbstractChartData.Slider x)
			{
				return x.group == this.group;
			}

			// Token: 0x0400E844 RID: 59460
			public string group;
		}

		// Token: 0x02002868 RID: 10344
		[CompilerGenerated]
		public class Class1061
		{
			// Token: 0x06011FF6 RID: 73718 RVA: 0x0023B9AC File Offset: 0x00239BAC
			public bool method_0(AbstractChartData.Slider x)
			{
				return x.category == this.category;
			}

			// Token: 0x0400E845 RID: 59461
			public string category;
		}

		// Token: 0x02002869 RID: 10345
		[CompilerGenerated]
		public class Class1062
		{
			// Token: 0x06011FF8 RID: 73720 RVA: 0x0023B9C7 File Offset: 0x00239BC7
			public bool method_0(AbstractChartData.Slider x)
			{
				return x.category == this.category && x.group == this.group;
			}

			// Token: 0x0400E846 RID: 59462
			public string category;

			// Token: 0x0400E847 RID: 59463
			public string group;
		}
	}
}
