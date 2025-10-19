using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020004AC RID: 1196
public class ScatteringSettingsClass
{
	// Token: 0x0600288A RID: 10378 RVA: 0x00314DD0 File Offset: 0x00312FD0
	public ScatteringSettingsClass(GClass612[] scatterings)
	{
		this.CurrentScattering = new GClass612();
		if (scatterings == null)
		{
			Debug.LogError("Scattrings is NULL check backend");
			return;
		}
		for (int i = 0; i < scatterings.Length; i++)
		{
			GClass612 gclass = new GClass612(scatterings[i], null);
			this.Dictionary_0.Add(gclass.Name, gclass);
		}
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x00314E34 File Offset: 0x00313034
	public void Check(BotGlobalsScatteringSettings settings)
	{
		this.CurrentScattering.Check(settings);
		foreach (KeyValuePair<string, GClass612> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Check(settings);
		}
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x00314E9C File Offset: 0x0031309C
	public void SetWeapon(Weapon weapon)
	{
		GClass612 currentScattering;
		if (this.Dictionary_0.TryGetValue(weapon.Template.weapClass, out currentScattering))
		{
			this.CurrentScattering = currentScattering;
			return;
		}
		Debug.LogError("back end no json ype for scattering for weapon.Template.weapClass:" + weapon.Template.weapClass);
	}

	// Token: 0x04001C35 RID: 7221
	public GClass612 CurrentScattering;

	// Token: 0x04001C36 RID: 7222
	[NonSerialized]
	public Dictionary<string, GClass612> Dictionary_0 = new Dictionary<string, GClass612>();
}
