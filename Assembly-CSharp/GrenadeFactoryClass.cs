using System;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x02000613 RID: 1555
public class GrenadeFactoryClass
{
	// Token: 0x0600341B RID: 13339 RVA: 0x0033E474 File Offset: 0x0033C674
	public Grenade Create(GrenadeSettings grenadeSettings, Vector3 position, Quaternion rotation, Vector3 force, ThrowWeapItemClass item, string profileId, float prewarm = 0f, bool withBallisticCalculator = true, bool isBeingPlanted = false)
	{
		grenadeSettings.transform.rotation = rotation;
		grenadeSettings.transform.position = position;
		grenadeSettings.gameObject.layer = LayerMask.NameToLayer("Default");
		ISharedBallisticsCalculator calculator = null;
		if (withBallisticCalculator)
		{
			calculator = Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
		}
		Grenade grenade;
		if (grenadeSettings is SmokeGrenadeSettings)
		{
			grenade = this.AddSmokeGrenade(grenadeSettings.gameObject);
		}
		else if (grenadeSettings is StunGrenadeSettings)
		{
			grenade = this.AddStunGrenade(grenadeSettings.gameObject);
		}
		else
		{
			grenade = this.AddGrenade(grenadeSettings.gameObject);
		}
		grenade.Init(grenadeSettings, profileId, item, prewarm, calculator, isBeingPlanted);
		grenade.SetThrowForce(force);
		return grenade;
	}

	// Token: 0x0600341C RID: 13340 RVA: 0x0033E514 File Offset: 0x0033C714
	public virtual SmokeGrenade CreateStillSmokeGrenade(string itemId, string template, Vector3 position, Quaternion rotation, float time, MovingPlatform platform = null)
	{
		ThrowWeapItemClass item = (ThrowWeapItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(itemId, template, null);
		SmokeGrenadeSettings smokeGrenadeSettings = (SmokeGrenadeSettings)UnityEngine.Object.Instantiate<GrenadeSettings>(Singleton<PoolManagerClass>.Instance.CreateItem(item, true).GetComponent<GrenadePrefab>().GrenadeItself);
		smokeGrenadeSettings.Offset = Vector3.zero;
		if (platform != null)
		{
			position = platform.transform.TransformPoint(position);
			rotation = platform.transform.rotation * rotation;
		}
		SmokeGrenade smokeGrenade = (SmokeGrenade)this.Create(smokeGrenadeSettings, position, rotation, Vector3.zero, item, null, time, false, false);
		smokeGrenade.RemoveRigidbody();
		return smokeGrenade;
	}

	// Token: 0x0600341D RID: 13341 RVA: 0x00199586 File Offset: 0x00197786
	public virtual SmokeGrenade AddSmokeGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<SmokeGrenade>();
	}

	// Token: 0x0600341E RID: 13342 RVA: 0x0019958E File Offset: 0x0019778E
	public virtual StunGrenade AddStunGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<StunGrenade>();
	}

	// Token: 0x0600341F RID: 13343 RVA: 0x00199596 File Offset: 0x00197796
	public virtual Grenade AddGrenade(GameObject gameObject)
	{
		return gameObject.AddComponent<Grenade>();
	}
}
