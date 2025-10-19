using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000056 RID: 86
[CompilerGenerated]
public class Class84<T, U, V>
{
	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000241 RID: 577 RVA: 0x00176A4D File Offset: 0x00174C4D
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000242 RID: 578 RVA: 0x00176A55 File Offset: 0x00174C55
	public U offerId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000243 RID: 579 RVA: 0x00176A5D File Offset: 0x00174C5D
	public V timestamp
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00176A65 File Offset: 0x00174C65
	[DebuggerHidden]
	public Class84(T Action, U offerId, V timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = offerId;
		this.Gparam_2 = timestamp;
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00270864 File Offset: 0x0026EA64
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class84<T, U, V> @class = value as Class84<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000246 RID: 582 RVA: 0x002708CC File Offset: 0x0026EACC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-349045949 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00270920 File Offset: 0x0026EB20
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, offerId = {1}, timestamp = {2} }}";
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

	// Token: 0x040000F1 RID: 241
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000F2 RID: 242
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000F3 RID: 243
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
