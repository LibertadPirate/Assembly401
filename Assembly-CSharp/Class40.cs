using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002A RID: 42
[CompilerGenerated]
public class Class40<T>
{
	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000104 RID: 260 RVA: 0x00175E87 File Offset: 0x00174087
	public T to
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00175E8F File Offset: 0x0017408F
	[DebuggerHidden]
	public Class40(T to)
	{
		this.Gparam_0 = to;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0026CDD4 File Offset: 0x0026AFD4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class40<T> @class = value as Class40<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00175E9E File Offset: 0x0017409E
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 1897930963 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x06000108 RID: 264 RVA: 0x0026CE0C File Offset: 0x0026B00C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ to = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000064 RID: 100
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
