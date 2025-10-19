using System;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x02000F2A RID: 3882
public class GClass1678
{
	// Token: 0x06007957 RID: 31063 RVA: 0x00464E54 File Offset: 0x00463054
	public static explicit operator GClass1678(GamePerson person)
	{
		return new GClass1678
		{
			Id = person.Id,
			ProfileId = person.ProfileId,
			Name = person.name,
			Position = person.transform.position,
			Rotation = person.transform.rotation,
			Category = person.Category,
			Side = person.Side,
			GroupId = person.GroupId,
			Infiltration = person.Infiltration
		};
	}

	// Token: 0x04006651 RID: 26193
	public int Id;

	// Token: 0x04006652 RID: 26194
	public string ProfileId;

	// Token: 0x04006653 RID: 26195
	public string Name;

	// Token: 0x04006654 RID: 26196
	public Vector3 Position;

	// Token: 0x04006655 RID: 26197
	public Quaternion Rotation;

	// Token: 0x04006656 RID: 26198
	public ESpawnCategory Category;

	// Token: 0x04006657 RID: 26199
	public EPlayerSide Side;

	// Token: 0x04006658 RID: 26200
	public string GroupId;

	// Token: 0x04006659 RID: 26201
	public string Infiltration;
}
