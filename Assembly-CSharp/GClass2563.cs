using System;

// Token: 0x0200150A RID: 5386
public abstract class GClass2563 : NotificationAbstractClass, IEquatable<GClass2563>
{
	// Token: 0x0600AB0E RID: 43790 RVA: 0x004FE46C File Offset: 0x004FC66C
	public override bool Equals(object obj)
	{
		if (this != obj)
		{
			GClass2563 gclass = obj as GClass2563;
			return gclass != null && this.Equals(gclass);
		}
		return true;
	}

	// Token: 0x0600AB0F RID: 43791 RVA: 0x001E9E40 File Offset: 0x001E8040
	public bool Equals(GClass2563 other)
	{
		return other != null && (this == other || (this.Icon == other.Icon && string.Equals(this.Description, other.Description, StringComparison.InvariantCultureIgnoreCase)));
	}

	// Token: 0x0600AB10 RID: 43792 RVA: 0x001E9E6F File Offset: 0x001E806F
	public GClass2563()
	{
	}
}
