using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200005A RID: 90
[CompilerGenerated]
public class Class88<T, U>
{
	// Token: 0x170000FC RID: 252
	// (get) Token: 0x0600025C RID: 604 RVA: 0x00176B41 File Offset: 0x00174D41
	public T Prop_0
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x0600025D RID: 605 RVA: 0x00176B49 File Offset: 0x00174D49
	public U keyName
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00176B51 File Offset: 0x00174D51
	[DebuggerHidden]
	public Class88(T gparam_2, U keyName)
	{
		this.Gparam_0 = gparam_2;
		this.Gparam_1 = keyName;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00270D20 File Offset: 0x0026EF20
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class88<T, U> @class = value as Class88<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00176B67 File Offset: 0x00174D67
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-1873897747 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00270D70 File Offset: 0x0026EF70
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ <>h__TransparentIdentifier0 = {0}, keyName = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x040000FC RID: 252
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040000FD RID: 253
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
