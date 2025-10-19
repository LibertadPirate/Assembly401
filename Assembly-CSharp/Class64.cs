using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000042 RID: 66
[CompilerGenerated]
public class Class64<T, U, V, W>
{
	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060001B2 RID: 434 RVA: 0x0017650E File Offset: 0x0017470E
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060001B3 RID: 435 RVA: 0x00176516 File Offset: 0x00174716
	public U qid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060001B4 RID: 436 RVA: 0x0017651E File Offset: 0x0017471E
	public V conditionId
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060001B5 RID: 437 RVA: 0x00176526 File Offset: 0x00174726
	public W items
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0017652E File Offset: 0x0017472E
	[DebuggerHidden]
	public Class64(T Action, U qid, V conditionId, W items)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = qid;
		this.Gparam_2 = conditionId;
		this.Gparam_3 = items;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0026EE40 File Offset: 0x0026D040
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class64<T, U, V, W> @class = value as Class64<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0026EEC0 File Offset: 0x0026D0C0
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1221730686 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0026EF28 File Offset: 0x0026D128
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, qid = {1}, conditionId = {2}, items = {3} }}";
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

	// Token: 0x040000B2 RID: 178
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000B3 RID: 179
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000B4 RID: 180
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000B5 RID: 181
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
