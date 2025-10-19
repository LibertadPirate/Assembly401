using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000017 RID: 23
[CompilerGenerated]
public class Class21<T>
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000098 RID: 152 RVA: 0x001759EA File Offset: 0x00173BEA
	public T nickname
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x06000099 RID: 153 RVA: 0x001759F2 File Offset: 0x00173BF2
	[DebuggerHidden]
	public Class21(T nickname)
	{
		this.Gparam_0 = nickname;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0026C02C File Offset: 0x0026A22C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class21<T> @class = value as Class21<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00175A01 File Offset: 0x00173C01
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -965601468 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x0600009C RID: 156 RVA: 0x0026C064 File Offset: 0x0026A264
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ nickname = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000044 RID: 68
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
