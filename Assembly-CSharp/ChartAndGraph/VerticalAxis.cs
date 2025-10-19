using System;
using System.Runtime.CompilerServices;

namespace ChartAndGraph
{
	// Token: 0x02000ED6 RID: 3798
	public class VerticalAxis : AxisBase
	{
		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x0600753F RID: 30015 RVA: 0x001C6847 File Offset: 0x001C4A47
		public override Action<IInternalUse, bool> Assign
		{
			get
			{
				return new Action<IInternalUse, bool>(this.method_11);
			}
		}

		// Token: 0x06007541 RID: 30017 RVA: 0x001C685D File Offset: 0x001C4A5D
		[CompilerGenerated]
		public void method_11(IInternalUse x, bool clear)
		{
			if (clear)
			{
				if (x.VerticalAxis == this)
				{
					x.VerticalAxis = null;
					return;
				}
			}
			else if (x.VerticalAxis != this)
			{
				x.VerticalAxis = this;
			}
		}
	}
}
