using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000019 RID: 25
[CompilerGenerated]
public class Class23<T, U>
{
	// Token: 0x1700004A RID: 74
	// (get) Token: 0x060000A6 RID: 166 RVA: 0x00175A6E File Offset: 0x00173C6E
	public T groupId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700004B RID: 75
	// (get) Token: 0x060000A7 RID: 167 RVA: 0x00175A76 File Offset: 0x00173C76
	public U servers
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00175A7E File Offset: 0x00173C7E
	[DebuggerHidden]
	public Class23(T groupId, U servers)
	{
		this.Gparam_0 = groupId;
		this.Gparam_1 = servers;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0026C2AC File Offset: 0x0026A4AC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class23<T, U> @class = value as Class23<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00175A94 File Offset: 0x00173C94
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-122207506 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x0026C2FC File Offset: 0x0026A4FC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ groupId = {0}, servers = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400004A RID: 74
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400004B RID: 75
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
