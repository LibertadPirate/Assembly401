using System;
using Diz.Binding;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCE RID: 8142
	[UsedImplicitly]
	public class PrestigeRewardView : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x170029E3 RID: 10723
		// (get) Token: 0x0600FAFB RID: 64251 RVA: 0x002218A6 File Offset: 0x0021FAA6
		public IBindableEvent OnClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600FAFC RID: 64252 RVA: 0x005FA034 File Offset: 0x005F8234
		public void Show(GClass4050 reward, GInterface221 session, GridLayoutGroup layoutGroup)
		{
			this.gclass4050_0 = reward;
			float x = reward.IsBigImage ? (layoutGroup.cellSize.x * 2f + layoutGroup.spacing.x) : layoutGroup.cellSize.x;
			this._sizeContainer.sizeDelta = new Vector2(x, layoutGroup.cellSize.y);
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._rewardType.text = text;
			this._rewardName.text = text2;
			bool flag = this.gclass4050_0.type == ERewardType.Item;
			this._background_1.SetActive(!flag);
			this._background_2.SetActive(flag);
			this.gclass4050_0.GetAndAssignIcon(session, this._icon, true, base.CancellationToken);
			this.UI.BindState<bool>(this.gclass1643_0, new Action<bool>(this.method_0));
			this.gclass1643_0.Value = false;
			base.ShowGameObject();
		}

		// Token: 0x0600FAFD RID: 64253 RVA: 0x002218AE File Offset: 0x0021FAAE
		public void SetCurrentReward(GClass4050 currentReward)
		{
			this.gclass1643_0.Value = (this.gclass4050_0 == currentReward);
		}

		// Token: 0x0600FAFE RID: 64254 RVA: 0x002218C4 File Offset: 0x0021FAC4
		public void method_0(bool selected)
		{
			this._highlight.SetActive(selected);
		}

		// Token: 0x0600FAFF RID: 64255 RVA: 0x002218D2 File Offset: 0x0021FAD2
		public void OnPointerClick(PointerEventData eventData)
		{
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0400C0E1 RID: 49377
		[SerializeField]
		private RectTransform _sizeContainer;

		// Token: 0x0400C0E2 RID: 49378
		[SerializeField]
		private Image _icon;

		// Token: 0x0400C0E3 RID: 49379
		[SerializeField]
		private TMP_Text _rewardType;

		// Token: 0x0400C0E4 RID: 49380
		[SerializeField]
		private TMP_Text _rewardName;

		// Token: 0x0400C0E5 RID: 49381
		[SerializeField]
		private GameObject _highlight;

		// Token: 0x0400C0E6 RID: 49382
		[SerializeField]
		private GameObject _background_1;

		// Token: 0x0400C0E7 RID: 49383
		[SerializeField]
		private GameObject _background_2;

		// Token: 0x0400C0E8 RID: 49384
		private GClass4050 gclass4050_0;

		// Token: 0x0400C0E9 RID: 49385
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400C0EA RID: 49386
		private readonly BindableStateClass<bool> gclass1643_0 = new BindableStateClass<bool>();
	}
}
