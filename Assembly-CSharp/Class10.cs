using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000C RID: 12
[CompilerGenerated]
public class Class10<T, U, V, W, X>
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x0600004C RID: 76 RVA: 0x00175739 File Offset: 0x00173939
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x0600004D RID: 77 RVA: 0x00175741 File Offset: 0x00173941
	public U type
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x0600004E RID: 78 RVA: 0x00175749 File Offset: 0x00173949
	public V tid
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x0600004F RID: 79 RVA: 0x00175751 File Offset: 0x00173951
	public W items
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000050 RID: 80 RVA: 0x00175759 File Offset: 0x00173959
	public X price
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00175761 File Offset: 0x00173961
	[DebuggerHidden]
	public Class10(T Action, U type, V tid, W items, X price)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = type;
		this.Gparam_2 = tid;
		this.Gparam_3 = items;
		this.Gparam_4 = price;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0026B28C File Offset: 0x0026948C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class10<T, U, V, W, X> @class = value as Class10<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0026B324 File Offset: 0x00269524
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((2140569130 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x0026B3A4 File Offset: 0x002695A4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, type = {1}, tid = {2}, items = {3}, price = {4} }}";
		object[] array = new object[5];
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
		return string.Format(provider, format, array);
	}

	// Token: 0x04000024 RID: 36
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000025 RID: 37
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000026 RID: 38
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x04000027 RID: 39
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x04000028 RID: 40
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
