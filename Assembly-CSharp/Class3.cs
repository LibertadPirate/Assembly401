using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000005 RID: 5
[CompilerGenerated]
public class Class3<T>
{
	// Token: 0x17000011 RID: 17
	// (get) Token: 0x0600001D RID: 29 RVA: 0x00175552 File Offset: 0x00173752
	public T sessionMode
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x0017555A File Offset: 0x0017375A
	[DebuggerHidden]
	public Class3(T sessionMode)
	{
		this.Gparam_0 = sessionMode;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0026AAA8 File Offset: 0x00268CA8
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class3<T> @class = value as Class3<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00175569 File Offset: 0x00173769
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -731416897 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0026AAE0 File Offset: 0x00268CE0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ sessionMode = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000011 RID: 17
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
