using System;
using Comfort.Common;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x0200082E RID: 2094
public class ArmorDummy : MonoBehaviour
{
	// Token: 0x0600441D RID: 17437 RVA: 0x001A4EF0 File Offset: 0x001A30F0
	public void Start()
	{
		this.Coolider.OnHitAction += this.CooliderOnOnHitAction;
	}

	// Token: 0x0600441E RID: 17438 RVA: 0x0037B774 File Offset: 0x00379974
	public void CooliderOnOnHitAction(DamageInfoStruct damageInfo)
	{
		float num = damageInfo.Damage;
		float penetrationPower = damageInfo.PenetrationPower;
		float num2 = this.Durability / (float)this.MaxDurability * 100f;
		float num3 = (float)Singleton<BackendConfigSettingsClass>.Instance.Armor.GetArmorClass(this.ArmorClass).Resistance;
		float num4 = (136f - 5000f / (36f + num2)) * num3 * 0.01f;
		float num5 = (num4 >= penetrationPower + 15f) ? 0f : ((num4 >= penetrationPower) ? (0.4f * (num4 - penetrationPower - 15f) * (num4 - penetrationPower - 15f)) : (100f + penetrationPower / (0.9f * num4 - penetrationPower)));
		float num6;
		if (num5 - UnityEngine.Random.Range(0f, 100f) >= 0f)
		{
			num6 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(num3 / penetrationPower, 0.5f, 0.9f);
			num = damageInfo.Damage * (0.8f + Mathf.Clamp((penetrationPower - num4) / 100f, -0.2f, 0.2f));
		}
		else
		{
			num6 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(num3 / penetrationPower, 0.6f, 1.1f);
			num = 1f;
		}
		this.Durability -= num6;
		if (this.Durability < 0f)
		{
			this.Durability = 0f;
		}
		this.Health -= num;
		this.PopupText.text = string.Format("<color=#913>–{0}</color> <color=#778>–{1}</color> {2}%", (int)num, (int)num6, (int)num5);
		if (this.Health <= 0f)
		{
			Renderer[] body = this.Body;
			for (int i = 0; i < body.Length; i++)
			{
				body[i].material.color = Color.red;
			}
			CustomTextMeshProUGUI popupText = this.PopupText;
			popupText.text += "\n (Dead)";
			this.Health = (float)this.MaxHealth;
			this.Durability = (float)this.MaxDurability;
		}
		else
		{
			Renderer[] body = this.Body;
			for (int i = 0; i < body.Length; i++)
			{
				body[i].material.color = Color.white;
			}
		}
		this.ArmorImage.sizeDelta = new Vector2(296f * this.Durability / (float)this.MaxDurability, this.ArmorImage.sizeDelta.y);
		this.HealthImage.sizeDelta = new Vector2(296f * this.Health / (float)this.MaxHealth, this.HealthImage.sizeDelta.y);
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x0037BA24 File Offset: 0x00379C24
	public void Update()
	{
		this.PopupText.transform.parent.gameObject.SetActive(this.Body[0].isVisible);
		if (Camera.main != null)
		{
			Vector2 vector = Camera.main.WorldToViewportPoint(base.transform.position + Vector3.up / 2f);
			this.PopupText.rectTransform.anchorMin = vector;
			this.PopupText.rectTransform.anchorMax = vector;
			Vector2 vector2 = Camera.main.WorldToViewportPoint(this.PivotBars.position);
			this.Panel.anchorMax = vector2;
			this.Panel.anchorMin = vector2;
		}
	}

	// Token: 0x040037F4 RID: 14324
	[Header("Armor class [1..10]")]
	public int ArmorClass = 4;

	// Token: 0x040037F5 RID: 14325
	public float Durability;

	// Token: 0x040037F6 RID: 14326
	public int MaxDurability;

	// Token: 0x040037F7 RID: 14327
	public int MaxHealth;

	// Token: 0x040037F8 RID: 14328
	public float Health;

	// Token: 0x040037F9 RID: 14329
	public Renderer[] Body;

	// Token: 0x040037FA RID: 14330
	public CustomTextMeshProUGUI PopupText;

	// Token: 0x040037FB RID: 14331
	public RectTransform ArmorImage;

	// Token: 0x040037FC RID: 14332
	public RectTransform HealthImage;

	// Token: 0x040037FD RID: 14333
	public BallisticCollider Coolider;

	// Token: 0x040037FE RID: 14334
	public Transform PivotBars;

	// Token: 0x040037FF RID: 14335
	public RectTransform Panel;
}
