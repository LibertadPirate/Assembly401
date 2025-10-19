using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000037 RID: 55
[CompilerGenerated]
public class Class53<T, U, V>
{
	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000158 RID: 344 RVA: 0x00176206 File Offset: 0x00174406
	public T items
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000159 RID: 345 RVA: 0x0017620E File Offset: 0x0017440E
	public U type
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600015A RID: 346 RVA: 0x00176216 File Offset: 0x00174416
	public V locale
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0017621E File Offset: 0x0017441E
	[DebuggerHidden]
	public Class53(T items, U type, V locale)
	{
		this.Gparam_0 = items;
		this.Gparam_1 = type;
		this.Gparam_2 = locale;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0026DB08 File Offset: 0x0026BD08
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class53<T, U, V> @class = value as Class53<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0026DB70 File Offset: 0x0026BD70
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((1747480064 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0026DBC4 File Offset: 0x0026BDC4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ items = {0}, type = {1}, locale = {2} }}";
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

	// Token: 0x04000084 RID: 132
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000085 RID: 133
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000086 RID: 134
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
