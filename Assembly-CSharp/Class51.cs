using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000035 RID: 53
[CompilerGenerated]
public class Class51<T, U, V>
{
	// Token: 0x17000080 RID: 128
	// (get) Token: 0x0600014C RID: 332 RVA: 0x001761A2 File Offset: 0x001743A2
	public T id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x0600014D RID: 333 RVA: 0x001761AA File Offset: 0x001743AA
	public U count
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600014E RID: 334 RVA: 0x001761B2 File Offset: 0x001743B2
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x001761BA File Offset: 0x001743BA
	[DebuggerHidden]
	public Class51(T id, U count, V items)
	{
		this.Gparam_0 = id;
		this.Gparam_1 = count;
		this.Gparam_2 = items;
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0026D934 File Offset: 0x0026BB34
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class51<T, U, V> @class = value as Class51<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0026D99C File Offset: 0x0026BB9C
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-721143020 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0026D9F0 File Offset: 0x0026BBF0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ id = {0}, count = {1}, items = {2} }}";
		object[] array = new object[3];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000080 RID: 128
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000081 RID: 129
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000082 RID: 130
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
