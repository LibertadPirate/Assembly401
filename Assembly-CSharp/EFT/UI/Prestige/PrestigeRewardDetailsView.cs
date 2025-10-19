using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FCD RID: 8141
	[UsedImplicitly]
	public class PrestigeRewardDetailsView : UIElement
	{
		// Token: 0x0600FAF5 RID: 64245 RVA: 0x005F9D38 File Offset: 0x005F7F38
		public void Show(GClass4050 reward, GInterface221 session)
		{
			this.UI.Dispose();
			this.customizationSolverClass = Singleton<CustomizationSolverClass>.Instance;
			this.gclass3792_0 = new GClass3792();
			this.gclass4050_0 = reward;
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._rewardType.text = text;
			this._rewardName.text = text2;
			this._description.text = text4;
			this.gclass4050_0.GetAndAssignImage(session, this._image, true, base.CancellationToken);
			this._infoButton.gameObject.SetActive(false);
			this._soundButton.gameObject.SetActive(false);
			this._playButton.gameObject.SetActive(false);
			ERewardType type = this.gclass4050_0.type;
			if (type != ERewardType.Item)
			{
				if (type == ERewardType.CustomizationDirect)
				{
					ECustomizationItemCategory ecustomizationItemCategory;
					if (this.customizationSolverClass.GetCustomizationCategory(this.gclass4050_0.target, out ecustomizationItemCategory) && ecustomizationItemCategory == ECustomizationItemCategory.Voice)
					{
						GClass3681 voice = this.customizationSolverClass.GetVoice(this.gclass4050_0.target);
						if (voice != null)
						{
							this._soundButton.gameObject.SetActive(true);
							this.string_0 = voice.Name;
						}
					}
				}
			}
			else
			{
				this.itemContextAbstractClass = new GClass3453(this.gclass4050_0.GetItem(), EItemViewType.Handbook);
				this._infoButton.gameObject.SetActive(true);
			}
			this.UI.SubscribeEvent(this._infoButton.onClick, new UnityAction(this.method_0));
			this.UI.SubscribeEvent(this._soundButton.onClick, new UnityAction(this.method_1));
			this.UI.SubscribeEvent(this._playButton.onClick, new UnityAction(this.method_2));
			if (this.dictionary_0 == null)
			{
				for (int i = this._gameModesContainer.childCount - 1; i >= 0; i--)
				{
					UnityEngine.Object.Destroy(this._gameModesContainer.GetChild(i).gameObject);
				}
				this.dictionary_0 = new Dictionary<GClass4050.ERewardGameMode, RewardGameModeView>();
				foreach (GClass4050.ERewardGameMode key in GClass866<GClass4050.ERewardGameMode>.Values)
				{
					RewardGameModeView value = UnityEngine.Object.Instantiate<RewardGameModeView>(this._gameModeTempate, this._gameModesContainer, false);
					this.dictionary_0.Add(key, value);
				}
			}
			foreach (KeyValuePair<GClass4050.ERewardGameMode, RewardGameModeView> keyValuePair in this.dictionary_0)
			{
				GClass4050.ERewardGameMode erewardGameMode;
				RewardGameModeView rewardGameModeView;
				keyValuePair.Deconstruct(out erewardGameMode, out rewardGameModeView);
				GClass4050.ERewardGameMode erewardGameMode2 = erewardGameMode;
				RewardGameModeView rewardGameModeView2 = rewardGameModeView;
				if (this.gclass4050_0.GameMode.HasFlag(erewardGameMode2))
				{
					rewardGameModeView2.Show(erewardGameMode2);
					this.UI.AddDisposable<RewardGameModeView>(rewardGameModeView2);
				}
			}
			base.ShowGameObject();
		}

		// Token: 0x0600FAF6 RID: 64246 RVA: 0x00221849 File Offset: 0x0021FA49
		public void method_0()
		{
			this.itemContextAbstractClass.CloseDependentWindows();
			ItemUiContext.Instance.GetItemContextInteractions(this.itemContextAbstractClass, null).ExecuteInteraction(EItemInfoButton.Inspect);
		}

		// Token: 0x0600FAF7 RID: 64247 RVA: 0x0022186E File Offset: 0x0021FA6E
		public void method_1()
		{
			this.gclass3792_0.PlayVoice(this.string_0).HandleExceptions();
		}

		// Token: 0x0600FAF8 RID: 64248 RVA: 0x00221886 File Offset: 0x0021FA86
		public void method_2()
		{
		}

		// Token: 0x0600FAF9 RID: 64249 RVA: 0x00221888 File Offset: 0x0021FA88
		public override void Close()
		{
			this.gclass3792_0 = null;
			this.string_0 = null;
			base.Close();
		}

		// Token: 0x0400C0D2 RID: 49362
		[SerializeField]
		private Image _image;

		// Token: 0x0400C0D3 RID: 49363
		[SerializeField]
		private TMP_Text _rewardType;

		// Token: 0x0400C0D4 RID: 49364
		[SerializeField]
		private TMP_Text _rewardName;

		// Token: 0x0400C0D5 RID: 49365
		[SerializeField]
		private RewardGameModeView _gameModeTempate;

		// Token: 0x0400C0D6 RID: 49366
		[SerializeField]
		private Transform _gameModesContainer;

		// Token: 0x0400C0D7 RID: 49367
		[SerializeField]
		private Button _infoButton;

		// Token: 0x0400C0D8 RID: 49368
		[SerializeField]
		private Button _soundButton;

		// Token: 0x0400C0D9 RID: 49369
		[SerializeField]
		private Button _playButton;

		// Token: 0x0400C0DA RID: 49370
		[SerializeField]
		private TMP_Text _description;

		// Token: 0x0400C0DB RID: 49371
		private GClass4050 gclass4050_0;

		// Token: 0x0400C0DC RID: 49372
		private Dictionary<GClass4050.ERewardGameMode, RewardGameModeView> dictionary_0;

		// Token: 0x0400C0DD RID: 49373
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C0DE RID: 49374
		private CustomizationSolverClass customizationSolverClass;

		// Token: 0x0400C0DF RID: 49375
		private GClass3792 gclass3792_0;

		// Token: 0x0400C0E0 RID: 49376
		private string string_0;
	}
}
