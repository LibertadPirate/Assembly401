using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000047 RID: 71
[CompilerGenerated]
public class Class69<T, U, V, W, X>
{
	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060001D3 RID: 467 RVA: 0x00176671 File Offset: 0x00174871
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060001D4 RID: 468 RVA: 0x00176679 File Offset: 0x00174879
	public U recipeId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060001D5 RID: 469 RVA: 0x00176681 File Offset: 0x00174881
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060001D6 RID: 470 RVA: 0x00176689 File Offset: 0x00174889
	public W tools
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060001D7 RID: 471 RVA: 0x00176691 File Offset: 0x00174891
	public X timestamp
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00176699 File Offset: 0x00174899
	[DebuggerHidden]
	public Class69(T Action, U recipeId, V items, W tools, X timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = recipeId;
		this.Gparam_2 = items;
		this.Gparam_3 = tools;
		this.Gparam_4 = timestamp;
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0026F390 File Offset: 0x0026D590
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class69<T, U, V, W, X> @class = value as Class69<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0026F428 File Offset: 0x0026D628
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((1609533758 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0026F4A8 File Offset: 0x0026D6A8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, recipeId = {1}, items = {2}, tools = {3}, timestamp = {4} }}";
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

	// Token: 0x040000BF RID: 191
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000C0 RID: 192
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000C1 RID: 193
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000C2 RID: 194
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x040000C3 RID: 195
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
