using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000048 RID: 72
[CompilerGenerated]
public class Class70<T, U, V>
{
	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060001DC RID: 476 RVA: 0x001766C6 File Offset: 0x001748C6
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060001DD RID: 477 RVA: 0x001766CE File Offset: 0x001748CE
	public U recipeId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060001DE RID: 478 RVA: 0x001766D6 File Offset: 0x001748D6
	public V timestamp
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x001766DE File Offset: 0x001748DE
	[DebuggerHidden]
	public Class70(T Action, U recipeId, V timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = recipeId;
		this.Gparam_2 = timestamp;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0026F590 File Offset: 0x0026D790
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class70<T, U, V> @class = value as Class70<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0026F5F8 File Offset: 0x0026D7F8
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-355224251 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0026F64C File Offset: 0x0026D84C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, recipeId = {1}, timestamp = {2} }}";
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

	// Token: 0x040000C4 RID: 196
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000C5 RID: 197
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000C6 RID: 198
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
