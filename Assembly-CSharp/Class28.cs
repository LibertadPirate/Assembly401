using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200001E RID: 30
[CompilerGenerated]
public class Class28<T>
{
	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060000C2 RID: 194 RVA: 0x00175BCB File Offset: 0x00173DCB
	public T aidToKick
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00175BD3 File Offset: 0x00173DD3
	[DebuggerHidden]
	public Class28(T aidToKick)
	{
		this.Gparam_0 = aidToKick;
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0026C5EC File Offset: 0x0026A7EC
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class28<T> @class = value as Class28<T>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0));
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00175BE2 File Offset: 0x00173DE2
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return -1311283031 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0026C624 File Offset: 0x0026A824
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ aidToKick = {0} }}";
		object[] array = new object[1];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000052 RID: 82
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;
}
