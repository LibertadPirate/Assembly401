using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000039 RID: 57
[CompilerGenerated]
public class Class55<T>
{
	// Token: 0x1700009E RID: 158
	// (get) Token: 0x0600017A RID: 378 RVA: 0x001762F3 File Offset: 0x001744F3
	public T templateId
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x001762FB File Offset: 0x001744FB
	[DebuggerHidden]
	public Class55(T templateId)
	{
		this.Gparam_0 = templateId;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0026E59C File Offset: 0x0026C79C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class55<T> @class = value as Class55<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0017630A File Offset: 0x0017450A
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1153168675 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0026E5D4 File Offset: 0x0026C7D4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ templateId = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x0400009E RID: 158
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
