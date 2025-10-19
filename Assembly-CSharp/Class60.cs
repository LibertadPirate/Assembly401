using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003E RID: 62
[CompilerGenerated]
public class Class60<T, U>
{
	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000196 RID: 406 RVA: 0x0017640A File Offset: 0x0017460A
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000197 RID: 407 RVA: 0x00176412 File Offset: 0x00174612
	public U qid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0017641A File Offset: 0x0017461A
	[DebuggerHidden]
	public Class60(T Action, U qid)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = qid;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0026E930 File Offset: 0x0026CB30
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class60<T, U> @class = value as Class60<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00176430 File Offset: 0x00174630
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (1253010058 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0026E980 File Offset: 0x0026CB80
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, qid = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000A6 RID: 166
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000A7 RID: 167
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
