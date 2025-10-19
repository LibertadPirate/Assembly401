using System;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x0200054C RID: 1356
[Serializable]
public class BallisticPreset
{
	// Token: 0x17000791 RID: 1937
	public float this[int i]
	{
		get
		{
			return this.values[i];
		}
		set
		{
			this.values[i] = value;
		}
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x00326134 File Offset: 0x00324334
	public void ApplyScaleMult(BallisticCollider ballisticCollider, in Vector3 scale)
	{
		if (this.DependOnScale && this.ScaleToPenetrationCurve != null)
		{
			float time = Mathf.Max(scale.x, scale.y);
			ballisticCollider.PenetrationLevel *= this.ScaleToPenetrationCurve.Evaluate(time);
			return;
		}
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x00326180 File Offset: 0x00324380
	public void ApplyPresetValues(BallisticCollider bCollider)
	{
		bCollider.TypeOfMaterial = this.MaterialType;
		bCollider.PenetrationLevel = this[0];
		bCollider.PenetrationChance = this[1];
		bCollider.RicochetChance = this[2];
		bCollider.FragmentationChance = this[3];
		bCollider.TrajectoryDeviationChance = this[4];
		bCollider.TrajectoryDeviation = this[5];
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x003261E8 File Offset: 0x003243E8
	public bool IsValid(BallisticCollider bCollider)
	{
		return bCollider.TypeOfMaterial == this.MaterialType && Math.Abs(bCollider.PenetrationLevel - this[0]) < 1E-05f && Math.Abs(bCollider.PenetrationChance - this[1]) < 1E-05f && Math.Abs(bCollider.RicochetChance - this[2]) < 1E-05f && Math.Abs(bCollider.FragmentationChance - this[3]) < 1E-05f && Math.Abs(bCollider.TrajectoryDeviationChance - this[4]) < 1E-05f && Math.Abs(bCollider.TrajectoryDeviation - this[5]) < 1E-05f;
	}

	// Token: 0x04002325 RID: 8997
	public string Name;

	// Token: 0x04002326 RID: 8998
	public MaterialType MaterialType;

	// Token: 0x04002327 RID: 8999
	public float[] values = new float[6];

	// Token: 0x04002328 RID: 9000
	[Tooltip("PenetrationLevel зависит от скейла")]
	public bool DependOnScale;

	// Token: 0x04002329 RID: 9001
	[Tooltip("График множителя PenetrationLevel(value) от скейла(time)")]
	public AnimationCurve ScaleToPenetrationCurve;
}
