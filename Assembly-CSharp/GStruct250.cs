using System;
using BitPacking;

// Token: 0x02001106 RID: 4358
public struct GStruct250
{
	// Token: 0x0600874C RID: 34636 RVA: 0x0048F5D4 File Offset: 0x0048D7D4
	public static void Serialize(ISerializer serializer, ref GStruct250 reloadWithAmmoPacket)
	{
		serializer.Serialize(ref reloadWithAmmoPacket.Reload);
		if (reloadWithAmmoPacket.Reload)
		{
			serializer.Serialize(ref reloadWithAmmoPacket.FastReload);
			serializer.Serialize<GStruct250.EReloadWithAmmoStatus>(ref reloadWithAmmoPacket.ReloadWithAmmoStatus);
			if (reloadWithAmmoPacket.ReloadWithAmmoStatus == GStruct250.EReloadWithAmmoStatus.StartReload || reloadWithAmmoPacket.ReloadWithAmmoStatus == GStruct250.EReloadWithAmmoStatus.EndReload)
			{
				int num = (reloadWithAmmoPacket.AmmoIds == null) ? 0 : reloadWithAmmoPacket.AmmoIds.Length;
				serializer.SerializeLimitedInt32(ref num, 0, 63, BitPackingTag.AmmoIdsLength);
				if (reloadWithAmmoPacket.AmmoIds == null && num > 0)
				{
					reloadWithAmmoPacket.AmmoIds = new string[num];
				}
				for (int i = 0; i < num; i++)
				{
					serializer.SerializeLimitedString(ref reloadWithAmmoPacket.AmmoIds[i], ' ', 'z', BitPackingTag.ReloadWithAmmoAmmoIds, new uint?(1600U));
				}
			}
			if (reloadWithAmmoPacket.ReloadWithAmmoStatus == GStruct250.EReloadWithAmmoStatus.EndReload)
			{
				serializer.SerializeLimitedInt32(ref reloadWithAmmoPacket.AmmoLoadedToMag, 0, 63, BitPackingTag.AmmoLoadedToMag);
			}
		}
	}

	// Token: 0x0600874D RID: 34637 RVA: 0x0048F6AC File Offset: 0x0048D8AC
	public override string ToString()
	{
		return string.Format("Reload: {0}, ReloadWithAmmoStatus: {1}, AmmoLoadedToMag: {2}, AmmoIds: {3}", new object[]
		{
			this.Reload,
			this.ReloadWithAmmoStatus,
			this.AmmoLoadedToMag,
			(this.AmmoIds == null) ? "null" : string.Join(", ", this.AmmoIds)
		});
	}

	// Token: 0x04007113 RID: 28947
	[NonSerialized]
	public const int Int_0 = 63;

	// Token: 0x04007114 RID: 28948
	[NonSerialized]
	public const int Int_1 = 3;

	// Token: 0x04007115 RID: 28949
	public bool Reload;

	// Token: 0x04007116 RID: 28950
	public bool FastReload;

	// Token: 0x04007117 RID: 28951
	public GStruct250.EReloadWithAmmoStatus ReloadWithAmmoStatus;

	// Token: 0x04007118 RID: 28952
	public int AmmoLoadedToMag;

	// Token: 0x04007119 RID: 28953
	public string[] AmmoIds;

	// Token: 0x0400711A RID: 28954
	public int[] ShellsIds;

	// Token: 0x020029FA RID: 10746
	public enum EReloadWithAmmoStatus
	{
		// Token: 0x0400EF4F RID: 61263
		None,
		// Token: 0x0400EF50 RID: 61264
		StartReload,
		// Token: 0x0400EF51 RID: 61265
		EndReload,
		// Token: 0x0400EF52 RID: 61266
		AbortReload
	}
}
