using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002B RID: 43
[CompilerGenerated]
public class Class41<T>
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000109 RID: 265 RVA: 0x00175EB6 File Offset: 0x001740B6
	public T profileId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00175EBE File Offset: 0x001740BE
	[DebuggerHidden]
	public Class41(T profileId)
	{
		this.Gparam_0 = profileId;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0026CE54 File Offset: 0x0026B054
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class41<T> @class = value as Class41<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00175ECD File Offset: 0x001740CD
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -657504754 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x0026CE8C File Offset: 0x0026B08C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ profileId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000065 RID: 101
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
