using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000F RID: 15
[CompilerGenerated]
public class Class13<T, U, V>
{
	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000063 RID: 99 RVA: 0x001757F8 File Offset: 0x001739F8
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000064 RID: 100 RVA: 0x00175800 File Offset: 0x00173A00
	public U offer
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000065 RID: 101 RVA: 0x00175808 File Offset: 0x00173A08
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00175810 File Offset: 0x00173A10
	[DebuggerHidden]
	public Class13(T Action, U offer, V items)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = offer;
		this.Gparam_2 = items;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0026B734 File Offset: 0x00269934
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class13<T, U, V> @class = value as Class13<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000068 RID: 104 RVA: 0x0026B79C File Offset: 0x0026999C
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((993776136 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0026B7F0 File Offset: 0x002699F0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, offer = {1}, items = {2} }}";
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

	// Token: 0x0400002F RID: 47
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000030 RID: 48
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000031 RID: 49
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
