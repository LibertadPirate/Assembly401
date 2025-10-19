using System;
using Diz.LanguageExtensions;

// Token: 0x02001AF8 RID: 6904
public abstract class GClass1613 : Error
{
	// Token: 0x170023E7 RID: 9191
	// (get) Token: 0x0600D22D RID: 53805
	public abstract string Description { get; }

	// Token: 0x0600D22E RID: 53806 RVA: 0x0020296B File Offset: 0x00200B6B
	public GClass1613(BaseDescriptorClass descriptor)
	{
		this.Type_0 = descriptor.GetType();
	}

	// Token: 0x0600D22F RID: 53807 RVA: 0x0020297F File Offset: 0x00200B7F
	public override string ToString()
	{
		return "RestrictedOperationError: (_descriptorType) " + this.Description + ".";
	}

	// Token: 0x0400A2B4 RID: 41652
	[NonSerialized]
	public Type Type_0;
}
