using System;

// Token: 0x020019E9 RID: 6633
public class PocketsItemClass : SearchableItemItemClass
{
	// Token: 0x170021E8 RID: 8680
	// (get) Token: 0x0600CB36 RID: 52022 RVA: 0x001FE24E File Offset: 0x001FC44E
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600CB37 RID: 52023 RVA: 0x001FE251 File Offset: 0x001FC451
	public PocketsItemClass(string id, PocketsTemplateClass template) : base(id, template)
	{
	}
}
