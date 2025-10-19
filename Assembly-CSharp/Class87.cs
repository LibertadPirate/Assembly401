using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000059 RID: 89
[CompilerGenerated]
public class Class87<T, U>
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000256 RID: 598 RVA: 0x00176AEC File Offset: 0x00174CEC
	public T keycard
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000257 RID: 599 RVA: 0x00176AF4 File Offset: 0x00174CF4
	public U closureKeycard
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00176AFC File Offset: 0x00174CFC
	[DebuggerHidden]
	public Class87(T keycard, U closureKeycard)
	{
		this.Gparam_0 = keycard;
		this.Gparam_1 = closureKeycard;
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00270C60 File Offset: 0x0026EE60
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class87<T, U> @class = value as Class87<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00176B12 File Offset: 0x00174D12
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (2110227163 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00270CB0 File Offset: 0x0026EEB0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ keycard = {0}, closureKeycard = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000FA RID: 250
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000FB RID: 251
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
