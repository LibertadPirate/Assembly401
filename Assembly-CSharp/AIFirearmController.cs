using System;
using EFT;
using UnityEngine;

// Token: 0x02000796 RID: 1942
public class AIFirearmController : Player.FirearmController
{
	// Token: 0x17000A1B RID: 2587
	// (get) Token: 0x060040C2 RID: 16578 RVA: 0x001A2B9E File Offset: 0x001A0D9E
	public override Vector3 WeaponDirection
	{
		get
		{
			return this._player.LookDirection;
		}
	}
}
