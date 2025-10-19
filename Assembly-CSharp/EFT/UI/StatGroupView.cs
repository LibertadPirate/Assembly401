using System;
using System.Runtime.CompilerServices;
using EFT.UI.SessionEnd;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E95 RID: 7829
	public class StatGroupView : UIElement
	{
		// Token: 0x0600F187 RID: 61831 RVA: 0x005D7C5C File Offset: 0x005D5E5C
		public void Show(SessionResultStatistics.GClass3857 statGroup)
		{
			base.ShowGameObject();
			if (!this._headerGameObject.gameObject.activeSelf)
			{
				this._headerGameObject.gameObject.SetActive(true);
			}
			this._caption.text = statGroup.Caption;
			if (this._icon != null && statGroup.Icon)
			{
				this._icon.sprite = statGroup.Icon;
			}
			this.UI.AddViewList<ProfileStats.GClass787, StatItemView>(statGroup.StatItems, this._statItemViewTemplate, this._itemsContainer, new Action<ProfileStats.GClass787, StatItemView>(StatGroupView.Class3017.class3017_0.method_0));
		}

		// Token: 0x0400B82F RID: 47151
		[SerializeField]
		private GameObject _headerGameObject;

		// Token: 0x0400B830 RID: 47152
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B831 RID: 47153
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B832 RID: 47154
		[SerializeField]
		private Transform _itemsContainer;

		// Token: 0x0400B833 RID: 47155
		[SerializeField]
		private StatItemView _statItemViewTemplate;

		// Token: 0x0200358C RID: 13708
		[CompilerGenerated]
		[Serializable]
		public class Class3017
		{
			// Token: 0x06014F04 RID: 85764 RVA: 0x0025B4F7 File Offset: 0x002596F7
			public void method_0(ProfileStats.GClass787 statItem, StatItemView statItemView)
			{
				statItemView.Show(statItem);
			}

			// Token: 0x04011A3E RID: 72254
			public static readonly StatGroupView.Class3017 class3017_0 = new StatGroupView.Class3017();

			// Token: 0x04011A3F RID: 72255
			public static Action<ProfileStats.GClass787, StatItemView> action_0;
		}
	}
}
