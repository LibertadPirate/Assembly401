using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E52 RID: 7762
	public class LocationButton : UIElement
	{
		// Token: 0x170028CE RID: 10446
		// (get) Token: 0x0600EEE1 RID: 61153 RVA: 0x002181CA File Offset: 0x002163CA
		public ZombieEventLocationInfectionInfo HalloweenInfectionInfo
		{
			get
			{
				return this._halloweenInfectionInfo;
			}
		}

		// Token: 0x0600EEE2 RID: 61154 RVA: 0x005CC6E8 File Offset: 0x005CA8E8
		public void Show(LocationSettingsClass.Location location, ESideType chosenSideType, bool onAtStart, int playerLevel, bool isOverloaded, bool isNew, Action<LocationSettingsClass.Location> onSelected, bool special, bool showBoss)
		{
			LocationButton.Class2946 @class = new LocationButton.Class2946();
			@class.locationButton_0 = this;
			@class.location = location;
			this.UI.Dispose();
			base.ShowGameObject();
			this.action_0 = onSelected;
			this._spawnableToggle.Toggle.group.allowSwitchOff = true;
			this._spawnableToggle.Toggle.isOn = onAtStart;
			this._spawnableToggle.Boolean_0 = onAtStart;
			this._spawnableToggle.method_2(@class.location._Id + " Name", 25, null, null);
			bool flag = chosenSideType == ESideType.Pmc && (playerLevel < @class.location.RequiredPlayerLevelMin || playerLevel > @class.location.RequiredPlayerLevelMax) && !(@class.location.Id == "Sandbox") && !(@class.location.Id == "Sandbox_high");
			bool flag2 = chosenSideType == ESideType.Savage && @class.location.DisabledForScav;
			bool flag3 = @class.location.Locked || flag || flag2;
			this._lockedIcon.SetActive(flag3);
			this._overloadedIcon.SetActive(isOverloaded);
			this._newIcon.SetActive(isNew);
			this._availableIcon.SetActive(!flag3 && !isOverloaded && !isNew && !showBoss);
			this._iconImage.color = (special ? this._specialColor : this._defaultColor);
			this._secretBorder.gameObject.SetActive(@class.location.IsSecret);
			this._infoPanel.SetActive(flag3 || isOverloaded);
			this._bossIcon.SetActive(!flag3 && showBoss);
			if (flag3)
			{
				this._infoText.text = "Location Not Available".Localized(null).ToUpper();
			}
			else if (isOverloaded)
			{
				this._infoText.text = "Location Overloaded".Localized(null).ToUpper();
			}
			RectTransform rectTransform = (RectTransform)base.transform;
			rectTransform.anchorMax = (rectTransform.anchorMin = @class.location.RelativeMapPos);
			rectTransform.anchoredPosition = Vector2.zero;
			this.UI.SubscribeEvent<bool>(this._spawnableToggle.Toggle.onValueChanged, new UnityAction<bool>(@class.method_0));
		}

		// Token: 0x0600EEE3 RID: 61155 RVA: 0x002181D2 File Offset: 0x002163D2
		public void Select(bool value)
		{
			this._spawnableToggle.Toggle.Boolean_0 = true;
		}

		// Token: 0x0400B5A9 RID: 46505
		[SerializeField]
		private GameObject _infoPanel;

		// Token: 0x0400B5AA RID: 46506
		[SerializeField]
		private CustomTextMeshProUGUI _infoText;

		// Token: 0x0400B5AB RID: 46507
		[SerializeField]
		private RectTransform _secretBorder;

		// Token: 0x0400B5AC RID: 46508
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400B5AD RID: 46509
		[SerializeField]
		private GameObject _overloadedIcon;

		// Token: 0x0400B5AE RID: 46510
		[SerializeField]
		private GameObject _availableIcon;

		// Token: 0x0400B5AF RID: 46511
		[SerializeField]
		private GameObject _newIcon;

		// Token: 0x0400B5B0 RID: 46512
		[SerializeField]
		private GameObject _bossIcon;

		// Token: 0x0400B5B1 RID: 46513
		[SerializeField]
		private UISpawnableToggle _spawnableToggle;

		// Token: 0x0400B5B2 RID: 46514
		[SerializeField]
		private ZombieEventLocationInfectionInfo _halloweenInfectionInfo;

		// Token: 0x0400B5B3 RID: 46515
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400B5B4 RID: 46516
		[SerializeField]
		private Color _specialColor;

		// Token: 0x0400B5B5 RID: 46517
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400B5B6 RID: 46518
		private Action<LocationSettingsClass.Location> action_0;

		// Token: 0x02003518 RID: 13592
		[CompilerGenerated]
		public class Class2946
		{
			// Token: 0x06014D92 RID: 85394 RVA: 0x0025A5A2 File Offset: 0x002587A2
			public void method_0(bool isOn)
			{
				if (isOn)
				{
					this.locationButton_0.action_0(this.location);
				}
			}

			// Token: 0x040118E0 RID: 71904
			public LocationButton locationButton_0;

			// Token: 0x040118E1 RID: 71905
			public LocationSettingsClass.Location location;
		}
	}
}
