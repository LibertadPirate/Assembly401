using System;
using EFT;
using UnityEngine;

// Token: 0x0200112B RID: 4395
public class GClass2095 : GInterface211
{
	// Token: 0x060088DB RID: 35035 RVA: 0x00495F30 File Offset: 0x00494130
	public GClass2095(Player player, Quaternion? intermediateRotation = null, float? timeToApply = null)
	{
		this.Player_0 = player;
		if (!this.IsValid)
		{
			return;
		}
		this.Quaternion_0 = (intermediateRotation ?? this.method_0());
		this.Float_2 = (timeToApply ?? 1f);
	}

	// Token: 0x170014BA RID: 5306
	// (get) Token: 0x060088DC RID: 35036 RVA: 0x001D3267 File Offset: 0x001D1467
	public bool IsValid
	{
		get
		{
			return this.Player_0 != null && this.Player_0.BtrInteractionSide != null;
		}
	}

	// Token: 0x060088DD RID: 35037 RVA: 0x00495F94 File Offset: 0x00494194
	public Quaternion method_0()
	{
		ValueTuple<Vector3, Vector3> valueTuple = (this.Player_0.BtrState >= EPlayerBtrState.Inside) ? this.Player_0.BtrInteractionSide.GoOutPoints() : this.Player_0.BtrInteractionSide.GoInPoints();
		return Quaternion.LookRotation(valueTuple.Item2 - valueTuple.Item1);
	}

	// Token: 0x060088DE RID: 35038 RVA: 0x00495FE8 File Offset: 0x004941E8
	public Quaternion GetRotation()
	{
		if (this.Float_2 > 0f)
		{
			this.Quaternion_0 = Quaternion.Slerp(this.Quaternion_0, this.method_0(), Time.deltaTime * 6f);
			this.Float_2 -= Time.deltaTime;
		}
		else
		{
			this.Quaternion_0 = this.method_0();
		}
		return this.Quaternion_0;
	}

	// Token: 0x040071ED RID: 29165
	[NonSerialized]
	public const float Float_0 = 6f;

	// Token: 0x040071EE RID: 29166
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x040071EF RID: 29167
	[NonSerialized]
	public Player Player_0;

	// Token: 0x040071F0 RID: 29168
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x040071F1 RID: 29169
	[NonSerialized]
	public float Float_2;
}
