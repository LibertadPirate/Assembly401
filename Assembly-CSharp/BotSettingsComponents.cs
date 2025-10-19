using System;
using System.Diagnostics;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020004B8 RID: 1208
public class BotSettingsComponents
{
	// Token: 0x060028E9 RID: 10473 RVA: 0x00317D74 File Offset: 0x00315F74
	public static BotSettingsComponents Create(string pvp, [CanBeNull] string pve, BotDifficulty d, WildSpawnType role)
	{
		string json = pvp;
		if (pve != null)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			pve = pve.Replace("\n", "");
			pve = pve.Replace("\\", "");
			pvp = GClass619.DoMerge(pve, pvp, "Mind");
			pvp = GClass619.DoMerge(pve, pvp, "Lay");
			pvp = GClass619.DoMerge(pve, pvp, "Aiming");
			pvp = GClass619.DoMerge(pve, pvp, "Look");
			pvp = GClass619.DoMerge(pve, pvp, "Shoot");
			pvp = GClass619.DoMerge(pve, pvp, "Move");
			pvp = GClass619.DoMerge(pve, pvp, "Grenade");
			pvp = GClass619.DoMerge(pve, pvp, "Cover");
			pvp = GClass619.DoMerge(pve, pvp, "Patrol");
			pvp = GClass619.DoMerge(pve, pvp, "Hearing");
			pvp = GClass619.DoMerge(pve, pvp, "Boss");
			pvp = GClass619.DoMerge(pve, pvp, "Change");
			pvp = GClass619.DoMerge(pve, pvp, "Scattering");
			stopwatch.Stop();
		}
		Stopwatch stopwatch2 = new Stopwatch();
		stopwatch2.Start();
		BotSettingsComponents botSettingsComponents;
		try
		{
			botSettingsComponents = pvp.ParseJsonTo(Array.Empty<JsonConverter>());
			if (!Application.isPlaying)
			{
				UnityEngine.Debug.LogError("Merge complete:" + d.ToString() + "  role:" + role.ToString());
			}
		}
		catch (Exception)
		{
			botSettingsComponents = json.ParseJsonTo(Array.Empty<JsonConverter>());
		}
		stopwatch2.Stop();
		botSettingsComponents.Aiming.Update();
		botSettingsComponents.Look.Update();
		botSettingsComponents.Shoot.Update();
		botSettingsComponents.Move.Update();
		botSettingsComponents.Grenade.Update();
		botSettingsComponents.Cover.Update();
		botSettingsComponents.Patrol.Update();
		botSettingsComponents.Hearing.Update();
		botSettingsComponents.Mind.Update();
		botSettingsComponents.Lay.Update();
		botSettingsComponents.Boss.Update();
		botSettingsComponents.Change.Update();
		botSettingsComponents.Scattering.Update();
		return botSettingsComponents;
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x00317F98 File Offset: 0x00316198
	public BotSettingsComponents Copy()
	{
		return new BotSettingsComponents
		{
			Aiming = this.Aiming,
			Look = this.Look,
			Shoot = this.Shoot,
			Move = this.Move,
			Grenade = this.Grenade,
			Cover = this.Cover,
			Patrol = this.Patrol,
			Hearing = this.Hearing,
			Mind = this.Mind,
			Lay = this.Lay,
			Boss = this.Boss,
			Change = this.Change,
			Scattering = this.Scattering,
			Core = new BotGlobalsCoreSettingsClass(this.Core)
		};
	}

	// Token: 0x04001D41 RID: 7489
	public BotGlobalLayData Lay = new BotGlobalLayData();

	// Token: 0x04001D42 RID: 7490
	public BotGlobalAimingSettings Aiming = new BotGlobalAimingSettings();

	// Token: 0x04001D43 RID: 7491
	public BotGlobalLookData Look = new BotGlobalLookData();

	// Token: 0x04001D44 RID: 7492
	public BotGlobalShootData Shoot = new BotGlobalShootData();

	// Token: 0x04001D45 RID: 7493
	public BotGlobalsMoveSettings Move = new BotGlobalsMoveSettings();

	// Token: 0x04001D46 RID: 7494
	public BotGlobalsGrenadeSettings Grenade = new BotGlobalsGrenadeSettings();

	// Token: 0x04001D47 RID: 7495
	public BotGlobalsChangeSettings Change = new BotGlobalsChangeSettings();

	// Token: 0x04001D48 RID: 7496
	public BotGlobalsCoverSettings Cover = new BotGlobalsCoverSettings();

	// Token: 0x04001D49 RID: 7497
	public BotGlobalPatrolSettings Patrol = new BotGlobalPatrolSettings();

	// Token: 0x04001D4A RID: 7498
	public BotGlobasHearingSettings Hearing = new BotGlobasHearingSettings();

	// Token: 0x04001D4B RID: 7499
	public BotGlobalsMindSettings Mind = new BotGlobalsMindSettings();

	// Token: 0x04001D4C RID: 7500
	public BotGlobalsBossSettings Boss = new BotGlobalsBossSettings();

	// Token: 0x04001D4D RID: 7501
	public BotGlobalsCoreSettingsClass Core = new BotGlobalsCoreSettingsClass();

	// Token: 0x04001D4E RID: 7502
	public BotGlobalsScatteringSettings Scattering = new BotGlobalsScatteringSettings();
}
