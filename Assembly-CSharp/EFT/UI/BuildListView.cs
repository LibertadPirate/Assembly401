using System;
using System.Runtime.CompilerServices;
using EFT.Builds;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D96 RID: 7574
	public abstract class BuildListView<TWrapper, TBuild> : ButtonFeedback where TWrapper : GClass3749<TBuild> where TBuild : GInterface267
	{
		// Token: 0x0600E7F3 RID: 59379 RVA: 0x00212862 File Offset: 0x00210A62
		[UsedImplicitly]
		public void Awake()
		{
			this._deleteButton.onClick.AddListener(new UnityAction(this.method_1));
			this._renameButton.onClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600E7F4 RID: 59380 RVA: 0x005B1C98 File Offset: 0x005AFE98
		public void Show(TWrapper buildWrapper)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.BuildWrapper = buildWrapper;
			this.UI.SubscribeEvent<bool>(this.BuildWrapper.OnSelect, new Action<bool>(this.SetSelectedVisual));
			this.UI.SubscribeEvent(this.BuildWrapper.OnUpdateVisuals, new Action(this.method_3));
			TBuild build = buildWrapper.Build;
			bool active = build.BuildType == EEquipmentBuildType.Custom;
			this._renameButton.gameObject.SetActive(active);
			this._deleteButton.gameObject.SetActive(active);
			this.SetSelectedVisual(this.BuildWrapper.Selected);
		}

		// Token: 0x0600E7F5 RID: 59381 RVA: 0x005B1D64 File Offset: 0x005AFF64
		public virtual void SetSelectedVisual(bool selected)
		{
			TMP_Text buildName = this._buildName;
			TBuild build = this.BuildWrapper.Build;
			buildName.SetText(build.Name, true);
			base.CanvasGroup.alpha = (selected ? 1f : 0.5f);
			this._selectedBackground.gameObject.SetActive(selected);
		}

		// Token: 0x0600E7F6 RID: 59382 RVA: 0x0021289C File Offset: 0x00210A9C
		public void method_1()
		{
			this.BuildWrapper.Delete();
		}

		// Token: 0x0600E7F7 RID: 59383 RVA: 0x002128AE File Offset: 0x00210AAE
		public void method_2()
		{
			this.BuildWrapper.Edit();
		}

		// Token: 0x0600E7F8 RID: 59384 RVA: 0x002128C0 File Offset: 0x00210AC0
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			this.BuildWrapper.Selected = true;
		}

		// Token: 0x0600E7F9 RID: 59385 RVA: 0x002128DA File Offset: 0x00210ADA
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			this.SetSelectedVisual(true);
		}

		// Token: 0x0600E7FA RID: 59386 RVA: 0x002128E9 File Offset: 0x00210AE9
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			this.SetSelectedVisual(this.BuildWrapper.Selected);
		}

		// Token: 0x0600E7FB RID: 59387 RVA: 0x00212907 File Offset: 0x00210B07
		public BuildListView()
		{
		}

		// Token: 0x0600E7FC RID: 59388 RVA: 0x0021290F File Offset: 0x00210B0F
		[CompilerGenerated]
		public void method_3()
		{
			this.SetSelectedVisual(this.BuildWrapper.Selected);
		}

		// Token: 0x0400AFAF RID: 44975
		[SerializeField]
		private TextMeshProUGUI _buildName;

		// Token: 0x0400AFB0 RID: 44976
		[SerializeField]
		private Button _deleteButton;

		// Token: 0x0400AFB1 RID: 44977
		[SerializeField]
		private Button _renameButton;

		// Token: 0x0400AFB2 RID: 44978
		[SerializeField]
		private GameObject _selectedBackground;

		// Token: 0x0400AFB3 RID: 44979
		protected TWrapper BuildWrapper;
	}
}
