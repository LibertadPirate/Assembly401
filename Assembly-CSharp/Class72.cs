using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004A RID: 74
[CompilerGenerated]
public class Class72<T, U, V, W>
{
	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060001E9 RID: 489 RVA: 0x00176750 File Offset: 0x00174950
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x060001EA RID: 490 RVA: 0x00176758 File Offset: 0x00174958
	public U areaType
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060001EB RID: 491 RVA: 0x00176760 File Offset: 0x00174960
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060001EC RID: 492 RVA: 0x00176768 File Offset: 0x00174968
	public W timestamp
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00176770 File Offset: 0x00174970
	[DebuggerHidden]
	public Class72(T Action, U areaType, V items, W timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = areaType;
		this.Gparam_2 = items;
		this.Gparam_3 = timestamp;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0026F7A4 File Offset: 0x0026D9A4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class72<T, U, V, W> @class = value as Class72<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0026F824 File Offset: 0x0026DA24
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-942164463 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0026F88C File Offset: 0x0026DA8C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, areaType = {1}, items = {2}, timestamp = {3} }}";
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

	// Token: 0x040000C9 RID: 201
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000CA RID: 202
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000CB RID: 203
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000CC RID: 204
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
