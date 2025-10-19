using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001D RID: 29
[CompilerGenerated]
public class Class27<T>
{
	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060000BD RID: 189 RVA: 0x00175B9C File Offset: 0x00173D9C
	public T requestId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00175BA4 File Offset: 0x00173DA4
	[DebuggerHidden]
	public Class27(T requestId)
	{
		this.Gparam_0 = requestId;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x0026C56C File Offset: 0x0026A76C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class27<T> @class = value as Class27<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00175BB3 File Offset: 0x00173DB3
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1157787410 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x0026C5A4 File Offset: 0x0026A7A4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ requestId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000051 RID: 81
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
