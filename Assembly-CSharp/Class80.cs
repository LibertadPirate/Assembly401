using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000052 RID: 82
[CompilerGenerated]
public class Class80<T, U, V, W, X>
{
	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000227 RID: 551 RVA: 0x00176965 File Offset: 0x00174B65
	public T Action
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000228 RID: 552 RVA: 0x0017696D File Offset: 0x00174B6D
	public U results
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000229 RID: 553 RVA: 0x00176975 File Offset: 0x00174B75
	public V id
	{
		get
		{
			return this.Gparam_2;
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x0600022A RID: 554 RVA: 0x0017697D File Offset: 0x00174B7D
	public W aid
	{
		get
		{
			return this.Gparam_3;
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x0600022B RID: 555 RVA: 0x00176985 File Offset: 0x00174B85
	public X timestamp
	{
		get
		{
			return this.Gparam_4;
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0017698D File Offset: 0x00174B8D
	[DebuggerHidden]
	public Class80(T Action, U results, V id, W aid, X timestamp)
	{
		this.Gparam_0 = Action;
		this.Gparam_1 = results;
		this.Gparam_2 = id;
		this.Gparam_3 = aid;
		this.Gparam_4 = timestamp;
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00270410 File Offset: 0x0026E610
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class80<T, U, V, W, X> @class = value as Class80<T, U, V, W, X>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1) && EqualityComparer<V>.Default.Equals(this.Gparam_2, @class.Gparam_2) && EqualityComparer<W>.Default.Equals(this.Gparam_3, @class.Gparam_3) && EqualityComparer<X>.Default.Equals(this.Gparam_4, @class.Gparam_4));
	}

	// Token: 0x0600022E RID: 558 RVA: 0x002704A8 File Offset: 0x0026E6A8
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return ((((-364613929 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1)) * -1521134295 + EqualityComparer<V>.Default.GetHashCode(this.Gparam_2)) * -1521134295 + EqualityComparer<W>.Default.GetHashCode(this.Gparam_3)) * -1521134295 + EqualityComparer<X>.Default.GetHashCode(this.Gparam_4);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00270528 File Offset: 0x0026E728
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Action = {0}, results = {1}, id = {2}, aid = {3}, timestamp = {4} }}";
		object[] array = new object[5];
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
		int num5 = 4;
		X gparam_5 = this.Gparam_4;
		array[num5] = ((gparam_5 != null) ? gparam_5.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000E7 RID: 231
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000E8 RID: 232
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;

	// Token: 0x040000E9 RID: 233
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public V Gparam_2;

	// Token: 0x040000EA RID: 234
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public W Gparam_3;

	// Token: 0x040000EB RID: 235
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public X Gparam_4;
}
