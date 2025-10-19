using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x02000D5E RID: 3422
public class BackendConfigClass
{
	// Token: 0x04005CB5 RID: 23733
	[JsonProperty("config")]
	public BackendConfigSettingsClass Config;

	// Token: 0x04005CB6 RID: 23734
	public Dictionary<string, GClass1405> ItemPresets;

	// Token: 0x04005CB7 RID: 23735
	public Dictionary<string, int> LocationInfection;

	// Token: 0x04005CB8 RID: 23736
	[JsonProperty("bot_presets")]
	public BotPresetClass[] BotPresets;

	// Token: 0x04005CB9 RID: 23737
	[JsonProperty("BotWeaponScatterings")]
	public GClass612[] BotWeaponScatterings;
}
