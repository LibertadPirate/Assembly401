using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F08 RID: 3848
	public class ItemLabels : AlignedItemLabels
	{
		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060077D0 RID: 30672 RVA: 0x001C85A2 File Offset: 0x001C67A2
		// (set) Token: 0x060077D1 RID: 30673 RVA: 0x001C85AA File Offset: 0x001C67AA
		public int FractionDigits
		{
			get
			{
				return this.fractionDigits;
			}
			set
			{
				this.fractionDigits = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060077D2 RID: 30674 RVA: 0x001C85B9 File Offset: 0x001C67B9
		public override Action<IInternalUse, bool> Assign
		{
			get
			{
				return new Action<IInternalUse, bool>(this.method_4);
			}
		}

		// Token: 0x060077D4 RID: 30676 RVA: 0x001C85CF File Offset: 0x001C67CF
		[CompilerGenerated]
		public void method_4(IInternalUse x, bool clear)
		{
			if (clear)
			{
				if (x.ItemLabels == this)
				{
					x.ItemLabels = null;
					return;
				}
			}
			else if (x.ItemLabels != this)
			{
				x.ItemLabels = this;
			}
		}

		// Token: 0x04006597 RID: 26007
		[Range(0f, 7f)]
		[SerializeField]
		private int fractionDigits;
	}
}
