using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000058 RID: 88
[CompilerGenerated]
public class Class86<T, U, V>
{
	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x0600024F RID: 591 RVA: 0x00176AB7 File Offset: 0x00174CB7
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000250 RID: 592 RVA: 0x00176ABF File Offset: 0x00174CBF
	public U item
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000251 RID: 593 RVA: 0x00176AC7 File Offset: 0x00174CC7
	public V to
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00176ACF File Offset: 0x00174CCF
	[DebuggerHidden]
	public Class86(T Action, U item, V to)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = item;
		this.Gparam_2 = to;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00270B0C File Offset: 0x0026ED0C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class86<T, U, V> @class = value as Class86<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00270B74 File Offset: 0x0026ED74
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-604627066 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00270BC8 File Offset: 0x0026EDC8
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, item = {1}, to = {2} }}";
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

	// Token: 0x040000F7 RID: 247
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000F8 RID: 248
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000F9 RID: 249
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
