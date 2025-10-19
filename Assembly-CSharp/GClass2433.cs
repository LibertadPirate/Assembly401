using System;
using Comfort.Common;
using EFT;

// Token: 0x020013CD RID: 5069
public class GClass2433 : GClass2431
{
	// Token: 0x0600A265 RID: 41573 RVA: 0x001E3F52 File Offset: 0x001E2152
	public override void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
	{
		base.ApplySkillsAndBuffsOnInit(skillManager);
		base.Int32_0 = 1;
		if (skillManager.EliteCrafting.Value)
		{
			this.SetExtraAvailableProductions();
		}
		this.UpdateProductionTimeReduction(skillManager.SingleCraftTimeReduce);
	}

	// Token: 0x0600A266 RID: 41574 RVA: 0x004E88AC File Offset: 0x004E6AAC
	public void SetExtraAvailableProductions()
	{
		BackendConfigSettingsClass.GClass1757 crafting = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.Crafting;
		base.Int32_0 = (int)crafting.EliteExtraProductions + 1;
	}
}
