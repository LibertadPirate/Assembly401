using System;
using UnityEngine;

// Token: 0x02000782 RID: 1922
public class FirearmsEffects : MonoBehaviour
{
	// Token: 0x170009F6 RID: 2550
	// (get) Token: 0x06003FCD RID: 16333 RVA: 0x001A20FC File Offset: 0x001A02FC
	public GameObject[] Jets
	{
		get
		{
			if (!(this._muzzleManager != null))
			{
				return Array.Empty<GameObject>();
			}
			return this._muzzleManager.MuzzleJets;
		}
	}

	// Token: 0x06003FCE RID: 16334 RVA: 0x001A211D File Offset: 0x001A031D
	public void StartFireEffects(bool isVisible, float sqrCameraDistance)
	{
		if (base.enabled && EFTHardSettings.Instance.SHOT_EFFECTS_ENABLED)
		{
			this._muzzleManager.Shot(isVisible, sqrCameraDistance);
		}
	}

	// Token: 0x06003FCF RID: 16335 RVA: 0x001A2140 File Offset: 0x001A0340
	public void StartLauncherEffects()
	{
		if (base.enabled && EFTHardSettings.Instance.SHOT_EFFECTS_ENABLED)
		{
			this._muzzleManager.LauncherShot();
		}
	}

	// Token: 0x06003FD0 RID: 16336 RVA: 0x0036B36C File Offset: 0x0036956C
	public void Init(Transform hierarchy)
	{
		this._muzzleManager = base.gameObject.transform.GetComponentInChildrenActiveIgnoreFirstLevel<MuzzleManager>();
		if (this._muzzleManager != null)
		{
			this._muzzleManager.Hierarchy = hierarchy;
			if (this._muzzleManager.JetMaterial != null)
			{
				this._muzzleManager.JetMaterial = new Material(this._muzzleManager.JetMaterial);
			}
			else
			{
				Debug.LogError("JetMaterial == null");
			}
		}
		this.UpdateMuzzle();
	}

	// Token: 0x06003FD1 RID: 16337 RVA: 0x001A2161 File Offset: 0x001A0361
	public void UpdateMuzzle()
	{
		if (!base.enabled)
		{
			return;
		}
		if (this._muzzleManager == null)
		{
			return;
		}
		this._muzzleManager.method_4();
		this._muzzleManager.UpdateJetsAndFumes();
	}

	// Token: 0x040033FC RID: 13308
	protected MuzzleManager _muzzleManager;
}
