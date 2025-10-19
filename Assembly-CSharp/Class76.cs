using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004E RID: 78
[CompilerGenerated]
public class Class76<T, U, V, W>
{
	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06000209 RID: 521 RVA: 0x00176864 File Offset: 0x00174A64
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600020A RID: 522 RVA: 0x0017686C File Offset: 0x00174A6C
	public U areaType
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600020B RID: 523 RVA: 0x00176874 File Offset: 0x00174A74
	public V slots
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x0600020C RID: 524 RVA: 0x0017687C File Offset: 0x00174A7C
	public W timestamp
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00176884 File Offset: 0x00174A84
	[DebuggerHidden]
	public Class76(T Action, U areaType, V slots, W timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = areaType;
		this.Gparam_2 = slots;
		this.Gparam_3 = timestamp;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0026FE48 File Offset: 0x0026E048
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class76<T, U, V, W> @class = value as Class76<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0026FEC8 File Offset: 0x0026E0C8
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((654171076 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0026FF30 File Offset: 0x0026E130
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, areaType = {1}, slots = {2}, timestamp = {3} }}";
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

	// Token: 0x040000D9 RID: 217
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000DA RID: 218
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000DB RID: 219
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000DC RID: 220
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
