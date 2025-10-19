using System;
using EFT;
using UnityEngine;

// Token: 0x0200046E RID: 1134
public class GClass582
{
	// Token: 0x06002528 RID: 9512 RVA: 0x0018F9AD File Offset: 0x0018DBAD
	public GClass582(IPlayer player, Vector3 position)
	{
		this.Player = player;
		this.Position = position;
		this.Time = UnityEngine.Time.time;
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x0030BE2C File Offset: 0x0030A02C
	public override string ToString()
	{
		string str = "P:";
		Vector3 position = this.Position;
		return str + position.ToString() + ",  T:" + this.Time.ToString();
	}

	// Token: 0x04001A48 RID: 6728
	public float Time;

	// Token: 0x04001A49 RID: 6729
	public IPlayer Player;

	// Token: 0x04001A4A RID: 6730
	public Vector3 Position;
}
