using System;

// Token: 0x020019D5 RID: 6613
public class MountItemClass : GearModItemClass
{
	// Token: 0x170021DB RID: 8667
	// (get) Token: 0x0600CB15 RID: 51989 RVA: 0x001FE0F0 File Offset: 0x001FC2F0
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<MountTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x170021DC RID: 8668
	// (get) Token: 0x0600CB16 RID: 51990 RVA: 0x001FE0FD File Offset: 0x001FC2FD
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<MountTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600CB17 RID: 51991 RVA: 0x001FE10A File Offset: 0x001FC30A
	public MountItemClass(string id, MountTemplateClass template) : base(id, template)
	{
	}
}
