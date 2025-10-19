using System;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x0200054D RID: 1357
public class BaseBallistic : MonoBehaviour
{
	// Token: 0x06002C35 RID: 11317 RVA: 0x0019401A File Offset: 0x0019221A
	public virtual BaseBallistic.ESurfaceSound GetSurfaceSound(Vector3 position)
	{
		return this.SurfaceSound;
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x00194022 File Offset: 0x00192222
	public virtual BallisticCollider Get(Vector3 pos)
	{
		return null;
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x003262A8 File Offset: 0x003244A8
	public void Associate(MaterialType typeOfMaterial)
	{
		switch (typeOfMaterial)
		{
		case MaterialType.Asphalt:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Asphalt;
			return;
		case MaterialType.Body:
		case MaterialType.Fabric:
		case MaterialType.GenericSoft:
		case MaterialType.Tyre:
		case MaterialType.Rubber:
		case MaterialType.GenericHard:
		case MaterialType.BodyArmor:
		case MaterialType.Helmet:
		case MaterialType.GlassVisor:
		case MaterialType.HelmetRicochet:
		case MaterialType.MetalNoDecal:
			break;
		case MaterialType.Cardboard:
		case MaterialType.GarbagePaper:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Wood;
			return;
		case MaterialType.Chainfence:
		case MaterialType.Grate:
		case MaterialType.MetalThick:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Metal;
			return;
		case MaterialType.Concrete:
		case MaterialType.Stone:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Concrete;
			return;
		case MaterialType.GarbageMetal:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.GarbageMetal;
			return;
		case MaterialType.Glass:
		case MaterialType.GlassShattered:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Glass;
			return;
		case MaterialType.GrassHigh:
		case MaterialType.GrassLow:
		case MaterialType.Snow:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Grass;
			return;
		case MaterialType.Gravel:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Gravel;
			return;
		case MaterialType.MetalThin:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.MetalThin;
			return;
		case MaterialType.Mud:
		case MaterialType.Soil:
		case MaterialType.SoilForest:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Soil;
			return;
		case MaterialType.Pebbles:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Slate;
			return;
		case MaterialType.Plastic:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Plastic;
			break;
		case MaterialType.Tile:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Tile;
			return;
		case MaterialType.Water:
		case MaterialType.WaterPuddle:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Puddle;
			return;
		case MaterialType.WoodThin:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.WoodThin;
			return;
		case MaterialType.WoodThick:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.WoodThick;
			return;
		case MaterialType.Swamp:
			this.SurfaceSound = BaseBallistic.ESurfaceSound.Swamp;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x00194025 File Offset: 0x00192225
	public virtual void TakeSettingsFrom(BaseBallistic collider)
	{
		this.SurfaceSound = collider.SurfaceSound;
	}

	// Token: 0x0400232A RID: 9002
	[HideInInspector]
	public BaseBallistic.ESurfaceSound SurfaceSound;

	// Token: 0x02002336 RID: 9014
	public enum ESurfaceSound
	{
		// Token: 0x0400D361 RID: 54113
		Concrete,
		// Token: 0x0400D362 RID: 54114
		Metal,
		// Token: 0x0400D363 RID: 54115
		Wood,
		// Token: 0x0400D364 RID: 54116
		Soil,
		// Token: 0x0400D365 RID: 54117
		Grass,
		// Token: 0x0400D366 RID: 54118
		Asphalt,
		// Token: 0x0400D367 RID: 54119
		Glass,
		// Token: 0x0400D368 RID: 54120
		Gravel,
		// Token: 0x0400D369 RID: 54121
		MetalThin,
		// Token: 0x0400D36A RID: 54122
		Puddle,
		// Token: 0x0400D36B RID: 54123
		Slate,
		// Token: 0x0400D36C RID: 54124
		Tile,
		// Token: 0x0400D36D RID: 54125
		WoodThick,
		// Token: 0x0400D36E RID: 54126
		Swamp,
		// Token: 0x0400D36F RID: 54127
		Garbage,
		// Token: 0x0400D370 RID: 54128
		GarbageMetal,
		// Token: 0x0400D371 RID: 54129
		Plastic,
		// Token: 0x0400D372 RID: 54130
		WholeGlass,
		// Token: 0x0400D373 RID: 54131
		WoodThin,
		// Token: 0x0400D374 RID: 54132
		Snow
	}
}
