using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002D RID: 45
[CompilerGenerated]
public class Class43<T, U, V, W>
{
	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000114 RID: 276 RVA: 0x00175F3A File Offset: 0x0017413A
	public T dialogId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000115 RID: 277 RVA: 0x00175F42 File Offset: 0x00174142
	public U type
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000116 RID: 278 RVA: 0x00175F4A File Offset: 0x0017414A
	public V text
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000117 RID: 279 RVA: 0x00175F52 File Offset: 0x00174152
	public W replyTo
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00175F5A File Offset: 0x0017415A
	[DebuggerHidden]
	public Class43(T dialogId, U type, V text, W replyTo)
	{
		this.Gparam_0 = dialogId;
		this.Gparam_1 = type;
		this.Gparam_2 = text;
		this.Gparam_3 = replyTo;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0026CF94 File Offset: 0x0026B194
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class43<T, U, V, W> @class = value as Class43<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0026D014 File Offset: 0x0026B214
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1241282515 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0026D07C File Offset: 0x0026B27C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ dialogId = {0}, type = {1}, text = {2}, replyTo = {3} }}";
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

	// Token: 0x04000068 RID: 104
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000069 RID: 105
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400006A RID: 106
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400006B RID: 107
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
