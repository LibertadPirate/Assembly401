using System;
using System.Collections.Generic;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x0200217C RID: 8572
public interface GInterface518 : IDisposable
{
	// Token: 0x06010A7B RID: 68219
	void Run();

	// Token: 0x06010A7C RID: 68220
	void CheckUseItemCounter(string target, float count, string locationId, List<string> zoneIds);

	// Token: 0x06010A7D RID: 68221
	void CheckShootFlareCounter(string zoneID);

	// Token: 0x06010A7E RID: 68222
	void CheckHealthEffectsCounter(HealthEffects effects, string locationId, List<string> zoneIds);

	// Token: 0x06010A7F RID: 68223
	void CheckTriggerConditionCounter(string target, HealthEffects effects, string locationId);

	// Token: 0x06010A80 RID: 68224
	void CheckExitConditionCounters(ExitStatus exitStatus, float pastTime, string locationId, string exitName, HealthEffects effects, List<string> zoneIds);

	// Token: 0x06010A81 RID: 68225
	void CheckKillConditionCounter(string target, string enemyProfileId, List<string> targetEquipment, [CanBeNull] Item weapon, EBodyPart bodyPart, string locationId, float distance, string role, int hour, HealthEffects enemyEffects, HealthEffects effects, List<string> zoneIds, string[] buffs);

	// Token: 0x06010A82 RID: 68226
	void CheckShotConditionCounter(string target, string enemyProfileId, List<string> targetEquipment, [CanBeNull] Item weapon, EBodyPart bodyPart, string locationId, float distance, string role, int hour, HealthEffects enemyEffects, HealthEffects effects, List<string> zoneIds, string[] buffs);
}
