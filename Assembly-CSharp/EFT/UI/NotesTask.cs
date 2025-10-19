using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB4 RID: 7860
	public class NotesTask : UIElement
	{
		// Token: 0x140003F3 RID: 1011
		// (add) Token: 0x0600F231 RID: 62001 RVA: 0x005D9D5C File Offset: 0x005D7F5C
		// (remove) Token: 0x0600F232 RID: 62002 RVA: 0x005D9D94 File Offset: 0x005D7F94
		public event Action<RectTransform> OnSelected
		{
			[CompilerGenerated]
			add
			{
				Action<RectTransform> action = this.action_0;
				Action<RectTransform> action2;
				do
				{
					action2 = action;
					Action<RectTransform> value2 = (Action<RectTransform>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<RectTransform>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<RectTransform> action = this.action_0;
				Action<RectTransform> action2;
				do
				{
					action2 = action;
					Action<RectTransform> value2 = (Action<RectTransform>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<RectTransform>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170028FC RID: 10492
		// (get) Token: 0x0600F233 RID: 62003 RVA: 0x0021AC72 File Offset: 0x00218E72
		// (set) Token: 0x0600F234 RID: 62004 RVA: 0x0021AC7A File Offset: 0x00218E7A
		public bool Boolean_0 { get; set; }

		// Token: 0x0600F235 RID: 62005 RVA: 0x005D9DCC File Offset: 0x005D7FCC
		public void Show(QuestClass quest, ISession session, InventoryController inventoryController, AbstractQuestControllerClass questController, NotesTaskDescriptionShort description, GClass3794 favoriteQuests, bool availability)
		{
			base.ShowGameObject();
			this.method_0();
			this._favoriteButton.Init(quest.Id, favoriteQuests);
			if (!quest.NecessaryConditions.Any<Condition>())
			{
				Debug.LogWarning("Quest.NecessaryConditions is empty");
				return;
			}
			this.questClass = quest;
			this.iSession = session;
			this.inventoryController_0 = inventoryController;
			this.abstractQuestControllerClass = questController;
			this._typeIcon.sprite = EFTHardSettings.Instance.StaticIcons.QuestIconTypeSprites[quest.IconType];
			this._taskLabel.text = quest.Template.Name;
			this._locationLabel.text = (quest.Template.LocationId + " Name").Localized(null);
			this._progressView.Show(quest);
			this.notesTaskDescriptionShort_0 = description;
			this.Boolean_0 = availability;
			switch (quest.QuestStatus)
			{
			case EQuestStatus.Locked:
			case EQuestStatus.AvailableForStart:
			case EQuestStatus.Success:
			case EQuestStatus.Fail:
				Debug.LogError("<b>Quest.</b> Unexpected quest status in Notes Task!");
				goto IL_1E2;
			case EQuestStatus.Started:
				this._statusBackground.color = this.method_5("active");
				this._statusLabel.text = "QuestStatusStarted".Localized(null);
				this._statusLabel.color = this.method_5("active_font");
				goto IL_1E2;
			case EQuestStatus.AvailableForFinish:
				this._statusBackground.color = this.method_5("finished");
				this._statusLabel.text = "QuestStatusSuccess".Localized(null);
				this._statusLabel.color = this.method_5("finished_font");
				goto IL_1E2;
			case EQuestStatus.MarkedAsFailed:
				this._statusBackground.color = this.method_5("failed");
				this._statusLabel.text = "QuestStatusFail".Localized(null);
				this._statusLabel.color = this.method_5("failed_font");
				goto IL_1E2;
			}
			throw new ArgumentOutOfRangeException();
			IL_1E2:
			this.method_3(this.method_5("default"));
			this.method_4(false);
			GClass3996 gclass = quest as GClass3996;
			bool active;
			if ((active = (gclass != null)) && gclass.NeedCountdown)
			{
				this._timerLabel.gameObject.SetActive(true);
				this.ienumerator_0 = this.StartBehaviourTimer(1f, true, new Action(this.method_6));
				this.method_6();
			}
			else
			{
				this._timerLabel.gameObject.SetActive(false);
			}
			GameObject[] dailyQuestObjects = this._dailyQuestObjects;
			for (int i = 0; i < dailyQuestObjects.Length; i++)
			{
				dailyQuestObjects[i].SetActive(active);
			}
			this.ScavBackground.gameObject.SetActive(quest.Template.PlayerGroup.IsScav());
			this.ScavBackground.color = this.method_5("scav_normal");
			Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.questClass.Template.TraderId].GetAndAssignAvatar(this._traderAvatar, base.CancellationToken).HandleExceptions();
		}

		// Token: 0x0600F236 RID: 62006 RVA: 0x005DA0C8 File Offset: 0x005D82C8
		public void method_0()
		{
			if (this.bool_1)
			{
				return;
			}
			this.bool_1 = true;
			foreach (TextMeshProUGUI textMeshProUGUI in this._labels)
			{
				this.dictionary_0.Add(textMeshProUGUI, textMeshProUGUI.color);
			}
			base.GetComponent<Toggle>().onValueChanged.AddListener(new UnityAction<bool>(this.method_8));
		}

		// Token: 0x0600F237 RID: 62007 RVA: 0x005DA154 File Offset: 0x005D8354
		public void method_1()
		{
			this.method_3(this.method_5("selected"));
			this.ScavBackground.color = this.method_5("scav_selected");
			this.method_4(true);
			this.notesTaskDescriptionShort_0.transform.SetParent(base.transform);
			this.notesTaskDescriptionShort_0.Show<QuestClass, AbstractQuestControllerClass>(this.questClass, this.inventoryController_0, this.abstractQuestControllerClass, this.iSession);
			this._favoriteButton.SetOpenState(true);
			Action<RectTransform> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(base.RectTransform);
		}

		// Token: 0x0600F238 RID: 62008 RVA: 0x005DA1EC File Offset: 0x005D83EC
		public void method_2()
		{
			this.method_3(this.method_5("default"));
			this.ScavBackground.color = this.method_5("scav_normal");
			this.method_4(false);
			this._favoriteButton.SetOpenState(false);
			if (this.notesTaskDescriptionShort_0.transform.IsChildOf(base.transform))
			{
				this.notesTaskDescriptionShort_0.Close();
			}
		}

		// Token: 0x0600F239 RID: 62009 RVA: 0x005DA258 File Offset: 0x005D8458
		public void method_3(Color color)
		{
			foreach (Image image in this._backgroundImages)
			{
				image.color = color;
			}
		}

		// Token: 0x0600F23A RID: 62010 RVA: 0x005DA2AC File Offset: 0x005D84AC
		public void method_4(bool selected)
		{
			foreach (TextMeshProUGUI textMeshProUGUI in this._labels)
			{
				Color color = selected ? Color.black : (this.Boolean_0 ? this.dictionary_0[textMeshProUGUI] : (this.dictionary_0[textMeshProUGUI] * Mathf.Clamp01(this._notAvailableAlphaMultiplier)));
				textMeshProUGUI.color = color;
			}
		}

		// Token: 0x0600F23B RID: 62011 RVA: 0x005DA340 File Offset: 0x005D8540
		public Color method_5(string key)
		{
			Color result = this._colorMap[key];
			if (!this.Boolean_0)
			{
				result.a *= Mathf.Clamp01(this._notAvailableAlphaMultiplier);
			}
			return result;
		}

		// Token: 0x0600F23C RID: 62012 RVA: 0x005DA37C File Offset: 0x005D857C
		public void method_6()
		{
			GClass3996 gclass = this.questClass as GClass3996;
			if (gclass != null && gclass.NeedCountdown)
			{
				int num = gclass.ExpirationDate - EFTDateTimeClass.UtcNowUnixInt;
				if (num > 0)
				{
					this._timerLabel.text = new TimeSpan(0, 0, num).DailyQuestFormat();
					return;
				}
			}
			this.StopBehaviourTimer(ref this.ienumerator_0);
			this.method_7();
		}

		// Token: 0x0600F23D RID: 62013 RVA: 0x005DA3DC File Offset: 0x005D85DC
		public void method_7()
		{
			this._statusBackground.color = this.method_5("failed");
			this._statusLabel.text = "QuestStatusFail".Localized(null);
			this._statusLabel.color = this.method_5("failed_font");
			this._timerLabel.gameObject.SetActive(false);
		}

		// Token: 0x0600F23E RID: 62014 RVA: 0x0021AC83 File Offset: 0x00218E83
		public override void Close()
		{
			if (this.notesTaskDescriptionShort_0.transform.IsChildOf(base.transform))
			{
				this.notesTaskDescriptionShort_0.Close();
			}
			this._progressView.Close();
			base.Close();
		}

		// Token: 0x0600F240 RID: 62016 RVA: 0x0021ACD7 File Offset: 0x00218ED7
		[CompilerGenerated]
		public void method_8(bool arg)
		{
			if (arg)
			{
				this.method_1();
				return;
			}
			this.method_2();
		}

		// Token: 0x0400B8D8 RID: 47320
		[CompilerGenerated]
		private Action<RectTransform> action_0;

		// Token: 0x0400B8D9 RID: 47321
		private const string string_0 = "default";

		// Token: 0x0400B8DA RID: 47322
		[SerializeField]
		private QuestProgressView _progressView;

		// Token: 0x0400B8DB RID: 47323
		[SerializeField]
		private List<Image> _backgroundImages;

		// Token: 0x0400B8DC RID: 47324
		[SerializeField]
		private List<TextMeshProUGUI> _labels;

		// Token: 0x0400B8DD RID: 47325
		[SerializeField]
		private Image _statusBackground;

		// Token: 0x0400B8DE RID: 47326
		[SerializeField]
		private Image _traderAvatar;

		// Token: 0x0400B8DF RID: 47327
		[SerializeField]
		private Image _typeIcon;

		// Token: 0x0400B8E0 RID: 47328
		[SerializeField]
		private TextMeshProUGUI _taskLabel;

		// Token: 0x0400B8E1 RID: 47329
		[SerializeField]
		private TextMeshProUGUI _statusLabel;

		// Token: 0x0400B8E2 RID: 47330
		[SerializeField]
		private TextMeshProUGUI _locationLabel;

		// Token: 0x0400B8E3 RID: 47331
		[SerializeField]
		private TextMeshProUGUI _timerLabel;

		// Token: 0x0400B8E4 RID: 47332
		[SerializeField]
		private ColorMap _colorMap;

		// Token: 0x0400B8E5 RID: 47333
		[SerializeField]
		private float _notAvailableAlphaMultiplier = 0.5f;

		// Token: 0x0400B8E6 RID: 47334
		[SerializeField]
		private GameObject[] _dailyQuestObjects;

		// Token: 0x0400B8E7 RID: 47335
		[SerializeField]
		private Image ScavBackground;

		// Token: 0x0400B8E8 RID: 47336
		[SerializeField]
		private NotesTaskFavoriteButton _favoriteButton;

		// Token: 0x0400B8E9 RID: 47337
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400B8EA RID: 47338
		private readonly Dictionary<TextMeshProUGUI, Color> dictionary_0 = new Dictionary<TextMeshProUGUI, Color>();

		// Token: 0x0400B8EB RID: 47339
		private NotesTaskDescriptionShort notesTaskDescriptionShort_0;

		// Token: 0x0400B8EC RID: 47340
		private QuestClass questClass;

		// Token: 0x0400B8ED RID: 47341
		private ISession iSession;

		// Token: 0x0400B8EE RID: 47342
		private InventoryController inventoryController_0;

		// Token: 0x0400B8EF RID: 47343
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400B8F0 RID: 47344
		private IEnumerator ienumerator_0;

		// Token: 0x0400B8F1 RID: 47345
		private bool bool_1;
	}
}
