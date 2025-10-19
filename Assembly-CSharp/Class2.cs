using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000004 RID: 4
[CompilerGenerated]
public class Class2<T, U, V, W, X, Y>
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000013 RID: 19 RVA: 0x001754ED File Offset: 0x001736ED
	public T email
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000014 RID: 20 RVA: 0x001754F5 File Offset: 0x001736F5
	public U pass
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000015 RID: 21 RVA: 0x001754FD File Offset: 0x001736FD
	public V version
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000016 RID: 22 RVA: 0x00175505 File Offset: 0x00173705
	public W device_id
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000017 RID: 23 RVA: 0x0017550D File Offset: 0x0017370D
	public X develop
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x06000018 RID: 24 RVA: 0x00175515 File Offset: 0x00173715
	public Y sec
	{
		get
		{
			return this.Gparam_5;
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0017551D File Offset: 0x0017371D
	[DebuggerHidden]
	public Class2(T email, U pass, V version, W device_id, X develop, Y sec)
	{
		this.Gparam_0 = email;
		this.Gparam_1 = pass;
		this.Gparam_2 = version;
		this.Gparam_3 = device_id;
		this.Gparam_4 = develop;
		this.Gparam_5 = sec;
	}

	// Token: 0x0600001A RID: 26 RVA: 0x0026A84C File Offset: 0x00268A4C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class2<T, U, V, W, X, Y> @class = value as Class2<T, U, V, W, X, Y>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4) && EqualityComparer<Y>.Default.Equals(this.Gparam_5, @class.Gparam_5));
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0026A900 File Offset: 0x00268B00
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((((1193385397 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(this.Gparam_5);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0026A998 File Offset: 0x00268B98
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ email = {0}, pass = {1}, version = {2}, device_id = {3}, develop = {4}, sec = {5} }}";
		object[] array = new object[6];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		int num4 = 3;
		W gparam_4 = this.Gparam_3;
		array[num4] = ((gparam_4 != null) ? gparam_4.ToString() : null);
		int num5 = 4;
		X gparam_5 = this.Gparam_4;
		array[num5] = ((gparam_5 != null) ? gparam_5.ToString() : null);
		int num6 = 5;
		Y gparam_6 = this.Gparam_5;
		array[num6] = ((gparam_6 != null) ? gparam_6.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400000B RID: 11
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400000C RID: 12
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400000D RID: 13
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400000E RID: 14
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x0400000F RID: 15
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;

	// Token: 0x04000010 RID: 16
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public Y Gparam_5;
}
