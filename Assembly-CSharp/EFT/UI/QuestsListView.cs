using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF9 RID: 7929
	public class QuestsListView : UIElement
	{
		// Token: 0x1700290B RID: 10507
		// (get) Token: 0x0600F3C0 RID: 62400 RVA: 0x0021BF7B File Offset: 0x0021A17B
		// (set) Token: 0x0600F3C1 RID: 62401 RVA: 0x005E17FC File Offset: 0x005DF9FC
		public static bool ListShowLocked
		{
			get
			{
				if (QuestsListView._listShowLocked == null)
				{
					QuestsListView._listShowLocked = new bool?(PlayerPrefHelperClass.GetBool("quests_list_ShowLocked", false));
				}
				return QuestsListView._listShowLocked.Value;
			}
			set
			{
				bool? listShowLocked = QuestsListView._listShowLocked;
				if (listShowLocked.GetValueOrDefault() == value & listShowLocked != null)
				{
					return;
				}
				QuestsListView._listShowLocked = new bool?(value);
				PlayerPrefHelperClass.SetBool("quests_list_ShowLocked", QuestsListView._listShowLocked.GetValueOrDefault());
			}
		}

		// Token: 0x0600F3C2 RID: 62402 RVA: 0x0021BFA8 File Offset: 0x0021A1A8
		public void Awake()
		{
			this._toggleShowCompleted.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleShowCompleted));
			this._toggleShowLocked.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleShowLocked));
		}

		// Token: 0x0600F3C3 RID: 62403 RVA: 0x005E1848 File Offset: 0x005DFA48
		public void Show(ISession backendSession, InventoryController inventoryController, AbstractQuestControllerClass questController, TraderClass trader, QuestView questView)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this._backendSession = backendSession;
			this._questController = questController;
			this._questView = questView;
			this._inventoryController = inventoryController;
			this._trader = trader;
			string traderId = trader.Id;
			this._toggleShowCompleted.isOn = this._listShowCompleted;
			this._toggleShowLocked.isOn = QuestsListView.ListShowLocked;
			GInterface156<QuestClass> ginterface = this._questController.Quests.BindWhere((QuestClass x) => x.IsVisible && x.Template != null && x.Template.TraderId == traderId);
			this._questBindableViewList = new GClass3823<QuestClass, QuestListItem>(ginterface, this._questListItemPrefab, this._questListContainer, delegate(QuestClass item, QuestListItem view)
			{
				if (item.QuestStatus == EQuestStatus.Locked || item.QuestStatus == EQuestStatus.Started)
				{
					item.CheckForStatusChange(false, true);
				}
				view.Init(item, new Action<QuestListItem>(this.OnQuestSelected));
				int questsSuccessCount = this._questController.Quests.GetQuestsSuccessCount(traderId);
				int num = this._questController.Quests.GetQuestsCount(traderId);
				num = Math.Max(questsSuccessCount, num);
				this._questsCounterText.text = string.Format("{0}/{1}", questsSuccessCount, num);
			});
			this._questBindableViewList.OnRemove += this.OnRemoveQuestFromList;
			this._questBindableViewList.OnItemAdded += this.QuestAddedHandler;
			this._questController.OnConditionalStatusChanged += this.UpdateVisibility;
			this.UI.AddDisposable(delegate()
			{
				this._questBindableViewList.OnRemove -= this.OnRemoveQuestFromList;
				this._questBindableViewList.OnItemAdded -= this.QuestAddedHandler;
				this._questController.OnConditionalStatusChanged -= this.UpdateVisibility;
			});
			this.UI.AddDisposable<GClass3823<QuestClass, QuestListItem>>(this._questBindableViewList);
			this.UpdateVisibility();
			if (!ginterface.Any<QuestClass>())
			{
				this._questsCounterText.text = "0/0";
			}
		}

		// Token: 0x0600F3C4 RID: 62404 RVA: 0x0021BFE2 File Offset: 0x0021A1E2
		public void QuestAddedHandler(QuestClass addedQuest, QuestListItem view)
		{
			this.UpdateSingleQuestVisibility(view);
			this.AutoSelectQuest();
		}

		// Token: 0x0600F3C5 RID: 62405 RVA: 0x0021BFF1 File Offset: 0x0021A1F1
		public void OnRemoveQuestFromList(QuestClass removedQuest)
		{
			if (removedQuest.Id == this._questView.QuestId)
			{
				this.AutoSelectQuest();
			}
		}

		// Token: 0x0600F3C6 RID: 62406 RVA: 0x005E1994 File Offset: 0x005DFB94
		public void UpdateVisibility()
		{
			if (this._questBindableViewList == null)
			{
				return;
			}
			foreach (KeyValuePair<QuestClass, QuestListItem> keyValuePair in this._questBindableViewList)
			{
				QuestClass questClass;
				QuestListItem questListItem;
				keyValuePair.Deconstruct(out questClass, out questListItem);
				QuestListItem questView = questListItem;
				this.UpdateSingleQuestVisibility(questView);
			}
			this.AutoSelect();
		}

		// Token: 0x0600F3C7 RID: 62407 RVA: 0x0021C011 File Offset: 0x0021A211
		public void UpdateSingleQuestVisibility(QuestListItem questView)
		{
			questView.gameObject.SetActive(!this._questListExcludeFilter.Contains(questView.Quest.QuestStatus) && questView.Quest.IsVisible);
		}

		// Token: 0x0600F3C8 RID: 62408 RVA: 0x0021C044 File Offset: 0x0021A244
		public void AutoSelect()
		{
			if ((this._questListItemSelected != null && !this._questListItemSelected.gameObject.activeSelf) || this._questListItemSelected == null)
			{
				this.AutoSelectQuest();
			}
		}

		// Token: 0x0600F3C9 RID: 62409 RVA: 0x005E1A00 File Offset: 0x005DFC00
		public void AutoSelectQuest()
		{
			bool flag = false;
			using (IEnumerator<KeyValuePair<QuestClass, QuestListItem>> enumerator = (from item in this._questBindableViewList
			where item.Value.gameObject.activeSelf
			select item).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<QuestClass, QuestListItem> keyValuePair = enumerator.Current;
					QuestClass questClass;
					QuestListItem questListItem;
					keyValuePair.Deconstruct(out questClass, out questListItem);
					QuestListItem view = questListItem;
					this.OnQuestSelected(view);
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
			this._questListItemSelected = null;
			this._questView.Close();
		}

		// Token: 0x0600F3CA RID: 62410 RVA: 0x005E1A9C File Offset: 0x005DFC9C
		public void OnQuestSelected(QuestListItem view)
		{
			if (this._questListItemSelected == view)
			{
				return;
			}
			if (this._questListItemSelected != null)
			{
				this._questListItemSelected.SetSelected(false);
			}
			this._questListItemSelected = view;
			this._questListItemSelected.SetSelected(true);
			this._questView.gameObject.SetActive(true);
			this._questView.Show(this._backendSession, this._inventoryController, this._questController, view.Quest, this._trader);
			view.Quest.IsViewed = true;
		}

		// Token: 0x0600F3CB RID: 62411 RVA: 0x005E1B2C File Offset: 0x005DFD2C
		public void OnToggleShowCompleted(bool show)
		{
			this._listShowCompleted = show;
			if (show)
			{
				this._questListExcludeFilter.Remove(EQuestStatus.Success);
				this._questListExcludeFilter.Remove(EQuestStatus.Fail);
			}
			else
			{
				this._questListExcludeFilter.Add(EQuestStatus.Success);
				this._questListExcludeFilter.Add(EQuestStatus.Fail);
			}
			this.UpdateVisibility();
		}

		// Token: 0x0600F3CC RID: 62412 RVA: 0x0021C07A File Offset: 0x0021A27A
		public void OnToggleShowLocked(bool show)
		{
			QuestsListView.ListShowLocked = show;
			if (show)
			{
				this._questListExcludeFilter.Remove(EQuestStatus.Locked);
			}
			else
			{
				this._questListExcludeFilter.Add(EQuestStatus.Locked);
			}
			this.UpdateVisibility();
		}

		// Token: 0x0600F3CD RID: 62413 RVA: 0x0021C0A6 File Offset: 0x0021A2A6
		public override void Close()
		{
			base.Close();
			this._questBindableViewList = null;
		}

		// Token: 0x0400BABD RID: 47805
		private const string LIST_SHOW_LOCKED_KEY = "quests_list_ShowLocked";

		// Token: 0x0400BABE RID: 47806
		[SerializeField]
		private RectTransform _questListContainer;

		// Token: 0x0400BABF RID: 47807
		[SerializeField]
		private QuestListItem _questListItemPrefab;

		// Token: 0x0400BAC0 RID: 47808
		[SerializeField]
		private TMP_Text _questsCounterText;

		// Token: 0x0400BAC1 RID: 47809
		[SerializeField]
		private Toggle _toggleShowCompleted;

		// Token: 0x0400BAC2 RID: 47810
		[SerializeField]
		private Toggle _toggleShowLocked;

		// Token: 0x0400BAC3 RID: 47811
		private AbstractQuestControllerClass _questController;

		// Token: 0x0400BAC4 RID: 47812
		private QuestView _questView;

		// Token: 0x0400BAC5 RID: 47813
		private ISession _backendSession;

		// Token: 0x0400BAC6 RID: 47814
		private GClass3823<QuestClass, QuestListItem> _questBindableViewList;

		// Token: 0x0400BAC7 RID: 47815
		private QuestListItem _questListItemSelected;

		// Token: 0x0400BAC8 RID: 47816
		private readonly List<EQuestStatus> _questListExcludeFilter = new List<EQuestStatus>();

		// Token: 0x0400BAC9 RID: 47817
		private InventoryController _inventoryController;

		// Token: 0x0400BACA RID: 47818
		private TraderClass _trader;

		// Token: 0x0400BACB RID: 47819
		private bool _listShowCompleted;

		// Token: 0x0400BACC RID: 47820
		private static bool? _listShowLocked;

		// Token: 0x020035E6 RID: 13798
		[CompilerGenerated]
		[Serializable]
		public class Class3090
		{
			// Token: 0x06014FE3 RID: 85987 RVA: 0x0025C152 File Offset: 0x0025A352
			public bool <AutoSelectQuest>b__26_0(KeyValuePair<QuestClass, QuestListItem> item)
			{
				return item.Value.gameObject.activeSelf;
			}

			// Token: 0x04011B63 RID: 72547
			public static readonly QuestsListView.Class3090 class3090_0 = new QuestsListView.Class3090();

			// Token: 0x04011B64 RID: 72548
			public static Func<KeyValuePair<QuestClass, QuestListItem>, bool> func_0;
		}

		// Token: 0x020035E7 RID: 13799
		[CompilerGenerated]
		public class Class3091
		{
			// Token: 0x06014FE5 RID: 85989 RVA: 0x0025C16D File Offset: 0x0025A36D
			public bool <Show>b__0(QuestClass x)
			{
				return x.IsVisible && x.Template != null && x.Template.TraderId == this.traderId;
			}

			// Token: 0x06014FE6 RID: 85990 RVA: 0x007051A4 File Offset: 0x007033A4
			public void <Show>b__1(QuestClass item, QuestListItem view)
			{
				if (item.QuestStatus == EQuestStatus.Locked || item.QuestStatus == EQuestStatus.Started)
				{
					item.CheckForStatusChange(false, true);
				}
				view.Init(item, new Action<QuestListItem>(this.questsListView_0.OnQuestSelected));
				int questsSuccessCount = this.questsListView_0._questController.Quests.GetQuestsSuccessCount(this.traderId);
				int num = this.questsListView_0._questController.Quests.GetQuestsCount(this.traderId);
				num = Math.Max(questsSuccessCount, num);
				this.questsListView_0._questsCounterText.text = string.Format("{0}/{1}", questsSuccessCount, num);
			}

			// Token: 0x06014FE7 RID: 85991 RVA: 0x00705248 File Offset: 0x00703448
			public void <Show>b__2()
			{
				this.questsListView_0._questBindableViewList.OnRemove -= this.questsListView_0.OnRemoveQuestFromList;
				this.questsListView_0._questBindableViewList.OnItemAdded -= this.questsListView_0.QuestAddedHandler;
				this.questsListView_0._questController.OnConditionalStatusChanged -= this.questsListView_0.UpdateVisibility;
			}

			// Token: 0x04011B65 RID: 72549
			public string traderId;

			// Token: 0x04011B66 RID: 72550
			public QuestsListView questsListView_0;
		}
	}
}
