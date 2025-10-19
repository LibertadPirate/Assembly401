using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002E RID: 46
[CompilerGenerated]
public class Class44<T, U, V, W>
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x0600011C RID: 284 RVA: 0x00175F7F File Offset: 0x0017417F
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x0600011D RID: 285 RVA: 0x00175F87 File Offset: 0x00174187
	public U TraderId
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600011E RID: 286 RVA: 0x00175F8F File Offset: 0x0017418F
	public V TransferTax
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x0600011F RID: 287 RVA: 0x00175F97 File Offset: 0x00174197
	public W TransferredItems
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00175F9F File Offset: 0x0017419F
	[DebuggerHidden]
	public Class44(T Action, U TraderId, V TransferTax, W TransferredItems)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = TraderId;
		this.Gparam_2 = TransferTax;
		this.Gparam_3 = TransferredItems;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0026D13C File Offset: 0x0026B33C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class44<T, U, V, W> @class = value as Class44<T, U, V, W>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3));
	}

	// Token: 0x06000122 RID: 290 RVA: 0x0026D1BC File Offset: 0x0026B3BC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (((-1002955147 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0026D224 File Offset: 0x0026B424
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, TraderId = {1}, TransferTax = {2}, TransferredItems = {3} }}";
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

	// Token: 0x0400006C RID: 108
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400006D RID: 109
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x0400006E RID: 110
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x0400006F RID: 111
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;
}
