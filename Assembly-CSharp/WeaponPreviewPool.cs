using System;
using System.Collections.Generic;
using System.Linq;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200082D RID: 2093
public class WeaponPreviewPool : MonoBehaviour
{
	// Token: 0x06004419 RID: 17433 RVA: 0x0037B6A8 File Offset: 0x003798A8
	public void Awake()
	{
		for (int i = 0; i < this._count; i++)
		{
			WeaponPreview weaponPreview = UnityEngine.Object.Instantiate<WeaponPreview>(this._weaponPreviewTemplate, base.transform, false);
			weaponPreview.name = string.Format("WeaponPreview_{0}", i + 1);
			weaponPreview.transform.localPosition = new Vector3(0f, 10f * (float)(i + 1), 0f);
			this.list_0.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600441A RID: 17434 RVA: 0x0037B730 File Offset: 0x00379930
	[CanBeNull]
	public WeaponPreview GetWeaponPreview()
	{
		WeaponPreview weaponPreview = this.list_0.FirstOrDefault<WeaponPreview>();
		if (weaponPreview == null)
		{
			Debug.LogError("Preview is null");
			return null;
		}
		this.list_0.Remove(weaponPreview);
		weaponPreview.Init();
		return weaponPreview;
	}

	// Token: 0x0600441B RID: 17435 RVA: 0x001A4EBC File Offset: 0x001A30BC
	public void ReturnToPool(WeaponPreview weaponPreview)
	{
		weaponPreview.gameObject.SetActive(false);
		this.list_0.Add(weaponPreview);
	}

	// Token: 0x040037F1 RID: 14321
	[SerializeField]
	private WeaponPreview _weaponPreviewTemplate;

	// Token: 0x040037F2 RID: 14322
	[SerializeField]
	private int _count = 8;

	// Token: 0x040037F3 RID: 14323
	private readonly List<WeaponPreview> list_0 = new List<WeaponPreview>();
}
