using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000014 RID: 20
[CompilerGenerated]
public class Class18<T, U, V>
{
	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000086 RID: 134 RVA: 0x00175931 File Offset: 0x00173B31
	public T profileId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x06000087 RID: 135 RVA: 0x00175939 File Offset: 0x00173B39
	public U clientHost
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x06000088 RID: 136 RVA: 0x00175941 File Offset: 0x00173B41
	public V serverHost
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00175949 File Offset: 0x00173B49
	[DebuggerHidden]
	public Class18(T profileId, U clientHost, V serverHost)
	{
		this.Gparam_0 = profileId;
		this.Gparam_1 = clientHost;
		this.Gparam_2 = serverHost;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x0026BD98 File Offset: 0x00269F98
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class18<T, U, V> @class = value as Class18<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0026BE00 File Offset: 0x0026A000
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((-596015576 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0026BE54 File Offset: 0x0026A054
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ profileId = {0}, clientHost = {1}, serverHost = {2} }}";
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

	// Token: 0x0400003E RID: 62
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400003F RID: 63
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x04000040 RID: 64
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
