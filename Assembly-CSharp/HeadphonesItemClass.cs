using System;

// Token: 0x020019A1 RID: 6561
public class HeadphonesItemClass : EquipmentItemClass
{
	// Token: 0x0600C9A4 RID: 51620 RVA: 0x001FD21D File Offset: 0x001FB41D
	public HeadphonesItemClass(string id, HeadphonesTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x1700211C RID: 8476
	// (get) Token: 0x0600C9A5 RID: 51621 RVA: 0x001FD227 File Offset: 0x001FB427
	public new HeadphonesTemplateClass Template
	{
		get
		{
			return base.GetTemplate<HeadphonesTemplateClass>();
		}
	}
}
