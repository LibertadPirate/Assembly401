using System;

// Token: 0x02001818 RID: 6168
public abstract class GClass3001
{
	// Token: 0x0600C1DB RID: 49627 RVA: 0x00540F30 File Offset: 0x0053F130
	public static void Serialize(this ISerializer stream, ref GStruct368 current)
	{
		stream.Serialize(ref current.IsAlive);
		if (current.IsAlive)
		{
			return;
		}
		stream.Serialize(ref current.InventoryHashSum);
		stream.Serialize(ref current.Time);
		stream.Serialize(ref current.AccountId, new uint?(1600U));
		stream.Serialize(ref current.ProfileId, new uint?(1600U));
		stream.Serialize(ref current.Nickname, new uint?(1600U));
		stream.Serialize(ref current.Side);
		stream.Serialize(ref current.Status, new uint?(1600U));
		stream.Serialize(ref current.KillerAccountId, new uint?(1600U));
		stream.Serialize(ref current.KillerProfileId, new uint?(1600U));
		stream.Serialize(ref current.KillerName, new uint?(1600U));
		stream.Serialize(ref current.Level);
		stream.Serialize(ref current.WeaponName, new uint?(1600U));
		stream.Serialize(ref current.Role);
		stream.Serialize(ref current.CorpseImpulse);
	}
}
