using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000023 RID: 35
[CompilerGenerated]
public class Class33<T, U>
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060000DC RID: 220 RVA: 0x00175CDC File Offset: 0x00173EDC
	public T limit
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060000DD RID: 221 RVA: 0x00175CE4 File Offset: 0x00173EE4
	public U offset
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00175CEC File Offset: 0x00173EEC
	[DebuggerHidden]
	public Class33(T limit, U offset)
	{
		this.Gparam_0 = limit;
		this.Gparam_1 = offset;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x0026C8AC File Offset: 0x0026AAAC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class33<T, U> @class = value as Class33<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00175D02 File Offset: 0x00173F02
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (2086201636 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x0026C8FC File Offset: 0x0026AAFC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ limit = {0}, offset = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000058 RID: 88
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000059 RID: 89
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
