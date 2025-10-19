using System;
using EFT;
using UnityEngine;

// Token: 0x0200112A RID: 4394
public class GClass2094 : GInterface211
{
	// Token: 0x060088D8 RID: 35032 RVA: 0x00495E90 File Offset: 0x00494090
	public GClass2094(Player player, Quaternion? intermediateRotation = null)
	{
		this.Transform_0 = player.CameraContainer.transform;
		if (!this.IsValid)
		{
			return;
		}
		this.Quaternion_0 = (intermediateRotation ?? this.Transform_0.rotation);
	}

	// Token: 0x170014B9 RID: 5305
	// (get) Token: 0x060088D9 RID: 35033 RVA: 0x001D3259 File Offset: 0x001D1459
	public bool IsValid
	{
		get
		{
			return this.Transform_0 != null;
		}
	}

	// Token: 0x060088DA RID: 35034 RVA: 0x00495EE4 File Offset: 0x004940E4
	public Quaternion GetRotation()
	{
		Quaternion quaternion;
		Quaternion b;
		this.Transform_0.rotation.DecomposeSwingTwist(Vector3.up, out quaternion, out b);
		this.Quaternion_0 = Quaternion.Slerp(this.Quaternion_0, b, Time.deltaTime * 36f);
		return this.Quaternion_0;
	}

	// Token: 0x040071EA RID: 29162
	[NonSerialized]
	public const float Float_0 = 36f;

	// Token: 0x040071EB RID: 29163
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040071EC RID: 29164
	[NonSerialized]
	public Quaternion Quaternion_0;
}
