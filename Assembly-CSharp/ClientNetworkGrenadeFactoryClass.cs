using System;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using Systems.Effects;
using UnityEngine;

// Token: 0x0200077B RID: 1915
public class ClientNetworkGrenadeFactoryClass : GrenadeFactoryClass
{
	// Token: 0x06003FAE RID: 16302 RVA: 0x001A1FBD File Offset: 0x001A01BD
	public override Grenade AddGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<ObservedGrenade>();
	}

	// Token: 0x06003FAF RID: 16303 RVA: 0x001A1FC5 File Offset: 0x001A01C5
	public override SmokeGrenade AddSmokeGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<ObservedSmokeGrenade>();
	}

	// Token: 0x06003FB0 RID: 16304 RVA: 0x001A1FCD File Offset: 0x001A01CD
	public override StunGrenade AddStunGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<ObservedStunGrenade>();
	}

	// Token: 0x06003FB1 RID: 16305 RVA: 0x0036B100 File Offset: 0x00369300
	public override SmokeGrenade CreateStillSmokeGrenade(string itemId, string template, Vector3 position, Quaternion rotation, float time, MovingPlatform platform = null)
	{
		SmokeGrenade smokeGrenade = base.CreateStillSmokeGrenade(itemId, template, position, rotation, time, null);
		float num = smokeGrenade.WeaponSource.EmitTime - time;
		if (num > 0f)
		{
			GrenadeEmission emissionEffect = Singleton<Effects>.Instance.GetEmissionEffect(smokeGrenade.GrenadeSettings.EmmisionEffect);
			emissionEffect.transform.SetParent(smokeGrenade.transform, false);
			emissionEffect.SetFillParams(time, num);
			emissionEffect.StartEmission(time);
			emissionEffect.Precaution();
			SmokeGrenade smokeGrenade2 = smokeGrenade;
			smokeGrenade2.EmissionEnd = (Action<Grenade>)Delegate.Combine(smokeGrenade2.EmissionEnd, new Action<Grenade>(emissionEffect.StopEmission));
		}
		return smokeGrenade;
	}
}
