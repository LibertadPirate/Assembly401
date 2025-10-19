using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB5 RID: 7861
	public class NotesTaskDescription : UIElement
	{
		// Token: 0x0600F241 RID: 62017 RVA: 0x005DA43C File Offset: 0x005D863C
		public void Show(QuestClass quest, GInterface221 session)
		{
			base.ShowGameObject();
			this._title.text = quest.Template.Name;
			this._location.text = (quest.Template.LocationId + " Name").Localized(null);
			this._description.text = quest.Template.Description;
			this._scavIdentification.gameObject.SetActive(quest.Template.PlayerGroup.IsScav());
			this._dailyBackground.SetActive(quest is GClass3996);
			this._titleBack.color = this._titleBackColors[quest.QuestStatus];
			this._status.text = ("QuestStatus" + quest.QuestStatus.ToString()).Localized(null);
			this._status.color = this._textColors["Status" + quest.QuestStatus.ToString()];
			this._type.text = ("QuestType" + quest.QuestTypeName).Localized(null);
			this._typeIcon.sprite = EFTHardSettings.Instance.StaticIcons.QuestIconTypeSprites[quest.IconType];
			this._lockedIcon.gameObject.SetActive(quest.QuestStatus == EQuestStatus.Locked);
			bool flag;
			if (quest.QuestStatus != EQuestStatus.AvailableForStart)
			{
				if (quest.QuestStatus != EQuestStatus.FailRestartable)
				{
					flag = false;
					goto IL_18F;
				}
			}
			flag = (quest.FailTime > 0);
			IL_18F:
			bool active = flag;
			this._timeIcon.gameObject.SetActive(active);
			this._timeLimitedText.gameObject.SetActive(active);
			if (quest.Sprite == null)
			{
				this._questImage.enabled = false;
				this._loader.SetActive(true);
				this.method_0(quest, session).HandleExceptions();
				return;
			}
			this._loader.SetActive(false);
			this._questImage.sprite = quest.Sprite;
		}

		// Token: 0x0600F242 RID: 62018 RVA: 0x005DA64C File Offset: 0x005D884C
		public Task method_0(QuestClass quest, GInterface221 session)
		{
			NotesTaskDescription.Struct1118 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.notesTaskDescription_0 = this;
			@struct.quest = quest;
			@struct.session = session;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NotesTaskDescription.Struct1118>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B8F2 RID: 47346
		[SerializeField]
		private TMP_Text _title;

		// Token: 0x0400B8F3 RID: 47347
		[SerializeField]
		private TMP_Text _location;

		// Token: 0x0400B8F4 RID: 47348
		[SerializeField]
		private TMP_Text _scavIdentification;

		// Token: 0x0400B8F5 RID: 47349
		[SerializeField]
		private TMP_Text _description;

		// Token: 0x0400B8F6 RID: 47350
		[SerializeField]
		private Image _titleBack;

		// Token: 0x0400B8F7 RID: 47351
		[SerializeField]
		private TMP_Text _status;

		// Token: 0x0400B8F8 RID: 47352
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B8F9 RID: 47353
		[SerializeField]
		private Image _questImage;

		// Token: 0x0400B8FA RID: 47354
		[SerializeField]
		private Image _typeIcon;

		// Token: 0x0400B8FB RID: 47355
		[SerializeField]
		private TMP_Text _type;

		// Token: 0x0400B8FC RID: 47356
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400B8FD RID: 47357
		[SerializeField]
		private GameObject _timeIcon;

		// Token: 0x0400B8FE RID: 47358
		[SerializeField]
		private TMP_Text _timeLimitedText;

		// Token: 0x0400B8FF RID: 47359
		[SerializeField]
		private GameObject _dailyBackground;

		// Token: 0x0400B900 RID: 47360
		[SerializeField]
		private ColorMap _titleBackColors = new ColorMap(new ColorMap.Data[]
		{
			new ColorMap.Data("Locked", new Color32(155, 43, 43, 60)),
			new ColorMap.Data("Success", new Color32(84, 88, 91, 60)),
			new ColorMap.Data("AvailableForFinish", new Color32(85, 156, 195, 60)),
			new ColorMap.Data("Started", new Color32(133, 91, 36, 60)),
			new ColorMap.Data("AvailableForStart", new Color32(84, 88, 91, 60))
		});

		// Token: 0x0400B901 RID: 47361
		[SerializeField]
		private ColorMap _textColors = new ColorMap(new ColorMap.Data[]
		{
			new ColorMap.Data("Title", new Color32(197, 195, 178, byte.MaxValue)),
			new ColorMap.Data("Timer", new Color32(182, 193, 199, byte.MaxValue)),
			new ColorMap.Data("Selected", new Color32(0, 0, 0, byte.MaxValue)),
			new ColorMap.Data("StatusStarted", new Color32(231, 141, 25, byte.MaxValue)),
			new ColorMap.Data("StatusAvailableForFinish", new Color32(117, 185, 222, byte.MaxValue)),
			new ColorMap.Data("StatusSuccess", new Color32(89, 89, 89, byte.MaxValue)),
			new ColorMap.Data("IsNew", new Color32(125, 203, 50, byte.MaxValue)),
			new ColorMap.Data("StatusFail", new Color32(89, 89, 89, byte.MaxValue)),
			new ColorMap.Data("StatusLocked", new Color32(217, 0, 0, byte.MaxValue)),
			new ColorMap.Data("StatusAvailableForStart", new Color32(117, 185, 222, byte.MaxValue))
		});
	}
}
