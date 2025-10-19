using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000008 RID: 8
[CompilerGenerated]
public class Class6<T, U, V>
{
	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600002F RID: 47 RVA: 0x0017560B File Offset: 0x0017380B
	public T data
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000030 RID: 48 RVA: 0x00175613 File Offset: 0x00173813
	public U tm
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000031 RID: 49 RVA: 0x0017561B File Offset: 0x0017381B
	public V reload
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00175623 File Offset: 0x00173823
	[DebuggerHidden]
	public Class6(T data, U tm, V reload)
	{
		this.Gparam_0 = data;
		this.Gparam_1 = tm;
		this.Gparam_2 = reload;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x0026AD3C File Offset: 0x00268F3C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class6<T, U, V> @class = value as Class6<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0026ADA4 File Offset: 0x00268FA4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-604909756 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0026ADF8 File Offset: 0x00268FF8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ data = {0}, tm = {1}, reload = {2} }}";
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

	// Token: 0x04000017 RID: 23
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000018 RID: 24
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000019 RID: 25
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
