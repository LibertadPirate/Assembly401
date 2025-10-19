using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000045 RID: 69
[CompilerGenerated]
public class Class67<T>
{
	// Token: 0x170000BC RID: 188
	// (get) Token: 0x060001C8 RID: 456 RVA: 0x001765ED File Offset: 0x001747ED
	public T servers
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x001765F5 File Offset: 0x001747F5
	[DebuggerHidden]
	public Class67(T servers)
	{
		this.Gparam_0 = servers;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0026F250 File Offset: 0x0026D450
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class67<T> @class = value as Class67<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00176604 File Offset: 0x00174804
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -156527194 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0026F288 File Offset: 0x0026D488
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ servers = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000BC RID: 188
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
