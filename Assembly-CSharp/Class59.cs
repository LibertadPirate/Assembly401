using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003D RID: 61
[CompilerGenerated]
public class Class59<T>
{
	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000191 RID: 401 RVA: 0x001763DB File Offset: 0x001745DB
	public T completed
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000192 RID: 402 RVA: 0x001763E3 File Offset: 0x001745E3
	[DebuggerHidden]
	public Class59(T completed)
	{
		this.Gparam_0 = completed;
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0026E8B0 File Offset: 0x0026CAB0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class59<T> @class = value as Class59<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000194 RID: 404 RVA: 0x001763F2 File Offset: 0x001745F2
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 2138037925 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0026E8E8 File Offset: 0x0026CAE8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ completed = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000A5 RID: 165
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
