using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000036 RID: 54
[CompilerGenerated]
public class Class52<T>
{
	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000153 RID: 339 RVA: 0x001761D7 File Offset: 0x001743D7
	public T locale
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x001761DF File Offset: 0x001743DF
	[DebuggerHidden]
	public Class52(T locale)
	{
		this.Gparam_0 = locale;
	}

	// Token: 0x06000155 RID: 341 RVA: 0x0026DA88 File Offset: 0x0026BC88
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class52<T> @class = value as Class52<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000156 RID: 342 RVA: 0x001761EE File Offset: 0x001743EE
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1388083250 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0026DAC0 File Offset: 0x0026BCC0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ locale = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000083 RID: 131
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
