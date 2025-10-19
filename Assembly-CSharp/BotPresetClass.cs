using System;
using EFT;

// Token: 0x02000D66 RID: 3430
public class BotPresetClass
{
	// Token: 0x0600691E RID: 26910 RVA: 0x001BE04E File Offset: 0x001BC24E
	public string LogDebugInfo()
	{
		return "Difficulty:" + this.BotDifficulty.ToString() + " Role:" + this.Role.ToString();
	}

	// Token: 0x04005CD8 RID: 23768
	public BotDifficulty BotDifficulty;

	// Token: 0x04005CD9 RID: 23769
	public WildSpawnType Role;

	// Token: 0x04005CDA RID: 23770
	public bool UseThis;

	// Token: 0x04005CDB RID: 23771
	public float VisibleAngle;

	// Token: 0x04005CDC RID: 23772
	public float VisibleDistance;

	// Token: 0x04005CDD RID: 23773
	public float VISIBILITY_CHANGE_SPEED;

	// Token: 0x04005CDE RID: 23774
	public float ScatteringPerMeter;

	// Token: 0x04005CDF RID: 23775
	public float HearingSense;

	// Token: 0x04005CE0 RID: 23776
	public float SCATTERING_DIST_MODIF;

	// Token: 0x04005CE1 RID: 23777
	public float MAX_AIMING_UPGRADE_BY_TIME;

	// Token: 0x04005CE2 RID: 23778
	public float FIRST_CONTACT_ADD_SEC;

	// Token: 0x04005CE3 RID: 23779
	public float COEF_IF_MOVE;
}
