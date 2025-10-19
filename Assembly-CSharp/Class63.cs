using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000041 RID: 65
[CompilerGenerated]
public class Class63<T, U, V>
{
	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060001AB RID: 427 RVA: 0x001764D9 File Offset: 0x001746D9
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060001AC RID: 428 RVA: 0x001764E1 File Offset: 0x001746E1
	public U qid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060001AD RID: 429 RVA: 0x001764E9 File Offset: 0x001746E9
	public V removeExcessItems
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x060001AE RID: 430 RVA: 0x001764F1 File Offset: 0x001746F1
	[DebuggerHidden]
	public Class63(T Action, U qid, V removeExcessItems)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = qid;
		this.Gparam_2 = removeExcessItems;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0026ECEC File Offset: 0x0026CEEC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class63<T, U, V> @class = value as Class63<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0026ED54 File Offset: 0x0026CF54
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((117682359 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0026EDA8 File Offset: 0x0026CFA8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, qid = {1}, removeExcessItems = {2} }}";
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

	// Token: 0x040000AF RID: 175
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000B0 RID: 176
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000B1 RID: 177
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
