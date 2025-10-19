using System;

namespace ChartAndGraph
{
	// Token: 0x02000EE9 RID: 3817
	[Serializable]
	public class ChartOrientedSize
	{
		// Token: 0x06007606 RID: 30214 RVA: 0x001C726D File Offset: 0x001C546D
		public ChartOrientedSize()
		{
		}

		// Token: 0x06007607 RID: 30215 RVA: 0x001C7275 File Offset: 0x001C5475
		public ChartOrientedSize(float breadth)
		{
			this.Breadth = breadth;
			this.Depth = 0f;
		}

		// Token: 0x06007608 RID: 30216 RVA: 0x001C728F File Offset: 0x001C548F
		public ChartOrientedSize(float breadth, float depth)
		{
			this.Breadth = breadth;
			this.Depth = depth;
		}

		// Token: 0x06007609 RID: 30217 RVA: 0x00457DE0 File Offset: 0x00455FE0
		public override bool Equals(object obj)
		{
			if (obj is ChartOrientedSize)
			{
				ChartOrientedSize chartOrientedSize = (ChartOrientedSize)obj;
				return chartOrientedSize.Depth == this.Depth && chartOrientedSize.Breadth == this.Breadth;
			}
			return false;
		}

		// Token: 0x0600760A RID: 30218 RVA: 0x001C72A5 File Offset: 0x001C54A5
		public override int GetHashCode()
		{
			return this.Breadth.GetHashCode() ^ this.Depth.GetHashCode();
		}

		// Token: 0x0400650B RID: 25867
		public float Breadth;

		// Token: 0x0400650C RID: 25868
		public float Depth;
	}
}
