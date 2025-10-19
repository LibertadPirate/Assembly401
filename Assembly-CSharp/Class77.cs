using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004F RID: 79
[CompilerGenerated]
public class Class77<T, U, V, W, X>
{
	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000211 RID: 529 RVA: 0x001768A9 File Offset: 0x00174AA9
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000212 RID: 530 RVA: 0x001768B1 File Offset: 0x00174AB1
	public U trader
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000213 RID: 531 RVA: 0x001768B9 File Offset: 0x00174AB9
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000214 RID: 532 RVA: 0x001768C1 File Offset: 0x00174AC1
	public W difference
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000215 RID: 533 RVA: 0x001768C9 File Offset: 0x00174AC9
	public X timestamp
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x001768D1 File Offset: 0x00174AD1
	[DebuggerHidden]
	public Class77(T Action, U trader, V items, W difference, X timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = trader;
		this.Gparam_2 = items;
		this.Gparam_3 = difference;
		this.Gparam_4 = timestamp;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0026FFF0 File Offset: 0x0026E1F0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class77<T, U, V, W, X> @class = value as Class77<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00270088 File Offset: 0x0026E288
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-1384566837 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00270108 File Offset: 0x0026E308
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, trader = {1}, items = {2}, difference = {3}, timestamp = {4} }}";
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

	// Token: 0x040000DD RID: 221
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000DE RID: 222
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000DF RID: 223
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000E0 RID: 224
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x040000E1 RID: 225
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
