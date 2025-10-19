using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000020 RID: 32
[CompilerGenerated]
public class Class30<T, U>
{
	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060000CC RID: 204 RVA: 0x00175C29 File Offset: 0x00173E29
	public T type
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060000CD RID: 205 RVA: 0x00175C31 File Offset: 0x00173E31
	public U uid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00175C39 File Offset: 0x00173E39
	[DebuggerHidden]
	public Class30(T type, U uid)
	{
		this.Gparam_0 = type;
		this.Gparam_1 = uid;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0026C6EC File Offset: 0x0026A8EC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class30<T, U> @class = value as Class30<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00175C4F File Offset: 0x00173E4F
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-881890820 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x0026C73C File Offset: 0x0026A93C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ type = {0}, uid = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000054 RID: 84
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000055 RID: 85
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
