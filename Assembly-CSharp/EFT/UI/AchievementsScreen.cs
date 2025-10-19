using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D55 RID: 7509
	public class AchievementsScreen : UIElement
	{
		// Token: 0x0600E5D7 RID: 58839 RVA: 0x005AA7D8 File Offset: 0x005A89D8
		public void Show(Profile profile, AbstractAchievementControllerClass achievementsController, InventoryController inventoryController, ISession session)
		{
			base.ShowGameObject();
			this._session = session;
			if (session.SessionMode == ESessionMode.Pve)
			{
				this._allPlayersPercentCanvasGroup.alpha = 0f;
				this._allPlayersPercentCanvasGroup.interactable = false;
			}
			else
			{
				this._allPlayersPercentCanvasGroup.alpha = 1f;
				this._allPlayersPercentCanvasGroup.interactable = true;
			}
			this._achievementsController = achievementsController;
			this._achievementsSortPanel.OnSort += this.Sort;
			this._achievementsSortPanel.Show(EAchievementsSortType.UnlockDate, true);
			this.PlayerModelWithStatsWindow.Show(profile, inventoryController, false);
		}

		// Token: 0x0600E5D8 RID: 58840 RVA: 0x005AA870 File Offset: 0x005A8A70
		public void ShowAchievements(EAchievementsSortType sortType, bool sortAscend)
		{
			this.UI.Dispose();
			List<AchievementTaskClass> sortedAchievements = this.GetSortedAchievements(sortType, sortAscend);
			NotesTaskDescriptionShort description = this._taskDescription.InstantiatePrefab(this._taskDescriptionTemplate);
			this.UI.AddViewList<AchievementTaskClass, GInterface519>(sortedAchievements, this._achievementViewTemplate, this._achievementsRoot, delegate(AchievementTaskClass achModel, GInterface519 view)
			{
				if (achModel.Template.Hidden && achModel.StatusData.UnlockDate == 0)
				{
					return;
				}
				view.Show(achModel, this._achievementsController, description, this._session);
			});
			this.SetupOverallPanel(sortedAchievements);
			this.SetupHiddenAchievementsPanel(sortedAchievements);
		}

		// Token: 0x0600E5D9 RID: 58841 RVA: 0x005AA8E8 File Offset: 0x005A8AE8
		public List<AchievementTaskClass> GetSortedAchievements(EAchievementsSortType sortType, bool sortAscend)
		{
			List<AchievementTaskClass> list = new List<AchievementTaskClass>();
			if (sortType != EAchievementsSortType.UnlockPercentRarity)
			{
				if (sortType == EAchievementsSortType.UnlockDate)
				{
					List<AchievementTaskClass> list2 = (from a in this._achievementsController.AchievementsBook
					where a.StatusData.UnlockDate != 0
					orderby EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)a.StatusData.UnlockDate)
					select a).ToList<AchievementTaskClass>();
					List<AchievementTaskClass> collection = (from a in this._achievementsController.AchievementsBook.Except(list2)
					orderby a.Template.Index
					select a).ToList<AchievementTaskClass>();
					if (sortAscend)
					{
						list2.Reverse();
					}
					list.AddRange(list2);
					list.AddRange(collection);
				}
			}
			else
			{
				list = (from a in this._achievementsController.AchievementsBook
				orderby a.StatusData.GlobalProgressPercent
				select a).ToList<AchievementTaskClass>();
				if (sortAscend)
				{
					list.Reverse();
				}
			}
			return list;
		}

		// Token: 0x0600E5DA RID: 58842 RVA: 0x005AA9F8 File Offset: 0x005A8BF8
		public void SetupHiddenAchievementsPanel(List<AchievementTaskClass> achievements)
		{
			int num = achievements.Count((AchievementTaskClass a) => a.Template.Hidden && a.StatusData.UnlockDate == 0);
			this._hiddenAchPanelTotalText.text = string.Format("+{0}", num);
			this._hiddenAchPanelDescriptionText.SetFormatValues(new object[]
			{
				num
			});
			this._hiddenAchPanel.transform.SetAsLastSibling();
			this._hiddenAchPanel.gameObject.SetActive(num > 0);
		}

		// Token: 0x0600E5DB RID: 58843 RVA: 0x005AAA84 File Offset: 0x005A8C84
		public void SetupOverallPanel(List<AchievementTaskClass> achievements)
		{
			int num = achievements.Count((AchievementTaskClass a) => a.StatusData.UnlockDate != 0);
			float num2 = (float)num / (float)achievements.Count;
			this._overallLabelText.SetFormatValues(new object[]
			{
				num,
				achievements.Count,
				Math.Round((double)(num2 * 100f), 0)
			});
			this._currentProgressValueText.text = string.Format("<size= 48>{0}</size>/{1}", num, achievements.Count);
			this._progressBar.fillAmount = num2;
			int num3 = achievements.Count((AchievementTaskClass a) => a.Template.Rarity == EAchievementRarity.Common && a.StatusData.UnlockDate != 0);
			int num4 = achievements.Count((AchievementTaskClass a) => a.Template.Rarity == EAchievementRarity.Rare && a.StatusData.UnlockDate != 0);
			int num5 = achievements.Count((AchievementTaskClass a) => a.Template.Rarity == EAchievementRarity.Legendary && a.StatusData.UnlockDate != 0);
			this._commonAchievementsCountText.text = num3.ToString();
			this._rareAchievementsCountText.text = num4.ToString();
			this._legendaryAchievementsCountText.text = num5.ToString();
		}

		// Token: 0x0600E5DC RID: 58844 RVA: 0x00210DB4 File Offset: 0x0020EFB4
		public void Sort(EAchievementsSortType sortType, bool sortDirection)
		{
			this.ShowAchievements(sortType, sortDirection);
		}

		// Token: 0x0600E5DD RID: 58845 RVA: 0x00210DBE File Offset: 0x0020EFBE
		public override void Close()
		{
			this._achievementsSortPanel.OnSort -= this.Sort;
			this.PlayerModelWithStatsWindow.Close();
			base.Close();
		}

		// Token: 0x0400ADFB RID: 44539
		[SerializeField]
		private LocalizedText _overallLabelText;

		// Token: 0x0400ADFC RID: 44540
		[SerializeField]
		private TMP_Text _currentProgressValueText;

		// Token: 0x0400ADFD RID: 44541
		[SerializeField]
		private Image _progressBar;

		// Token: 0x0400ADFE RID: 44542
		[SerializeField]
		private TMP_Text _commonAchievementsCountText;

		// Token: 0x0400ADFF RID: 44543
		[SerializeField]
		private TMP_Text _rareAchievementsCountText;

		// Token: 0x0400AE00 RID: 44544
		[SerializeField]
		private TMP_Text _legendaryAchievementsCountText;

		// Token: 0x0400AE01 RID: 44545
		[SerializeField]
		private GameObject _hiddenAchPanel;

		// Token: 0x0400AE02 RID: 44546
		[SerializeField]
		private TMP_Text _hiddenAchPanelTotalText;

		// Token: 0x0400AE03 RID: 44547
		[SerializeField]
		private LocalizedText _hiddenAchPanelDescriptionText;

		// Token: 0x0400AE04 RID: 44548
		[SerializeField]
		private GInterface519 _achievementViewTemplate;

		// Token: 0x0400AE05 RID: 44549
		[SerializeField]
		private GameObject _taskDescriptionTemplate;

		// Token: 0x0400AE06 RID: 44550
		[SerializeField]
		private GameObject _taskDescription;

		// Token: 0x0400AE07 RID: 44551
		[SerializeField]
		private RectTransform _achievementsRoot;

		// Token: 0x0400AE08 RID: 44552
		[SerializeField]
		private AchievementsSortPanel _achievementsSortPanel;

		// Token: 0x0400AE09 RID: 44553
		[SerializeField]
		private CanvasGroup _allPlayersPercentCanvasGroup;

		// Token: 0x0400AE0A RID: 44554
		private AbstractAchievementControllerClass _achievementsController;

		// Token: 0x0400AE0B RID: 44555
		private ISession _session;

		// Token: 0x0400AE0C RID: 44556
		public InventoryPlayerModelWithStatsWindow PlayerModelWithStatsWindow;

		// Token: 0x020033A9 RID: 13225
		public class AchievementsTabController : GClass3800<AchievementsScreen>
		{
			// Token: 0x06014903 RID: 84227 RVA: 0x0025738D File Offset: 0x0025558D
			public AchievementsTabController(Profile profile, AchievementsScreen achievementsScreen, AbstractAchievementControllerClass achievementsController, InventoryController inventoryController, ISession session) : base(achievementsScreen)
			{
				this.Profile = profile;
				this.AchievementsController = achievementsController;
				this.InventoryController = inventoryController;
				this.Session = session;
			}

			// Token: 0x06014904 RID: 84228 RVA: 0x002573B4 File Offset: 0x002555B4
			public override void Show()
			{
				this.Gparam_0.Show(this.Profile, this.AchievementsController, this.InventoryController, this.Session);
			}

			// Token: 0x04011394 RID: 70548
			[NonSerialized]
			public AbstractAchievementControllerClass AchievementsController;

			// Token: 0x04011395 RID: 70549
			[NonSerialized]
			public ISession Session;

			// Token: 0x04011396 RID: 70550
			[NonSerialized]
			public Profile Profile;

			// Token: 0x04011397 RID: 70551
			[CanBeNull]
			[NonSerialized]
			public InventoryController InventoryController;
		}

		// Token: 0x020033AA RID: 13226
		[CompilerGenerated]
		[Serializable]
		public class Class2739
		{
			// Token: 0x06014907 RID: 84231 RVA: 0x002573ED File Offset: 0x002555ED
			public float <GetSortedAchievements>b__21_0(AchievementTaskClass a)
			{
				return a.StatusData.GlobalProgressPercent;
			}

			// Token: 0x06014908 RID: 84232 RVA: 0x002573FA File Offset: 0x002555FA
			public bool <GetSortedAchievements>b__21_1(AchievementTaskClass a)
			{
				return a.StatusData.UnlockDate != 0;
			}

			// Token: 0x06014909 RID: 84233 RVA: 0x0025740A File Offset: 0x0025560A
			public DateTime <GetSortedAchievements>b__21_2(AchievementTaskClass a)
			{
				return EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)a.StatusData.UnlockDate);
			}

			// Token: 0x0601490A RID: 84234 RVA: 0x0025741D File Offset: 0x0025561D
			public int <GetSortedAchievements>b__21_3(AchievementTaskClass a)
			{
				return a.Template.Index;
			}

			// Token: 0x0601490B RID: 84235 RVA: 0x0025742A File Offset: 0x0025562A
			public bool <SetupHiddenAchievementsPanel>b__22_0(AchievementTaskClass a)
			{
				return a.Template.Hidden && a.StatusData.UnlockDate == 0;
			}

			// Token: 0x0601490C RID: 84236 RVA: 0x00257449 File Offset: 0x00255649
			public bool <SetupOverallPanel>b__23_0(AchievementTaskClass a)
			{
				return a.StatusData.UnlockDate != 0;
			}

			// Token: 0x0601490D RID: 84237 RVA: 0x00257459 File Offset: 0x00255659
			public bool <SetupOverallPanel>b__23_1(AchievementTaskClass a)
			{
				return a.Template.Rarity == EAchievementRarity.Common && a.StatusData.UnlockDate != 0;
			}

			// Token: 0x0601490E RID: 84238 RVA: 0x00257478 File Offset: 0x00255678
			public bool <SetupOverallPanel>b__23_2(AchievementTaskClass a)
			{
				return a.Template.Rarity == EAchievementRarity.Rare && a.StatusData.UnlockDate != 0;
			}

			// Token: 0x0601490F RID: 84239 RVA: 0x00257498 File Offset: 0x00255698
			public bool <SetupOverallPanel>b__23_3(AchievementTaskClass a)
			{
				return a.Template.Rarity == EAchievementRarity.Legendary && a.StatusData.UnlockDate != 0;
			}

			// Token: 0x04011398 RID: 70552
			public static readonly AchievementsScreen.Class2739 class2739_0 = new AchievementsScreen.Class2739();

			// Token: 0x04011399 RID: 70553
			public static Func<AchievementTaskClass, float> func_0;

			// Token: 0x0401139A RID: 70554
			public static Func<AchievementTaskClass, bool> func_1;

			// Token: 0x0401139B RID: 70555
			public static Func<AchievementTaskClass, DateTime> func_2;

			// Token: 0x0401139C RID: 70556
			public static Func<AchievementTaskClass, int> func_3;

			// Token: 0x0401139D RID: 70557
			public static Func<AchievementTaskClass, bool> func_4;

			// Token: 0x0401139E RID: 70558
			public static Func<AchievementTaskClass, bool> func_5;

			// Token: 0x0401139F RID: 70559
			public static Func<AchievementTaskClass, bool> func_6;

			// Token: 0x040113A0 RID: 70560
			public static Func<AchievementTaskClass, bool> func_7;

			// Token: 0x040113A1 RID: 70561
			public static Func<AchievementTaskClass, bool> func_8;
		}

		// Token: 0x020033AB RID: 13227
		[CompilerGenerated]
		public class Class2740
		{
			// Token: 0x06014911 RID: 84241 RVA: 0x002574C0 File Offset: 0x002556C0
			public void <ShowAchievements>b__0(AchievementTaskClass achModel, GInterface519 view)
			{
				if (achModel.Template.Hidden && achModel.StatusData.UnlockDate == 0)
				{
					return;
				}
				view.Show(achModel, this.achievementsScreen_0._achievementsController, this.description, this.achievementsScreen_0._session);
			}

			// Token: 0x040113A2 RID: 70562
			public AchievementsScreen achievementsScreen_0;

			// Token: 0x040113A3 RID: 70563
			public NotesTaskDescriptionShort description;
		}
	}
}
