using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using UnityEngine;

// Token: 0x020000C8 RID: 200
[Serializable]
public class CategoryLabels : AlignedItemLabels
{
	// Token: 0x170001AA RID: 426
	// (get) Token: 0x06000531 RID: 1329 RVA: 0x00178DBE File Offset: 0x00176FBE
	// (set) Token: 0x06000532 RID: 1330 RVA: 0x00178DC6 File Offset: 0x00176FC6
	public CategoryLabels.ChartCategoryLabelOptions VisibleLabels
	{
		get
		{
			return this.visibleLabels;
		}
		set
		{
			this.visibleLabels = value;
			this.RaiseOnChanged();
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06000533 RID: 1331 RVA: 0x00178DD5 File Offset: 0x00176FD5
	public override Action<IInternalUse, bool> Assign
	{
		get
		{
			return new Action<IInternalUse, bool>(this.method_4);
		}
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00178DEB File Offset: 0x00176FEB
	[CompilerGenerated]
	public void method_4(IInternalUse x, bool clear)
	{
		if (clear)
		{
			if (x.CategoryLabels == this)
			{
				x.CategoryLabels = null;
				return;
			}
		}
		else if (x.CategoryLabels != this)
		{
			x.CategoryLabels = this;
		}
	}

	// Token: 0x0400049F RID: 1183
	[SerializeField]
	[Tooltip("Determines which labels are visible")]
	private CategoryLabels.ChartCategoryLabelOptions visibleLabels;

	// Token: 0x020021F4 RID: 8692
	public enum ChartCategoryLabelOptions
	{
		// Token: 0x0400CF53 RID: 53075
		All,
		// Token: 0x0400CF54 RID: 53076
		FirstOnly
	}
}
