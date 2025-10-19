using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200004B RID: 75
[CompilerGenerated]
public class Class73<T, U, V>
{
	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060001F1 RID: 497 RVA: 0x00176795 File Offset: 0x00174995
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060001F2 RID: 498 RVA: 0x0017679D File Offset: 0x0017499D
	public U areaType
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x001767A5 File Offset: 0x001749A5
	public V timestamp
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x001767AD File Offset: 0x001749AD
	[DebuggerHidden]
	public Class73(T Action, U areaType, V timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = areaType;
		this.Gparam_2 = timestamp;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0026F94C File Offset: 0x0026DB4C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class73<T, U, V> @class = value as Class73<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0026F9B4 File Offset: 0x0026DBB4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((68194023 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0026FA08 File Offset: 0x0026DC08
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, areaType = {1}, timestamp = {2} }}";
		object[] array = new object[3];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000CD RID: 205
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000CE RID: 206
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000CF RID: 207
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
