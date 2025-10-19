using System;

// Token: 0x020019BB RID: 6587
public class LootContainerItemClass : SearchableItemItemClass
{
	// Token: 0x170021A0 RID: 8608
	// (get) Token: 0x0600CA82 RID: 51842 RVA: 0x001FDB51 File Offset: 0x001FBD51
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600CA83 RID: 51843 RVA: 0x001FDB54 File Offset: 0x001FBD54
	public LootContainerItemClass(string id, LootContainerTemplateClass template) : base(id, template)
	{
	}
}
