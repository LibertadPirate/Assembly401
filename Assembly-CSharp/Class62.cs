using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000040 RID: 64
[CompilerGenerated]
public class Class62<T, U, V, W>
{
	// Token: 0x170000AB RID: 171
	// (get) Token: 0x060001A3 RID: 419 RVA: 0x00176494 File Offset: 0x00174694
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060001A4 RID: 420 RVA: 0x0017649C File Offset: 0x0017469C
	public U qid
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060001A5 RID: 421 RVA: 0x001764A4 File Offset: 0x001746A4
	public V removeExcessItems
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x001764AC File Offset: 0x001746AC
	public W type
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x001764B4 File Offset: 0x001746B4
	[DebuggerHidden]
	public Class62(T Action, U qid, V removeExcessItems, W type)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = qid;
		this.Gparam_2 = removeExcessItems;
		this.Gparam_3 = type;
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0026EB44 File Offset: 0x0026CD44
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class62<T, U, V, W> @class = value as Class62<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0026EBC4 File Offset: 0x0026CDC4
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-239088981 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0026EC2C File Offset: 0x0026CE2C
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, qid = {1}, removeExcessItems = {2}, type = {3} }}";
		object[] array = new object[4];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		int num3 = 2;
		V gparam_3 = this.Gparam_2;
		array[num3] = ((gparam_3 != null) ? gparam_3.ToString() : null);
		int num4 = 3;
		W gparam_4 = this.Gparam_3;
		array[num4] = ((gparam_4 != null) ? gparam_4.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000AB RID: 171
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000AC RID: 172
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000AD RID: 173
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000AE RID: 174
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
