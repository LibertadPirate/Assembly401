using System;
using BitPacking;
using EFT;

// Token: 0x020010FF RID: 4351
public struct GStruct243
{
	// Token: 0x17001495 RID: 5269
	// (get) Token: 0x06008737 RID: 34615 RVA: 0x0048ECC0 File Offset: 0x0048CEC0
	public bool Boolean_0
	{
		get
		{
			return this.ChangeFireMode.ChangeFireMode || this.IsInImportantState || this.ToggleAim || this.ExamineWeapon || this.CheckAmmo || this.CheckChamber || this.CheckFireMode || this.ToggleTacticalCombo.ToggleTacticalCombo || this.ChangeSightsMode.ChangeSightMode || this.LauncherRangeStatePacket.ChangeLauncherRange || this.ToggleLauncher || this.FiredShotInfos != null || this.FlareShotInfo.WasShot || this.FlareShotInfo.StartOneShotFire || this.EnableInventoryPacket.EnableInventory || this.HideWeaponPacket.HideWeapon || this.ReloadMagPacket.Reload || this.LauncherReloadInfo.Reload || this.QuickReloadMagPacket.Reload || this.ReloadWithAmmoPacket.Reload || this.ReloadBarrelsPacket.Reload || this.ShotsForApprovement.Length > 0 || this.Gesture != EInteraction.None || this.CompassPacket.Toggle || this.ReloadBoltAction || this.RollCylinderPacket.RollCylinder || this.SetLeftStancePacket.HasNewValue || this.RocketShotInfo.HasCriticalData || this.ToggleBipod;
		}
	}

	// Token: 0x17001496 RID: 5270
	// (get) Token: 0x06008738 RID: 34616 RVA: 0x0048EE4C File Offset: 0x0048D04C
	public bool Boolean_1
	{
		get
		{
			return this.ReloadMagPacket.Reload || this.ReloadBarrelsPacket.Reload || this.ReloadWithAmmoPacket.Reload || this.QuickReloadMagPacket.Reload || this.LauncherReloadInfo.Reload;
		}
	}

	// Token: 0x06008739 RID: 34617 RVA: 0x0048EE9C File Offset: 0x0048D09C
	public static void DeserializeDiffUsing(IDataReader reader, ref GStruct243 firearmPacket, GStruct243 prevFrame)
	{
		GStruct236.DeserializeDiffUsing(reader, ref firearmPacket.ChangeFireMode);
		firearmPacket.ToggleAim = reader.ReadBool();
		if (firearmPacket.ToggleAim)
		{
			firearmPacket.AimingIndex = reader.ReadLimitedInt32(-1, 15);
		}
		firearmPacket.ExamineWeapon = reader.ReadBool();
		firearmPacket.CheckAmmo = reader.ReadBool();
		firearmPacket.CheckChamber = reader.ReadBool();
		firearmPacket.CheckFireMode = reader.ReadBool();
		firearmPacket.ToggleLauncher = reader.ReadBool();
		firearmPacket.ReloadBoltAction = reader.ReadBool();
		firearmPacket.ToggleBipod = reader.ReadBool();
		GStruct248.Serialize(reader, ref firearmPacket.RollCylinderPacket);
		if (reader.ReadBool())
		{
			firearmPacket.Gesture = (EInteraction)reader.ReadLimitedInt32(0, GClass2075.Count - 1);
		}
		reader.Serialize(ref firearmPacket.FlareShotInfo);
		reader.Serialize(ref firearmPacket.RocketShotInfo);
		reader.Serialize(ref firearmPacket.LauncherReloadInfo);
		reader.Serialize(ref firearmPacket.CompassPacket);
		GStruct238.Serialize(reader, ref firearmPacket.ToggleTacticalCombo);
		GStruct241.Serialize(reader, ref firearmPacket.ChangeSightsMode);
		GStruct240.Serialize(reader, ref firearmPacket.LauncherRangeStatePacket);
		firearmPacket.FiredShotInfos = GStruct235.Deserialize(reader);
		reader.Serialize(ref firearmPacket.EnableInventoryPacket);
		reader.Serialize(ref firearmPacket.HideWeaponPacket);
		GStruct245.DeserializeDiffUsing(reader, ref firearmPacket.ReloadMagPacket, prevFrame.ReloadMagPacket);
		GStruct246.DeserializeDiffUsing(reader, ref firearmPacket.QuickReloadMagPacket, prevFrame.QuickReloadMagPacket);
		GStruct249.Serialize(reader, ref firearmPacket.CylinderMagStatusPacket);
		GStruct250.Serialize(reader, ref firearmPacket.ReloadWithAmmoPacket);
		GStruct247.Serialize(reader, ref firearmPacket.ReloadBarrelsPacket);
		reader.Serialize(ref firearmPacket.ShotsForApprovement);
		firearmPacket.IsInImportantState = reader.ReadBool();
		GStruct244.Serialize(reader, ref firearmPacket.SetLeftStancePacket);
	}

	// Token: 0x0600873A RID: 34618 RVA: 0x0048F03C File Offset: 0x0048D23C
	public static void SerializeDiffUsing(GInterface131 writer, GStruct243 current, GStruct243 prevFrame)
	{
		GStruct236.SerializeDiffUsing(writer, current.ChangeFireMode);
		writer.Write(current.ToggleAim);
		if (current.ToggleAim)
		{
			writer.WriteLimitedInt32(current.AimingIndex, -1, 15, BitPackingTag.ScopeIndexInsideSight0);
		}
		writer.Write(current.ExamineWeapon);
		writer.Write(current.CheckAmmo);
		writer.Write(current.CheckChamber);
		writer.Write(current.CheckFireMode);
		writer.Write(current.ToggleLauncher);
		writer.Write(current.ReloadBoltAction);
		writer.Write(current.ToggleBipod);
		GStruct248.Serialize(writer, ref current.RollCylinderPacket);
		bool flag = current.Gesture > EInteraction.None;
		writer.Write(flag);
		if (flag)
		{
			int gesture = (int)current.Gesture;
			writer.WriteLimitedInt32(gesture, 0, GClass2075.Count - 1, BitPackingTag.HandsChangePacket14);
		}
		writer.Serialize(ref current.FlareShotInfo);
		writer.Serialize(ref current.RocketShotInfo);
		writer.Serialize(ref current.LauncherReloadInfo);
		writer.Serialize(ref current.CompassPacket);
		GStruct238.Serialize(writer, ref current.ToggleTacticalCombo);
		GStruct241.Serialize(writer, ref current.ChangeSightsMode);
		GStruct240.Serialize(writer, ref current.LauncherRangeStatePacket);
		GStruct235.Serialize(writer, ref current.FiredShotInfos);
		writer.Serialize(ref current.EnableInventoryPacket);
		writer.Serialize(ref current.HideWeaponPacket);
		GStruct245.SerializeDiffUsing(writer, current.ReloadMagPacket, prevFrame.ReloadMagPacket);
		GStruct246.SerializeDiffUsing(writer, current.QuickReloadMagPacket, prevFrame.QuickReloadMagPacket);
		GStruct249.Serialize(writer, ref current.CylinderMagStatusPacket);
		GStruct250.Serialize(writer, ref current.ReloadWithAmmoPacket);
		GStruct247.Serialize(writer, ref current.ReloadBarrelsPacket);
		writer.Serialize(ref current.ShotsForApprovement);
		writer.Write(current.IsInImportantState);
		GStruct244.Serialize(writer, ref current.SetLeftStancePacket);
	}

	// Token: 0x0600873B RID: 34619 RVA: 0x001D220E File Offset: 0x001D040E
	public void Add(GStruct235 firedShotInfo)
	{
		firedShotInfo.AttachTo(ref this.FiredShotInfos);
	}

	// Token: 0x0600873C RID: 34620 RVA: 0x0048F200 File Offset: 0x0048D400
	public bool HasShotsRealShots()
	{
		for (GStruct235? gstruct = this.FiredShotInfos; gstruct != null; gstruct = gstruct.Value.GetNested<GStruct235>())
		{
			if (gstruct.Value.EShotType != EShotType.DryFire)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600873D RID: 34621 RVA: 0x0048F240 File Offset: 0x0048D440
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}, {12}: {13}, {14}: {15}, {16}: {17}, {18}: {19}, {20}: {21}, {22}: {23}, {24}: {25}, {26}: {27}, {28}: {29}, {30}: {31}, {32}: {33}, {34}: {35}, {36}: {37}, {38}: {39}, {40}: {41}, {42}: {43}, {44}: {45}", new object[]
		{
			"ChangeFireMode",
			this.ChangeFireMode,
			"ChangeCalibrationPoint",
			this.ChangeCalibrationPoint,
			"ToggleAim",
			this.ToggleAim,
			"AimingIndex",
			this.AimingIndex,
			"ExamineWeapon",
			this.ExamineWeapon,
			"CheckAmmo",
			this.CheckAmmo,
			"CheckChamber",
			this.CheckChamber,
			"ToggleLauncher",
			this.ToggleLauncher,
			"ToggleBipod",
			this.ToggleBipod,
			"HideWeaponPacket",
			this.HideWeaponPacket,
			"ToggleTacticalCombo",
			this.ToggleTacticalCombo,
			"ChangeSightsMode",
			this.ChangeSightsMode,
			"FiredShotInfos",
			this.FiredShotInfos,
			"LauncherReloadInfo",
			this.LauncherReloadInfo,
			"EnableInventoryPacket",
			this.EnableInventoryPacket,
			"ReloadMagPacket",
			this.ReloadMagPacket,
			"QuickReloadMagPacket",
			this.QuickReloadMagPacket,
			"ReloadWithAmmoPacket",
			this.ReloadWithAmmoPacket,
			"ReloadBarrelsPacket",
			this.ReloadBarrelsPacket,
			"ShotsForApprovement",
			this.ShotsForApprovement,
			"IsInImportantState",
			this.IsInImportantState,
			"Gesture",
			this.Gesture,
			"TimeStamp",
			this.TimeStamp
		});
	}

	// Token: 0x040070DE RID: 28894
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x040070DF RID: 28895
	[NonSerialized]
	public const int Int_1 = 15;

	// Token: 0x040070E0 RID: 28896
	public GStruct236 ChangeFireMode;

	// Token: 0x040070E1 RID: 28897
	public bool ChangeCalibrationPoint;

	// Token: 0x040070E2 RID: 28898
	public bool ToggleAim;

	// Token: 0x040070E3 RID: 28899
	public int AimingIndex;

	// Token: 0x040070E4 RID: 28900
	public bool ExamineWeapon;

	// Token: 0x040070E5 RID: 28901
	public bool CheckAmmo;

	// Token: 0x040070E6 RID: 28902
	public bool CheckChamber;

	// Token: 0x040070E7 RID: 28903
	public bool CheckFireMode;

	// Token: 0x040070E8 RID: 28904
	public bool ToggleLauncher;

	// Token: 0x040070E9 RID: 28905
	public bool ReloadBoltAction;

	// Token: 0x040070EA RID: 28906
	public bool ToggleBipod;

	// Token: 0x040070EB RID: 28907
	public GStruct238 ToggleTacticalCombo;

	// Token: 0x040070EC RID: 28908
	public GStruct241 ChangeSightsMode;

	// Token: 0x040070ED RID: 28909
	public GStruct240 LauncherRangeStatePacket;

	// Token: 0x040070EE RID: 28910
	public GStruct235? FiredShotInfos;

	// Token: 0x040070EF RID: 28911
	public GStruct373 FlareShotInfo;

	// Token: 0x040070F0 RID: 28912
	public GStruct384 RocketShotInfo;

	// Token: 0x040070F1 RID: 28913
	public GStruct381 LauncherReloadInfo;

	// Token: 0x040070F2 RID: 28914
	public GStruct372 EnableInventoryPacket;

	// Token: 0x040070F3 RID: 28915
	public GStruct376 HideWeaponPacket;

	// Token: 0x040070F4 RID: 28916
	public GStruct245 ReloadMagPacket;

	// Token: 0x040070F5 RID: 28917
	public GStruct246 QuickReloadMagPacket;

	// Token: 0x040070F6 RID: 28918
	public GStruct250 ReloadWithAmmoPacket;

	// Token: 0x040070F7 RID: 28919
	public GStruct247 ReloadBarrelsPacket;

	// Token: 0x040070F8 RID: 28920
	public GStruct382<GStruct444> ShotsForApprovement;

	// Token: 0x040070F9 RID: 28921
	public GStruct367 CompassPacket;

	// Token: 0x040070FA RID: 28922
	public GStruct266 RadioTransmitterPacket;

	// Token: 0x040070FB RID: 28923
	public GStruct179 LighthouseTraderZoneDataPacket;

	// Token: 0x040070FC RID: 28924
	public GStruct249 CylinderMagStatusPacket;

	// Token: 0x040070FD RID: 28925
	public GStruct248 RollCylinderPacket;

	// Token: 0x040070FE RID: 28926
	public bool IsInImportantState;

	// Token: 0x040070FF RID: 28927
	public EInteraction Gesture;

	// Token: 0x04007100 RID: 28928
	public float TimeStamp;

	// Token: 0x04007101 RID: 28929
	public GStruct244 SetLeftStancePacket;
}
