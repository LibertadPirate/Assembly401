using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000D RID: 13
[CompilerGenerated]
public class Class11<T, U, V>
{
	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000055 RID: 85 RVA: 0x0017578E File Offset: 0x0017398E
	public T id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000056 RID: 86 RVA: 0x00175796 File Offset: 0x00173996
	public U count
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000057 RID: 87 RVA: 0x0017579E File Offset: 0x0017399E
	public V scheme_id
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000058 RID: 88 RVA: 0x001757A6 File Offset: 0x001739A6
	[DebuggerHidden]
	public Class11(T id, U count, V scheme_id)
	{
		this.Gparam_0 = id;
		this.Gparam_1 = count;
		this.Gparam_2 = scheme_id;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x0026B48C File Offset: 0x0026968C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class11<T, U, V> @class = value as Class11<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600005A RID: 90 RVA: 0x0026B4F4 File Offset: 0x002696F4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-2126565269 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0026B548 File Offset: 0x00269748
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ id = {0}, count = {1}, scheme_id = {2} }}";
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

	// Token: 0x04000029 RID: 41
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400002A RID: 42
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400002B RID: 43
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
