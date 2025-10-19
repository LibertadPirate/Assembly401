using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000826 RID: 2086
public class DurabilitySlider : Slider
{
	// Token: 0x17000A70 RID: 2672
	// (set) Token: 0x060043F9 RID: 17401 RVA: 0x0037B1D0 File Offset: 0x003793D0
	public bool ShowDurability
	{
		set
		{
			this.bool_0 = value;
			base.gameObject.SetActive(this.bool_0);
			this._repairRequiredIcon.SetActive(this.bool_0);
			if (this.bool_0)
			{
				this.method_2(this.value <= this.Single_0);
			}
		}
	}

	// Token: 0x17000A71 RID: 2673
	// (get) Token: 0x060043FA RID: 17402 RVA: 0x001A4DD2 File Offset: 0x001A2FD2
	// (set) Token: 0x060043FB RID: 17403 RVA: 0x001A4DDA File Offset: 0x001A2FDA
	public float Single_0 { get; set; }

	// Token: 0x060043FC RID: 17404 RVA: 0x001A4DE3 File Offset: 0x001A2FE3
	public override void Awake()
	{
		base.Awake();
		base.interactable = false;
		this._background.sprite = this._backgroundDefault;
		this._fill.sprite = this._fillDefault;
	}

	// Token: 0x060043FD RID: 17405 RVA: 0x0037B228 File Offset: 0x00379428
	public void method_0(RepairableComponent repairable, float durabilityThreshold)
	{
		base.maxValue = (float)repairable.TemplateDurability;
		this.Single_0 = durabilityThreshold;
		this._fillWear.fillAmount = ((float)repairable.TemplateDurability - repairable.MaxDurability) / 100f;
		this.method_1(repairable.Durability);
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x0037B274 File Offset: 0x00379474
	public void method_1(float durability)
	{
		this.value = durability;
		if (this.bool_0)
		{
			this.method_2(durability <= this.Single_0);
			return;
		}
		if (this._repairRequiredIcon != null)
		{
			this._repairRequiredIcon.gameObject.SetActive(false);
		}
	}

	// Token: 0x060043FF RID: 17407 RVA: 0x0037B2C4 File Offset: 0x003794C4
	public void method_2(bool inDangerZone)
	{
		if (this._glow != null)
		{
			this._glow.gameObject.SetActive(inDangerZone);
		}
		if (this._repairRequiredIcon != null)
		{
			this._repairRequiredIcon.gameObject.SetActive(inDangerZone);
		}
		this._background.sprite = (inDangerZone ? this._backgroundDangerZone : this._backgroundDefault);
		this._fill.sprite = (inDangerZone ? this._fillDangerZone : this._fillDefault);
	}

	// Token: 0x040037DB RID: 14299
	[SerializeField]
	private Image _background;

	// Token: 0x040037DC RID: 14300
	[SerializeField]
	private Sprite _backgroundDangerZone;

	// Token: 0x040037DD RID: 14301
	[SerializeField]
	private Sprite _backgroundDefault;

	// Token: 0x040037DE RID: 14302
	[SerializeField]
	private Image _fill;

	// Token: 0x040037DF RID: 14303
	[SerializeField]
	private Image _fillWear;

	// Token: 0x040037E0 RID: 14304
	[SerializeField]
	private Sprite _fillDangerZone;

	// Token: 0x040037E1 RID: 14305
	[SerializeField]
	private Sprite _fillDefault;

	// Token: 0x040037E2 RID: 14306
	[SerializeField]
	private GameObject _glow;

	// Token: 0x040037E3 RID: 14307
	[SerializeField]
	private GameObject _repairRequiredIcon;

	// Token: 0x040037E4 RID: 14308
	[CompilerGenerated]
	private float float_0;

	// Token: 0x040037E5 RID: 14309
	private bool bool_0;
}
