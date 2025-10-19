using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000B RID: 11
[CompilerGenerated]
public class Class9<T, U>
{
	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000046 RID: 70 RVA: 0x001756E4 File Offset: 0x001738E4
	public T id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000047 RID: 71 RVA: 0x001756EC File Offset: 0x001738EC
	public U count
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x001756F4 File Offset: 0x001738F4
	[DebuggerHidden]
	public Class9(T id, U count)
	{
		this.Gparam_0 = id;
		this.Gparam_1 = count;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0026B1CC File Offset: 0x002693CC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class9<T, U> @class = value as Class9<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0017570A File Offset: 0x0017390A
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-588909742 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0026B21C File Offset: 0x0026941C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ id = {0}, count = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000022 RID: 34
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000023 RID: 35
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
