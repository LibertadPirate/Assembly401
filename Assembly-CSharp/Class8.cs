using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200000A RID: 10
[CompilerGenerated]
public class Class8<T, U, V, W, X, Y, Z>
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x0600003B RID: 59 RVA: 0x0017566F File Offset: 0x0017386F
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x0600003C RID: 60 RVA: 0x00175677 File Offset: 0x00173877
	public U type
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600003D RID: 61 RVA: 0x0017567F File Offset: 0x0017387F
	public V tid
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600003E RID: 62 RVA: 0x00175687 File Offset: 0x00173887
	public W item_id
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600003F RID: 63 RVA: 0x0017568F File Offset: 0x0017388F
	public X count
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000040 RID: 64 RVA: 0x00175697 File Offset: 0x00173897
	public Y scheme_id
	{
		get
		{
			return this.Gparam_5;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000041 RID: 65 RVA: 0x0017569F File Offset: 0x0017389F
	public Z scheme_items
	{
		get
		{
			return this.Gparam_6;
		}
	}

	// Token: 0x06000042 RID: 66 RVA: 0x001756A7 File Offset: 0x001738A7
	[DebuggerHidden]
	public Class8(T Action, U type, V tid, W item_id, X count, Y scheme_id, Z scheme_items)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = type;
		this.Gparam_2 = tid;
		this.Gparam_3 = item_id;
		this.Gparam_4 = count;
		this.Gparam_5 = scheme_id;
		this.Gparam_6 = scheme_items;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0026AF10 File Offset: 0x00269110
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class8<T, U, V, W, X, Y, Z> @class = value as Class8<T, U, V, W, X, Y, Z>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4) && EqualityComparer<Y>.Default.Equals(this.Gparam_5, @class.Gparam_5) && EqualityComparer<Z>.Default.Equals(this.Gparam_6, @class.Gparam_6));
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0026AFE0 File Offset: 0x002691E0
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((((300782656 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4)) * -1521134295 + EqualityComparer<Y>.Default.GetHashCode(this.Gparam_5)) * -1521134295 + EqualityComparer<Z>.Default.GetHashCode(this.Gparam_6);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x0026B090 File Offset: 0x00269290
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, type = {1}, tid = {2}, item_id = {3}, count = {4}, scheme_id = {5}, scheme_items = {6} }}";
		object[] array = new object[7];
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
		int num7 = 6;
		Z gparam_7 = this.Gparam_6;
		array[num7] = ((gparam_7 != null) ? gparam_7.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400001B RID: 27
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400001C RID: 28
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400001D RID: 29
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400001E RID: 30
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x0400001F RID: 31
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;

	// Token: 0x04000020 RID: 32
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public Y Gparam_5;

	// Token: 0x04000021 RID: 33
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public Z Gparam_6;
}
