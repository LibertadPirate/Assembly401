using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020015C1 RID: 5569
public class GClass2655 : IDisposable
{
	// Token: 0x0600B026 RID: 45094 RVA: 0x0051374C File Offset: 0x0051194C
	public void ManualUpdate(float deltaTime)
	{
		foreach (KeyValuePair<GameObject, float> keyValuePair in this.Dictionary_0)
		{
			if (keyValuePair.Value <= Time.unscaledTime)
			{
				this.List_0.Add(keyValuePair.Key);
			}
		}
		foreach (GameObject gameObject in this.List_0)
		{
			this.Dictionary_0.Remove(gameObject);
			UnityEngine.Object.Destroy(gameObject);
		}
		this.List_0.Clear();
	}

	// Token: 0x0600B027 RID: 45095 RVA: 0x00513814 File Offset: 0x00511A14
	public void AddProjectile(GameObject projectile, float expiredTime)
	{
		float num;
		if (this.Dictionary_0.TryGetValue(projectile, out num))
		{
			Debug.LogError("Trying to add projectile, that already exist. Projectile " + projectile.name);
			return;
		}
		this.Dictionary_0.Add(projectile, expiredTime);
	}

	// Token: 0x0600B028 RID: 45096 RVA: 0x001ED320 File Offset: 0x001EB520
	public void Dispose()
	{
		this.List_0.Clear();
		this.Dictionary_0.Clear();
	}

	// Token: 0x04008EBD RID: 36541
	[NonSerialized]
	public Dictionary<GameObject, float> Dictionary_0 = new Dictionary<GameObject, float>();

	// Token: 0x04008EBE RID: 36542
	[NonSerialized]
	public List<GameObject> List_0 = new List<GameObject>();
}
