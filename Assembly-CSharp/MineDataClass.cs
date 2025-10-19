using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000E62 RID: 3682
public class MineDataClass : IExplosiveItem
{
	// Token: 0x17000FE2 RID: 4066
	// (get) Token: 0x060071EB RID: 29163 RVA: 0x001C472E File Offset: 0x001C292E
	public Vector3 Blindness
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x17000FE3 RID: 4067
	// (get) Token: 0x060071EC RID: 29164 RVA: 0x001C4736 File Offset: 0x001C2936
	public Vector3 Contusion
	{
		get
		{
			return this.Vector3_1;
		}
	}

	// Token: 0x17000FE4 RID: 4068
	// (get) Token: 0x060071ED RID: 29165 RVA: 0x001C473E File Offset: 0x001C293E
	public Vector3 ArmorDistanceDistanceDamage
	{
		get
		{
			return this.Vector3_2;
		}
	}

	// Token: 0x17000FE5 RID: 4069
	// (get) Token: 0x060071EE RID: 29166 RVA: 0x001C4746 File Offset: 0x001C2946
	public float DeadlyDistance
	{
		get
		{
			return this.Float_0;
		}
	}

	// Token: 0x17000FE6 RID: 4070
	// (get) Token: 0x060071EF RID: 29167 RVA: 0x001C474E File Offset: 0x001C294E
	public float MinExplosionDistance
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x17000FE7 RID: 4071
	// (get) Token: 0x060071F0 RID: 29168 RVA: 0x001C4756 File Offset: 0x001C2956
	public float MaxExplosionDistance
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x17000FE8 RID: 4072
	// (get) Token: 0x060071F1 RID: 29169 RVA: 0x001C475E File Offset: 0x001C295E
	public int FragmentsCount
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000FE9 RID: 4073
	// (get) Token: 0x060071F2 RID: 29170 RVA: 0x001C4766 File Offset: 0x001C2966
	public float GetStrength
	{
		get
		{
			return this.Float_3;
		}
	}

	// Token: 0x17000FEA RID: 4074
	// (get) Token: 0x060071F3 RID: 29171 RVA: 0x001C476E File Offset: 0x001C296E
	public string FragmentType
	{
		get
		{
			return this.String_2;
		}
	}

	// Token: 0x17000FEB RID: 4075
	// (get) Token: 0x060071F4 RID: 29172 RVA: 0x001C4776 File Offset: 0x001C2976
	public float ArmorDamage
	{
		get
		{
			return this.Float_4;
		}
	}

	// Token: 0x17000FEC RID: 4076
	// (get) Token: 0x060071F5 RID: 29173 RVA: 0x001C477E File Offset: 0x001C297E
	public float StaminaBurnRate
	{
		get
		{
			return this.Float_5;
		}
	}

	// Token: 0x17000FED RID: 4077
	// (get) Token: 0x060071F6 RID: 29174 RVA: 0x001C4786 File Offset: 0x001C2986
	public float PenetrationPower
	{
		get
		{
			return this.Float_6;
		}
	}

	// Token: 0x17000FEE RID: 4078
	// (get) Token: 0x060071F7 RID: 29175 RVA: 0x001C478E File Offset: 0x001C298E
	public float GetDirectionalDamageAngle
	{
		get
		{
			return this.Float_7;
		}
	}

	// Token: 0x17000FEF RID: 4079
	// (get) Token: 0x060071F8 RID: 29176 RVA: 0x001C4796 File Offset: 0x001C2996
	public float GetDirectionalDamageMultiplier
	{
		get
		{
			return this.Float_8;
		}
	}

	// Token: 0x060071F9 RID: 29177 RVA: 0x0044E064 File Offset: 0x0044C264
	public AmmoItemClass CreateFragment()
	{
		if (!Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(MineDataClass.String_0))
		{
			return null;
		}
		return (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(Guid.NewGuid().ToString(), MineDataClass.String_0, null);
	}

	// Token: 0x17000FF0 RID: 4080
	// (get) Token: 0x060071FA RID: 29178 RVA: 0x001C479E File Offset: 0x001C299E
	public bool IsDummy { get; }

	// Token: 0x060071FB RID: 29179 RVA: 0x0044E0B8 File Offset: 0x0044C2B8
	public void SetExplosiveItemParams(BackendConfigSettingsClass.ArtilleryProjectileExplosionParams explosiveParams)
	{
		this.Vector3_0 = explosiveParams.Blindness;
		this.Vector3_1 = explosiveParams.Contusion;
		this.Vector3_2 = explosiveParams.ArmorDistanceDistanceDamage;
		this.Float_0 = explosiveParams.DeadlyDistance;
		this.Float_1 = explosiveParams.MinExplosionDistance;
		this.Float_2 = explosiveParams.MaxExplosionDistance;
		this.String_2 = explosiveParams.FragmentType;
		this.Float_3 = explosiveParams.Strength;
		this.Float_4 = explosiveParams.ArmorDamage;
		this.Float_5 = explosiveParams.StaminaBurnRate;
		this.Float_6 = explosiveParams.PenetrationPower;
		this.Float_7 = explosiveParams.DirectionalDamageAngle;
		this.Float_8 = explosiveParams.DirectionalDamageMultiplier;
		this.Int_0 = explosiveParams.FragmentsCount;
	}

	// Token: 0x040062EF RID: 25327
	[NonSerialized]
	public static string String_0 = "5485a8684bdc2da71d8b4567";

	// Token: 0x040062F0 RID: 25328
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040062F1 RID: 25329
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040062F2 RID: 25330
	[NonSerialized]
	public Vector3 Vector3_1 = new Vector3(2f, 4f, 14f);

	// Token: 0x040062F3 RID: 25331
	[NonSerialized]
	public Vector3 Vector3_2 = new Vector3(1f, 4f, 29f);

	// Token: 0x040062F4 RID: 25332
	[NonSerialized]
	public float Float_0 = 4f;

	// Token: 0x040062F5 RID: 25333
	[NonSerialized]
	public float Float_1 = 4f;

	// Token: 0x040062F6 RID: 25334
	[NonSerialized]
	public float Float_2 = 6f;

	// Token: 0x040062F7 RID: 25335
	[NonSerialized]
	public int Int_0 = 75;

	// Token: 0x040062F8 RID: 25336
	[NonSerialized]
	public float Float_3 = 110f;

	// Token: 0x040062F9 RID: 25337
	[NonSerialized]
	public string String_1;

	// Token: 0x040062FA RID: 25338
	[NonSerialized]
	public float Float_4 = 10f;

	// Token: 0x040062FB RID: 25339
	[NonSerialized]
	public float Float_5 = 1f;

	// Token: 0x040062FC RID: 25340
	[NonSerialized]
	public float Float_6 = 2f;

	// Token: 0x040062FD RID: 25341
	[NonSerialized]
	public string String_2;

	// Token: 0x040062FE RID: 25342
	[NonSerialized]
	public string String_3;

	// Token: 0x040062FF RID: 25343
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x04006300 RID: 25344
	[NonSerialized]
	public float Float_7;

	// Token: 0x04006301 RID: 25345
	[NonSerialized]
	public float Float_8;
}
