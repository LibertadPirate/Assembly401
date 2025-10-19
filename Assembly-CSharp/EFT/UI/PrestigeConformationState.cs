using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E73 RID: 7795
	[Serializable]
	public class PrestigeConformationState : GClass3745
	{
		// Token: 0x0600F08F RID: 61583 RVA: 0x005D3994 File Offset: 0x005D1B94
		public void Init(int prestigeLevelToSet)
		{
			PrestigeIconsDataDictionary prestigeIcons = EFTHardSettings.Instance.ChatSpecialIconSettings.PrestigeIcons;
			GClass2661.GClass2662 transferConfig = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings.Templates[prestigeLevelToSet - 1].TransferConfig;
			this._levelCurrentImage.sprite = prestigeIcons[prestigeLevelToSet].ConformationIcon;
			if (prestigeLevelToSet > 1)
			{
				this._levelLastImage.sprite = prestigeIcons[prestigeLevelToSet - 1].ConformationIcon;
				this._levelLastImage.gameObject.SetActive(true);
			}
			else
			{
				this._levelLastImage.gameObject.SetActive(false);
			}
			if (prestigeIcons.ContainsKey(prestigeLevelToSet + 1))
			{
				this._levelNextImage.sprite = prestigeIcons[prestigeLevelToSet + 1].ConformationIcon;
				this._levelNextImage.gameObject.SetActive(true);
			}
			else
			{
				this._levelNextImage.gameObject.SetActive(false);
			}
			this._layoutHolder.anchoredPosition = new Vector2((float)this._animationStartValue, this._layoutHolder.anchoredPosition.y);
			this.LayoutTween = this._layoutHolder.DOAnchorPosX(0f, this._animationDuration, false).SetEase(this._animationEase);
			string newValue = (100f - transferConfig.Skills.Multiplier * 100f).ToString("F0");
			string newValue2 = (100f - transferConfig.Mastering.Multiplier * 100f).ToString("F0");
			string sourceText = "Prestige/Conformation/Save/EFT{S}{M}".Localized(null).Replace("{S}", newValue).Replace("{M}", newValue2);
			this._eftSaveLabel.SetText(sourceText, true);
			string sourceText2 = "Prestige/Conformation/Save/Arena{S}{M}".Localized(null).Replace("{S}", newValue).Replace("{M}", newValue2);
			this._arenaSaveLabel.SetText(sourceText2, true);
			this.FirstTimeShow = true;
		}

		// Token: 0x0600F090 RID: 61584 RVA: 0x005D3B74 File Offset: 0x005D1D74
		public override Task ShowState()
		{
			PrestigeConformationState.Struct1100 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeConformationState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeConformationState.Struct1100>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F091 RID: 61585 RVA: 0x0021969B File Offset: 0x0021789B
		public override void Close()
		{
			DOTween.Kill(this.LayoutTween, false);
			base.Close();
		}

		// Token: 0x0600F093 RID: 61587 RVA: 0x002196D3 File Offset: 0x002178D3
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_0()
		{
			return base.ShowState();
		}

		// Token: 0x0400B75B RID: 46939
		[SerializeField]
		public Image _levelLastImage;

		// Token: 0x0400B75C RID: 46940
		[SerializeField]
		public Image _levelCurrentImage;

		// Token: 0x0400B75D RID: 46941
		[SerializeField]
		public Image _levelNextImage;

		// Token: 0x0400B75E RID: 46942
		[SerializeField]
		public RectTransform _layoutHolder;

		// Token: 0x0400B75F RID: 46943
		[SerializeField]
		public TextMeshProUGUI _eftSaveLabel;

		// Token: 0x0400B760 RID: 46944
		[SerializeField]
		public TextMeshProUGUI _arenaSaveLabel;

		// Token: 0x0400B761 RID: 46945
		[SerializeField]
		public float _animationDuration = 0.5f;

		// Token: 0x0400B762 RID: 46946
		[SerializeField]
		public int _animationStartValue = 100;

		// Token: 0x0400B763 RID: 46947
		[SerializeField]
		public Ease _animationEase = Ease.OutCubic;

		// Token: 0x0400B764 RID: 46948
		[NonSerialized]
		public TweenerCore<Vector2, Vector2, VectorOptions> LayoutTween;

		// Token: 0x0400B765 RID: 46949
		[NonSerialized]
		public bool FirstTimeShow;
	}
}
