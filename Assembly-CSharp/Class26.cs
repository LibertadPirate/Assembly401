using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001C RID: 28
[CompilerGenerated]
public class Class26<T, U>
{
	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060000B7 RID: 183 RVA: 0x00175B47 File Offset: 0x00173D47
	public T to
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060000B8 RID: 184 RVA: 0x00175B4F File Offset: 0x00173D4F
	public U inLobby
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00175B57 File Offset: 0x00173D57
	[DebuggerHidden]
	public Class26(T to, U inLobby)
	{
		this.Gparam_0 = to;
		this.Gparam_1 = inLobby;
	}

	// Token: 0x060000BA RID: 186 RVA: 0x0026C4AC File Offset: 0x0026A6AC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class26<T, U> @class = value as Class26<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00175B6D File Offset: 0x00173D6D
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (236015820 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0026C4FC File Offset: 0x0026A6FC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ to = {0}, inLobby = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400004F RID: 79
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000050 RID: 80
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
