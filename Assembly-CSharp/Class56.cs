using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003A RID: 58
[CompilerGenerated]
public class Class56<T>
{
	// Token: 0x1700009F RID: 159
	// (get) Token: 0x0600017F RID: 383 RVA: 0x00176322 File Offset: 0x00174522
	public T id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0017632A File Offset: 0x0017452A
	[DebuggerHidden]
	public Class56(T id)
	{
		this.Gparam_0 = id;
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0026E61C File Offset: 0x0026C81C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class56<T> @class = value as Class56<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00176339 File Offset: 0x00174539
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1575367405 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0026E654 File Offset: 0x0026C854
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ id = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400009F RID: 159
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
