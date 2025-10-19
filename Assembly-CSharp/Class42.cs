using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x0200002C RID: 44
[CompilerGenerated]
public class Class42<T, U>
{
	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600010E RID: 270 RVA: 0x00175EE5 File Offset: 0x001740E5
	public T Name
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x0600010F RID: 271 RVA: 0x00175EED File Offset: 0x001740ED
	public U Users
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00175EF5 File Offset: 0x001740F5
	[DebuggerHidden]
	public Class42(T Name, U Users)
	{
		this.Gparam_0 = Name;
		this.Gparam_1 = Users;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0026CED4 File Offset: 0x0026B0D4
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class42<T, U> @class = value as Class42<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00175F0B File Offset: 0x0017410B
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (1867509807 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0026CF24 File Offset: 0x0026B124
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ Name = {0}, Users = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000066 RID: 102
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000067 RID: 103
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
