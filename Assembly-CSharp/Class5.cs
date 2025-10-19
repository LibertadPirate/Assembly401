using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Token: 0x02000007 RID: 7
[CompilerGenerated]
public class Class5<T, U>
{
	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000029 RID: 41 RVA: 0x001755B6 File Offset: 0x001737B6
	public T version
	{
		get
		{
			return this.Gparam_0;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x0600002A RID: 42 RVA: 0x001755BE File Offset: 0x001737BE
	public U develop
	{
		get
		{
			return this.Gparam_1;
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x001755C6 File Offset: 0x001737C6
	[DebuggerHidden]
	public Class5(T version, U develop)
	{
		this.Gparam_0 = version;
		this.Gparam_1 = develop;
	}

	// Token: 0x0600002C RID: 44 RVA: 0x0026AC7C File Offset: 0x00268E7C
	[DebuggerHidden]
	public override bool Equals(object value)
	{
		Class5<T, U> @class = value as Class5<T, U>;
		return this == @class || (@class != null && EqualityComparer<T>.Default.Equals(this.Gparam_0, @class.Gparam_0) && EqualityComparer<U>.Default.Equals(this.Gparam_1, @class.Gparam_1));
	}

	// Token: 0x0600002D RID: 45 RVA: 0x001755DC File Offset: 0x001737DC
	[DebuggerHidden]
	public override int GetHashCode()
	{
		return (-1274022377 + EqualityComparer<T>.Default.GetHashCode(this.Gparam_0)) * -1521134295 + EqualityComparer<U>.Default.GetHashCode(this.Gparam_1);
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0026ACCC File Offset: 0x00268ECC
	[DebuggerHidden]
	public override string ToString()
	{
		IFormatProvider provider = null;
		string format = "{{ version = {0}, develop = {1} }}";
		object[] array = new object[2];
		int num = 0;
		T gparam_ = this.Gparam_0;
		array[num] = ((gparam_ != null) ? gparam_.ToString() : null);
		int num2 = 1;
		U gparam_2 = this.Gparam_1;
		array[num2] = ((gparam_2 != null) ? gparam_2.ToString() : null);
		return string.Format(provider, format, array);
	}

	// Token: 0x04000015 RID: 21
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04000016 RID: 22
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[NonSerialized]
	public U Gparam_1;
}
