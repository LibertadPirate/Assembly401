using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Counters;
using EFT.InventoryLogic;
using EFT.Utilities;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F69 RID: 8041
	public class InventoryPlayerModelWithStatsWindow : UIElement
	{
		// Token: 0x1400040F RID: 1039
		// (add) Token: 0x0600F7F5 RID: 63477 RVA: 0x005EEA64 File Offset: 0x005ECC64
		// (remove) Token: 0x0600F7F6 RID: 63478 RVA: 0x005EEA9C File Offset: 0x005ECC9C
		public event Action<GClass3682> OnCustomizationChanged
		{
			[CompilerGenerated]
			add
			{
				Action<GClass3682> action = this.action_0;
				Action<GClass3682> action2;
				do
				{
					action2 = action;
					Action<GClass3682> value2 = (Action<GClass3682>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GClass3682>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GClass3682> action = this.action_0;
				Action<GClass3682> action2;
				do
				{
					action2 = action;
					Action<GClass3682> value2 = (Action<GClass3682>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GClass3682>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F7F7 RID: 63479 RVA: 0x0021F4BB File Offset: 0x0021D6BB
		public void Show(Profile profile, [CanBeNull] InventoryController inventoryController, bool isInMatching)
		{
			this.Show(profile, profile.Experience, profile.Info.SelectedMemberCategory, profile.EftStats, profile.GetVisualEquipmentState(false), inventoryController, isInMatching);
		}

		// Token: 0x0600F7F8 RID: 63480 RVA: 0x005EEAD4 File Offset: 0x005ECCD4
		public void Show(GInterface214 profileDataContainer, int experience, EMemberCategory memberCategory, ProfileStats stats, LastPlayerStateClass playerVisualRepresentation, [CanBeNull] InventoryController inventoryController, bool isInMatching)
		{
			if (inventoryController != null)
			{
				inventoryController.StopProcesses();
			}
			ItemUiContext.Instance.CloseAllWindows();
			base.ShowGameObject();
			this._playerLevelPanel.Set(InfoClass.GetLevel(experience), ESideType.Pmc);
			this._nicknameLabel.text = profileDataContainer.GetCorrectedNickname();
			EMemberCategory category = (profileDataContainer.Side != EPlayerSide.Savage) ? memberCategory : EMemberCategory.Default;
			this._specialIcon.Show(category, null, true, profileDataContainer.PrestigeLevel);
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
			numberFormatInfo.NumberGroupSeparator = " ";
			this._experienceLabel.text = experience.ToString("#,0", numberFormatInfo);
			if (this._clothingPanel)
			{
				this.method_2(playerVisualRepresentation, inventoryController, isInMatching);
				this.UI.AddDisposable<InventoryClothingSelectionPanel>(this._clothingPanel);
			}
			this.method_3(playerVisualRepresentation, inventoryController);
			this.UI.AddDisposable<PlayerModelView>(this._playerModelView);
			this.method_1(profileDataContainer);
			this.method_0(stats);
		}

		// Token: 0x0600F7F9 RID: 63481 RVA: 0x005EEBD0 File Offset: 0x005ECDD0
		public void method_0(ProfileStats stats)
		{
			long allLong = stats.OverallCounters.GetAllLong(new object[]
			{
				CounterTag.Sessions
			});
			long allLong2 = stats.OverallCounters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Left
			});
			long allLong3 = stats.OverallCounters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Survived
			});
			long allLong4 = stats.OverallCounters.GetAllLong(new object[]
			{
				CounterTag.Deaths
			});
			long allLong5 = stats.OverallCounters.GetAllLong(new object[]
			{
				CounterTag.Kills
			});
			long totalInGameTime = stats.TotalInGameTime;
			ShortStatsPanel shortStatsPanel = this._shortStatsPanel;
			float kills = (float)allLong5;
			shortStatsPanel.SetStats((float)allLong, kills, (float)((allLong > 0L) ? ((int)((float)allLong2 / (float)allLong * 100f)) : 0), (float)((allLong > 0L) ? ((int)((float)allLong3 / (float)allLong * 100f)) : 0), (allLong4 > 0L) ? ((float)Math.Round((double)allLong5 / (double)allLong4, 2)) : 0f, InventoryPlayerModelWithStatsWindow.smethod_0(totalInGameTime));
		}

		// Token: 0x0600F7FA RID: 63482 RVA: 0x005EECF8 File Offset: 0x005ECEF8
		public void method_1(GInterface214 profile)
		{
			EPlayerSide side = profile.Side;
			int prestigeLevel = profile.PrestigeLevel;
			switch (side)
			{
			case EPlayerSide.Usec:
				this._sideImage.sprite = this._usecSprite;
				goto IL_65;
			case EPlayerSide.Bear:
				this._sideImage.sprite = this._bearSprite;
				goto IL_65;
			case EPlayerSide.Savage:
				this._sideImage.sprite = this._noSprite;
				goto IL_65;
			}
			throw new ArgumentOutOfRangeException();
			IL_65:
			this._sideImage.SetNativeSize();
			if (prestigeLevel > 0)
			{
				PrestigeIconsData prestigeLevelIconData = EFTHardSettings.Instance.ChatSpecialIconSettings.GetPrestigeLevelIconData(prestigeLevel);
				this._prestigeImage.sprite = prestigeLevelIconData.BigIcon;
			}
			else
			{
				this._prestigeImage.sprite = this._noSprite;
			}
			if (this._prestigeHover != null)
			{
				this._prestigeHover.SetMessageText(string.Format("PrestigeTooltip{0}".Localized(null), prestigeLevel), false);
			}
			this._prestigeImage.SetNativeSize();
		}

		// Token: 0x0600F7FB RID: 63483 RVA: 0x005EEDEC File Offset: 0x005ECFEC
		public void method_2(LastPlayerStateClass playerVisualRepresentation, [CanBeNull] InventoryController inventoryController, bool isInMatching)
		{
			InventoryPlayerModelWithStatsWindow.Class3160 @class = new InventoryPlayerModelWithStatsWindow.Class3160();
			@class.playerVisualRepresentation = playerVisualRepresentation;
			@class.inventoryPlayerModelWithStatsWindow_0 = this;
			@class.inventoryController = inventoryController;
			bool flag = !GClass2340.InRaid;
			this._clothingPanel.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			EPlayerSide side = @class.playerVisualRepresentation.Info.Side;
			IEnumerable<GClass3682> availableSuites = Singleton<CustomizationSolverClass>.Instance.GetAvailableSuites(side);
			List<GClass3682> list = new List<GClass3682>();
			List<GClass3682> list2 = new List<GClass3682>();
			MongoID a = @class.playerVisualRepresentation.Customization[EBodyModelPart.Body];
			MongoID a2 = @class.playerVisualRepresentation.Customization[EBodyModelPart.Feet];
			GClass3682 selectedUpperSuite = null;
			GClass3682 selectedLowerSuite = null;
			foreach (GClass3682 gclass in availableSuites)
			{
				GClass3683 gclass2 = gclass as GClass3683;
				if (gclass2 == null)
				{
					GClass3684 gclass3 = gclass as GClass3684;
					if (gclass3 == null)
					{
						continue;
					}
					list2.Add(gclass3);
				}
				else
				{
					list.Add(gclass2);
				}
				if (a == gclass.MainBodyPartItem)
				{
					selectedUpperSuite = gclass;
				}
				else if (a2 == gclass.MainBodyPartItem)
				{
					selectedLowerSuite = gclass;
				}
			}
			this._clothingPanel.Show(list, selectedUpperSuite, list2, selectedLowerSuite, isInMatching, new Action<GClass3682>(@class.method_0));
		}

		// Token: 0x0600F7FC RID: 63484 RVA: 0x005EEF38 File Offset: 0x005ED138
		public void method_3(LastPlayerStateClass playerVisualRepresentation, InventoryController inventoryController)
		{
			this._playerModelView.Show(playerVisualRepresentation, inventoryController, new Action(this.method_5), 0f, null, true).HandleExceptions();
		}

		// Token: 0x0600F7FD RID: 63485 RVA: 0x005EEF74 File Offset: 0x005ED174
		public static string smethod_0(long seconds)
		{
			return string.Format("{0:0.##}", TimeSpan.FromSeconds((double)seconds).TotalHours);
		}

		// Token: 0x0600F7FE RID: 63486 RVA: 0x0021F4E4 File Offset: 0x0021D6E4
		public void method_4(PointerEventData pointerData)
		{
			this._rotator.Rotate(pointerData.delta.x);
		}

		// Token: 0x0600F800 RID: 63488 RVA: 0x005EEFA0 File Offset: 0x005ED1A0
		[CompilerGenerated]
		public void method_5()
		{
			if (this._playerModelView == null)
			{
				return;
			}
			this._rotator.Init(this._playerModelView.ModelPlayerPoser.transform);
			this._dragTrigger.onDrag += this.method_4;
			this.UI.AddDisposable(new Action(this.method_6));
		}

		// Token: 0x0600F801 RID: 63489 RVA: 0x0021F504 File Offset: 0x0021D704
		[CompilerGenerated]
		public void method_6()
		{
			this._dragTrigger.onDrag -= this.method_4;
		}

		// Token: 0x0400BE00 RID: 48640
		[SerializeField]
		private CustomTextMeshProUGUI _nicknameLabel;

		// Token: 0x0400BE01 RID: 48641
		[SerializeField]
		private ChatSpecialIcon _specialIcon;

		// Token: 0x0400BE02 RID: 48642
		[SerializeField]
		private CustomTextMeshProUGUI _experienceLabel;

		// Token: 0x0400BE03 RID: 48643
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400BE04 RID: 48644
		[SerializeField]
		private XCoordRotation _rotator;

		// Token: 0x0400BE05 RID: 48645
		[SerializeField]
		private PlayerLevelPanel _playerLevelPanel;

		// Token: 0x0400BE06 RID: 48646
		[SerializeField]
		private ShortStatsPanel _shortStatsPanel;

		// Token: 0x0400BE07 RID: 48647
		[SerializeField]
		private Image _sideImage;

		// Token: 0x0400BE08 RID: 48648
		[SerializeField]
		private Sprite _bearSprite;

		// Token: 0x0400BE09 RID: 48649
		[SerializeField]
		private Sprite _usecSprite;

		// Token: 0x0400BE0A RID: 48650
		[SerializeField]
		private Sprite _noSprite;

		// Token: 0x0400BE0B RID: 48651
		[SerializeField]
		private Image _prestigeImage;

		// Token: 0x0400BE0C RID: 48652
		[SerializeField]
		private HoverTooltipArea _prestigeHover;

		// Token: 0x0400BE0D RID: 48653
		[SerializeField]
		private DragTrigger _dragTrigger;

		// Token: 0x0400BE0E RID: 48654
		[SerializeField]
		private InventoryClothingSelectionPanel _clothingPanel;

		// Token: 0x0400BE0F RID: 48655
		[CompilerGenerated]
		private Action<GClass3682> action_0;

		// Token: 0x02003671 RID: 13937
		[CompilerGenerated]
		public class Class3160
		{
			// Token: 0x0601514C RID: 86348 RVA: 0x0070AA38 File Offset: 0x00708C38
			public void method_0(GClass3682 suite)
			{
				suite.SetClothingsToProfile(this.playerVisualRepresentation.Customization);
				if (this.inventoryPlayerModelWithStatsWindow_0._playerModelView.gameObject.activeSelf)
				{
					this.inventoryPlayerModelWithStatsWindow_0._playerModelView.Close();
				}
				this.inventoryPlayerModelWithStatsWindow_0.method_3(this.playerVisualRepresentation, this.inventoryController);
				Action<GClass3682> action_ = this.inventoryPlayerModelWithStatsWindow_0.action_0;
				if (action_ == null)
				{
					return;
				}
				action_(suite);
			}

			// Token: 0x04011D5E RID: 73054
			public LastPlayerStateClass playerVisualRepresentation;

			// Token: 0x04011D5F RID: 73055
			public InventoryPlayerModelWithStatsWindow inventoryPlayerModelWithStatsWindow_0;

			// Token: 0x04011D60 RID: 73056
			public InventoryController inventoryController;
		}
	}
}
