using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000031 RID: 49
[CompilerGenerated]
public class Class47<T, U, V, W>
{
	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000130 RID: 304 RVA: 0x0017606E File Offset: 0x0017426E
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000131 RID: 305 RVA: 0x00176076 File Offset: 0x00174276
	public U sellInOnePiece
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000132 RID: 306 RVA: 0x0017607E File Offset: 0x0017427E
	public V items
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000133 RID: 307 RVA: 0x00176086 File Offset: 0x00174286
	public W requirements
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0017608E File Offset: 0x0017428E
	[DebuggerHidden]
	public Class47(T Action, U sellInOnePiece, V items, W requirements)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = sellInOnePiece;
		this.Gparam_2 = items;
		this.Gparam_3 = requirements;
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0026D464 File Offset: 0x0026B664
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class47<T, U, V, W> @class = value as Class47<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0026D4E4 File Offset: 0x0026B6E4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((513195871 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x0026D54C File Offset: 0x0026B74C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, sellInOnePiece = {1}, items = {2}, requirements = {3} }}";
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

	// Token: 0x04000074 RID: 116
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000075 RID: 117
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000076 RID: 118
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x04000077 RID: 119
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
