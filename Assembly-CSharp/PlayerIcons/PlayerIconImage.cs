using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerIcons
{
	// Token: 0x020009E7 RID: 2535
	[Serializable]
	public class PlayerIconImage
	{
		// Token: 0x060052C9 RID: 21193 RVA: 0x001AF38A File Offset: 0x001AD58A
		public void SetPresetIcon(GClass2197 customization, InventoryEquipment equipment)
		{
			this.PlayerIconRequest = new GClass932(equipment, customization);
			this.SetPresetIcon(new GClass932(equipment, customization));
		}

		// Token: 0x060052CA RID: 21194 RVA: 0x001AF3A6 File Offset: 0x001AD5A6
		public void SetPresetIcon(Profile profile)
		{
			if (profile == null)
			{
				this._pmcPreview.enabled = false;
				this._progress.SetActive(false);
				return;
			}
			this.SetPresetIcon(profile.Customization, profile.Inventory.Equipment.CloneVisibleItem<InventoryEquipment>());
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x003D6044 File Offset: 0x003D4244
		public void SetPresetIcon(GClass932 iconRequest)
		{
			this._pmcPreview.preserveAspect = true;
			this.PlayerIconRequest = iconRequest;
			this.PresetIcon = Singleton<GClass927>.Instance.GetIcon(iconRequest);
			this.method_0();
			if (this.PresetIcon.Sprite == null)
			{
				this.PresetIcon.Changed.Bind(new Action(this.method_0));
			}
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x003D60AC File Offset: 0x003D42AC
		public void method_0()
		{
			bool flag = this.PresetIcon.Sprite != null;
			this._progress.SetActive(!flag);
			this._pmcPreview.enabled = flag;
			this._pmcPreview.sprite = this.PresetIcon.Sprite;
		}

		// Token: 0x0400495A RID: 18778
		[SerializeField]
		public Image _pmcPreview;

		// Token: 0x0400495B RID: 18779
		[SerializeField]
		public GameObject _progress;

		// Token: 0x0400495C RID: 18780
		[NonSerialized]
		public GClass932 PlayerIconRequest;

		// Token: 0x0400495D RID: 18781
		[NonSerialized]
		public GClass929 PresetIcon;
	}
}
