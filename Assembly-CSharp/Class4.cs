using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000006 RID: 6
[CompilerGenerated]
public class Class4<T, U, V>
{
	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000022 RID: 34 RVA: 0x00175581 File Offset: 0x00173781
	public T email
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000023 RID: 35 RVA: 0x00175589 File Offset: 0x00173789
	public U device_id
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000024 RID: 36 RVA: 0x00175591 File Offset: 0x00173791
	public V activateCode
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00175599 File Offset: 0x00173799
	[DebuggerHidden]
	public Class4(T email, U device_id, V activateCode)
	{
		this.Gparam_0 = email;
		this.Gparam_1 = device_id;
		this.Gparam_2 = activateCode;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0026AB28 File Offset: 0x00268D28
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class4<T, U, V> @class = value as Class4<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0026AB90 File Offset: 0x00268D90
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-1554802462 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0026ABE4 File Offset: 0x00268DE4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ email = {0}, device_id = {1}, activateCode = {2} }}";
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

	// Token: 0x04000012 RID: 18
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000013 RID: 19
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000014 RID: 20
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
