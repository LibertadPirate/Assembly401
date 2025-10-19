using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200003F RID: 63
[CompilerGenerated]
public class Class61<T, U, V>
{
	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x0600019C RID: 412 RVA: 0x0017645F File Offset: 0x0017465F
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x0600019D RID: 413 RVA: 0x00176467 File Offset: 0x00174667
	public U qid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600019E RID: 414 RVA: 0x0017646F File Offset: 0x0017466F
	public V type
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00176477 File Offset: 0x00174677
	[DebuggerHidden]
	public Class61(T Action, U qid, V type)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = qid;
		this.Gparam_2 = type;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0026E9F0 File Offset: 0x0026CBF0
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class61<T, U, V> @class = value as Class61<T, U, V>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2));
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0026EA58 File Offset: 0x0026CC58
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((2130877558 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0026EAAC File Offset: 0x0026CCAC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, qid = {1}, type = {2} }}";
		object[] array = new object[3];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000A8 RID: 168
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000A9 RID: 169
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000AA RID: 170
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;
}
