using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace EFT.InputSystem
{
	// Token: 0x0200136D RID: 4973
	[Serializable]
	public class AxisGroup
	{
		// Token: 0x06009F4C RID: 40780 RVA: 0x004DE89C File Offset: 0x004DCA9C
		public AxisGroup Clone()
		{
			AxisGroup axisGroup = new AxisGroup();
			axisGroup.axisName = this.axisName;
			axisGroup.pairs = this.pairs.ConvertAll<AxisGroup.AxisPair>(new Converter<AxisGroup.AxisPair, AxisGroup.AxisPair>(AxisGroup.Class1861.class1861_0.method_0));
			axisGroup.isInverted = this.isInverted;
			axisGroup.gravity = this.gravity;
			axisGroup.snapToZero = this.snapToZero;
			return axisGroup;
		}

		// Token: 0x06009F4D RID: 40781 RVA: 0x001E1EF0 File Offset: 0x001E00F0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06009F4E RID: 40782 RVA: 0x004DE910 File Offset: 0x004DCB10
		public override bool Equals(object obj)
		{
			AxisGroup axisGroup = obj as AxisGroup;
			return axisGroup != null && this.Equals(axisGroup);
		}

		// Token: 0x06009F4F RID: 40783 RVA: 0x004DE930 File Offset: 0x004DCB30
		public bool Equals(AxisGroup other)
		{
			if (this.axisName != other.axisName || this.pairs.Count != other.pairs.Count || this.isInverted != other.isInverted || Math.Abs(this.gravity - other.gravity) > 1E-45f || this.snapToZero != other.snapToZero)
			{
				return false;
			}
			for (int i = 0; i < this.pairs.Count; i++)
			{
				if (!this.pairs[i].positive.Equals(other.pairs[i].positive) || !this.pairs[i].negative.Equals(other.pairs[i].negative))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06009F50 RID: 40784 RVA: 0x001E1EF8 File Offset: 0x001E00F8
		public static bool EqualityCheck(AxisGroup x, AxisGroup y)
		{
			return x.Equals(y);
		}

		// Token: 0x06009F51 RID: 40785 RVA: 0x001E1F01 File Offset: 0x001E0101
		public static AxisGroup CopyItem(AxisGroup item)
		{
			return item.Clone();
		}

		// Token: 0x04008139 RID: 33081
		public EAxis axisName;

		// Token: 0x0400813A RID: 33082
		public List<AxisGroup.AxisPair> pairs = new List<AxisGroup.AxisPair>();

		// Token: 0x0400813B RID: 33083
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool isInverted;

		// Token: 0x0400813C RID: 33084
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public float gravity;

		// Token: 0x0400813D RID: 33085
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool snapToZero;

		// Token: 0x02002D04 RID: 11524
		[Serializable]
		public class AxisPair
		{
			// Token: 0x06013279 RID: 78457 RVA: 0x00248053 File Offset: 0x00246253
			public AxisGroup.AxisPair Clone()
			{
				return new AxisGroup.AxisPair
				{
					positive = this.positive.Clone(),
					negative = this.negative.Clone()
				};
			}

			// Token: 0x0400FC74 RID: 64628
			public InputSource positive;

			// Token: 0x0400FC75 RID: 64629
			public InputSource negative;
		}

		// Token: 0x02002D05 RID: 11525
		[CompilerGenerated]
		[Serializable]
		public class Class1861
		{
			// Token: 0x0601327D RID: 78461 RVA: 0x00248098 File Offset: 0x00246298
			public AxisGroup.AxisPair method_0(AxisGroup.AxisPair x)
			{
				return x.Clone();
			}

			// Token: 0x0400FC76 RID: 64630
			public static readonly AxisGroup.Class1861 class1861_0 = new AxisGroup.Class1861();

			// Token: 0x0400FC77 RID: 64631
			public static Converter<AxisGroup.AxisPair, AxisGroup.AxisPair> converter_0;
		}
	}
}
