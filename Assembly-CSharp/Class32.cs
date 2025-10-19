using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000022 RID: 34
[CompilerGenerated]
public class Class32<T>
{
	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060000D7 RID: 215 RVA: 0x00175CAD File Offset: 0x00173EAD
	public T accountId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00175CB5 File Offset: 0x00173EB5
	[DebuggerHidden]
	public Class32(T accountId)
	{
		this.Gparam_0 = accountId;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x0026C82C File Offset: 0x0026AA2C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class32<T> @class = value as Class32<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00175CC4 File Offset: 0x00173EC4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -617981716 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x0026C864 File Offset: 0x0026AA64
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ accountId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000057 RID: 87
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
