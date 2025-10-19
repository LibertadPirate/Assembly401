using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001B RID: 27
[CompilerGenerated]
public class Class25<T, U>
{
	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060000B1 RID: 177 RVA: 0x00175AF2 File Offset: 0x00173CF2
	public T squadInviteRestriction
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00175AFA File Offset: 0x00173CFA
	public U memberCategory
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00175B02 File Offset: 0x00173D02
	[DebuggerHidden]
	public Class25(T squadInviteRestriction, U memberCategory)
	{
		this.Gparam_0 = squadInviteRestriction;
		this.Gparam_1 = memberCategory;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x0026C3EC File Offset: 0x0026A5EC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class25<T, U> @class = value as Class25<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00175B18 File Offset: 0x00173D18
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (1358488239 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x0026C43C File Offset: 0x0026A63C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ squadInviteRestriction = {0}, memberCategory = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400004D RID: 77
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400004E RID: 78
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
