using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x020006BE RID: 1726
public abstract class GClass859
{
	// Token: 0x17000947 RID: 2375
	// (get) Token: 0x0600395F RID: 14687 RVA: 0x0019D509 File Offset: 0x0019B709
	public static float Single_0
	{
		get
		{
			return (float)Singleton<BackendConfigSettingsClass>.Instance.Airdrop.ParachuteStartOpenHeight;
		}
	}

	// Token: 0x17000948 RID: 2376
	// (get) Token: 0x06003960 RID: 14688 RVA: 0x0019D51B File Offset: 0x0019B71B
	public static float Single_1
	{
		get
		{
			return (float)Singleton<BackendConfigSettingsClass>.Instance.Airdrop.ParachuteEndOpenHeight;
		}
	}

	// Token: 0x17000949 RID: 2377
	// (get) Token: 0x06003961 RID: 14689 RVA: 0x0019D52D File Offset: 0x0019B72D
	public static float Single_2
	{
		get
		{
			return (float)(Singleton<BackendConfigSettingsClass>.Instance.Airdrop.ParachuteEndOpenHeight / Singleton<BackendConfigSettingsClass>.Instance.Airdrop.PlaneAirdropDuration);
		}
	}

	// Token: 0x1700094A RID: 2378
	// (get) Token: 0x06003962 RID: 14690 RVA: 0x0019D54F File Offset: 0x0019B74F
	public static float Single_3
	{
		get
		{
			return (float)Singleton<BackendConfigSettingsClass>.Instance.Airdrop.PlaneAirdropDuration;
		}
	}

	// Token: 0x06003963 RID: 14691 RVA: 0x0019D561 File Offset: 0x0019B761
	public static Vector3 GetPlaneOffsetDropPosition(Vector3 wind, float dropHeight)
	{
		return GClass859.smethod_0(wind, dropHeight) + GClass859.smethod_1(wind) + GClass859.smethod_2(wind);
	}

	// Token: 0x06003964 RID: 14692 RVA: 0x00350428 File Offset: 0x0034E628
	public static Vector3 smethod_0(Vector3 wind, float dropHeight)
	{
		float num = dropHeight - GClass859.Single_0;
		float num2 = Mathf.Sqrt(2f * num / Mathf.Abs(Physics.gravity.y));
		Vector3 result = GClass859.smethod_3(wind) * num2 * Mathf.InverseLerp(dropHeight, GClass859.Single_0, EFTHardSettings.Instance.WindTurningOffHeight);
		GClass859.Float_0 = num2 * Mathf.Abs(Physics.gravity.y);
		return result;
	}

	// Token: 0x06003965 RID: 14693 RVA: 0x00350498 File Offset: 0x0034E698
	public static Vector3 smethod_1(Vector3 wind)
	{
		float num = (GClass859.Float_0 - GClass859.Single_2) * (GClass859.Float_0 + GClass859.Single_2) / (2f * (GClass859.Single_0 - GClass859.Single_1));
		float num2 = (GClass859.Single_0 - GClass859.Single_1) / (GClass859.Float_0 + GClass859.Single_2);
		float d = (GClass859.Float_0 - GClass859.Single_2) / num;
		return GClass859.smethod_3(wind) * d * Mathf.InverseLerp(GClass859.Single_0, GClass859.Single_1, EFTHardSettings.Instance.WindTurningOffHeight);
	}

	// Token: 0x06003966 RID: 14694 RVA: 0x0019D580 File Offset: 0x0019B780
	public static Vector3 smethod_2(Vector3 wind)
	{
		return GClass859.Single_3 * GClass859.smethod_3(wind) * Mathf.InverseLerp(GClass859.Single_1, 0f, EFTHardSettings.Instance.WindTurningOffHeight);
	}

	// Token: 0x06003967 RID: 14695 RVA: 0x0019D5B0 File Offset: 0x0019B7B0
	public static Vector3 smethod_3(Vector3 wind)
	{
		if (EFTHardSettings.Instance.WindFactor == 0f)
		{
			return Vector3.zero;
		}
		return EFTHardSettings.Instance.DebugWind + wind;
	}

	// Token: 0x04002E0D RID: 11789
	[NonSerialized]
	public static float Float_0;
}
