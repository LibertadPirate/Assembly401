using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000016 RID: 22
[CompilerGenerated]
public class Class20<T, U>
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x06000092 RID: 146 RVA: 0x00175995 File Offset: 0x00173B95
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000093 RID: 147 RVA: 0x0017599D File Offset: 0x00173B9D
	public U customizations
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000094 RID: 148 RVA: 0x001759A5 File Offset: 0x00173BA5
	[DebuggerHidden]
	public Class20(T Action, U customizations)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = customizations;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x0026BF6C File Offset: 0x0026A16C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class20<T, U> @class = value as Class20<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000096 RID: 150 RVA: 0x001759BB File Offset: 0x00173BBB
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (2098934716 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0026BFBC File Offset: 0x0026A1BC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, customizations = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000042 RID: 66
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000043 RID: 67
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
