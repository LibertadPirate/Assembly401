using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000030 RID: 48
[CompilerGenerated]
public class Class46<T, U>
{
	// Token: 0x17000072 RID: 114
	// (get) Token: 0x0600012A RID: 298 RVA: 0x00176019 File Offset: 0x00174219
	public T Output
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600012B RID: 299 RVA: 0x00176021 File Offset: 0x00174221
	public U Errors
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00176029 File Offset: 0x00174229
	[DebuggerHidden]
	public Class46(T Output, U Errors)
	{
		this.Gparam_0 = Output;
		this.Gparam_1 = Errors;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0026D3A4 File Offset: 0x0026B5A4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class46<T, U> @class = value as Class46<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0017603F File Offset: 0x0017423F
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-1472661396 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0026D3F4 File Offset: 0x0026B5F4
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Output = {0}, Errors = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000072 RID: 114
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000073 RID: 115
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
