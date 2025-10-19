using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000043 RID: 67
[CompilerGenerated]
public class Class65<T, U, V, W>
{
	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060001BA RID: 442 RVA: 0x00176553 File Offset: 0x00174753
	public T Id
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060001BB RID: 443 RVA: 0x0017655B File Offset: 0x0017475B
	public U Name
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060001BC RID: 444 RVA: 0x00176563 File Offset: 0x00174763
	public V Root
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060001BD RID: 445 RVA: 0x0017656B File Offset: 0x0017476B
	public W Items
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00176573 File Offset: 0x00174773
	[DebuggerHidden]
	public Class65(T Id, U Name, V Root, W Items)
	{
		this.Gparam_0 = Id;
		this.Gparam_1 = Name;
		this.Gparam_2 = Root;
		this.Gparam_3 = Items;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0026EFE8 File Offset: 0x0026D1E8
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class65<T, U, V, W> @class = value as Class65<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0026F068 File Offset: 0x0026D268
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((180464462 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0026F0D0 File Offset: 0x0026D2D0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Id = {0}, Name = {1}, Root = {2}, Items = {3} }}";
		object[] array = new object[4];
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
		return string.Format(provider, format, array);
	}

	// Token: 0x040000B6 RID: 182
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000B7 RID: 183
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000B8 RID: 184
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000B9 RID: 185
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
