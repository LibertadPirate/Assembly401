using System;
using System.Collections.Generic;
using JetBrains.Annotations;

// Token: 0x02000EA7 RID: 3751
public class BindableStateClass<T> : GClass1642<T>
{
	// Token: 0x17001039 RID: 4153
	// (set) Token: 0x060073E1 RID: 29665 RVA: 0x001C5CFA File Offset: 0x001C3EFA
	public override T Value
	{
		set
		{
			base.method_0(value);
		}
	}

	// Token: 0x060073E2 RID: 29666 RVA: 0x001C5D03 File Offset: 0x001C3F03
	public BindableStateClass() : base(null)
	{
	}

	// Token: 0x060073E3 RID: 29667 RVA: 0x001C5D0C File Offset: 0x001C3F0C
	public BindableStateClass([CanBeNull] T initialValue, IEqualityComparer<T> equalityComparer = null) : base(equalityComparer)
	{
		this.Gparam_0 = initialValue;
	}
}
