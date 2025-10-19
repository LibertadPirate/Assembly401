using System;
using System.Runtime.CompilerServices;

namespace ChartAndGraph
{
	// Token: 0x02000ED5 RID: 3797
	public class HorizontalAxis : AxisBase
	{
		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x0600753C RID: 30012 RVA: 0x001C6801 File Offset: 0x001C4A01
		public override Action<IInternalUse, bool> Assign
		{
			get
			{
				return new Action<IInternalUse, bool>(this.method_11);
			}
		}

		// Token: 0x0600753E RID: 30014 RVA: 0x001C6817 File Offset: 0x001C4A17
		[CompilerGenerated]
		public void method_11(IInternalUse x, bool clear)
		{
			if (clear)
			{
				if (x.HorizontalAxis == this)
				{
					x.HorizontalAxis = null;
					return;
				}
			}
			else if (x.HorizontalAxis != this)
			{
				x.HorizontalAxis = this;
			}
		}
	}
}
