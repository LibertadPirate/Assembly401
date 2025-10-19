using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000021 RID: 33
[CompilerGenerated]
public class Class31<T>
{
	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060000D2 RID: 210 RVA: 0x00175C7E File Offset: 0x00173E7E
	public T VersionId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00175C86 File Offset: 0x00173E86
	[DebuggerHidden]
	public Class31(T VersionId)
	{
		this.Gparam_0 = VersionId;
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0026C7AC File Offset: 0x0026A9AC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class31<T> @class = value as Class31<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00175C95 File Offset: 0x00173E95
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return 2110499825 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0026C7E4 File Offset: 0x0026A9E4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ VersionId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000056 RID: 86
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
