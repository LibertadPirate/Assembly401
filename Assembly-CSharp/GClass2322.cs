using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x02001253 RID: 4691
public class GClass2322
{
	// Token: 0x04007B66 RID: 31590
	[JsonProperty("weaponBuilds")]
	public List<WeaponBuildClass> WeaponBuilds = new List<WeaponBuildClass>();

	// Token: 0x04007B67 RID: 31591
	[JsonProperty("equipmentBuilds")]
	public List<GClass3953> EquipmentBuilds = new List<GClass3953>();

	// Token: 0x04007B68 RID: 31592
	[JsonProperty("magazineBuilds")]
	public List<MagazineBuildPresetClass> MagBuilds = new List<MagazineBuildPresetClass>();
}
