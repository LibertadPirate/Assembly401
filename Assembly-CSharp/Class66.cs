using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000044 RID: 68
[CompilerGenerated]
public class Class66<T, U>
{
	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060001C2 RID: 450 RVA: 0x00176598 File Offset: 0x00174798
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x060001C3 RID: 451 RVA: 0x001765A0 File Offset: 0x001747A0
	public U variableValues
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x001765A8 File Offset: 0x001747A8
	[DebuggerHidden]
	public Class66(T Action, U variableValues)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = variableValues;
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0026F190 File Offset: 0x0026D390
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class66<T, U> @class = value as Class66<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x001765BE File Offset: 0x001747BE
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (1917896960 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0026F1E0 File Offset: 0x0026D3E0
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, variableValues = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000BA RID: 186
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000BB RID: 187
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
