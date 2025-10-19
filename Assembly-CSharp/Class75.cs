using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004D RID: 77
[CompilerGenerated]
public class Class75<T, U, V, W>
{
	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000201 RID: 513 RVA: 0x0017681F File Offset: 0x00174A1F
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000202 RID: 514 RVA: 0x00176827 File Offset: 0x00174A27
	public U areaType
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000203 RID: 515 RVA: 0x0017682F File Offset: 0x00174A2F
	public V enabled
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000204 RID: 516 RVA: 0x00176837 File Offset: 0x00174A37
	public W timestamp
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0017683F File Offset: 0x00174A3F
	[DebuggerHidden]
	public Class75(T Action, U areaType, V enabled, W timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = areaType;
		this.Gparam_2 = enabled;
		this.Gparam_3 = timestamp;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0026FCA0 File Offset: 0x0026DEA0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class75<T, U, V, W> @class = value as Class75<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0026FD20 File Offset: 0x0026DF20
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-867428296 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0026FD88 File Offset: 0x0026DF88
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, areaType = {1}, enabled = {2}, timestamp = {3} }}";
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

	// Token: 0x040000D5 RID: 213
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000D6 RID: 214
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000D7 RID: 215
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000D8 RID: 216
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
