using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000053 RID: 83
[CompilerGenerated]
public class Class81<T>
{
	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000230 RID: 560 RVA: 0x001769BA File Offset: 0x00174BBA
	public T traderId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000231 RID: 561 RVA: 0x001769C2 File Offset: 0x00174BC2
	[DebuggerHidden]
	public Class81(T traderId)
	{
		this.Gparam_0 = traderId;
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00270610 File Offset: 0x0026E810
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class81<T> @class = value as Class81<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000233 RID: 563 RVA: 0x001769D1 File Offset: 0x00174BD1
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 409411911 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00270648 File Offset: 0x0026E848
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ traderId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000EC RID: 236
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
