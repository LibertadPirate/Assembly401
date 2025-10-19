using System;

// Token: 0x02000CEB RID: 3307
public class GAttribute19 : Attribute
{
	// Token: 0x0600669D RID: 26269 RVA: 0x001BCA23 File Offset: 0x001BAC23
	public GAttribute19(Type convertedType)
	{
		this.Type_0 = convertedType;
	}

	// Token: 0x0600669E RID: 26270 RVA: 0x00424524 File Offset: 0x00422724
	public GInterface122 GetConverter()
	{
		if (!typeof(GInterface122).IsAssignableFrom(this.Type_0))
		{
			throw new Exception(string.Format("{0} supposed to implement {1}", this.Type_0, typeof(GInterface122)));
		}
		return Activator.CreateInstance(this.Type_0) as GInterface122;
	}

	// Token: 0x040059F3 RID: 23027
	[NonSerialized]
	public Type Type_0;
}
