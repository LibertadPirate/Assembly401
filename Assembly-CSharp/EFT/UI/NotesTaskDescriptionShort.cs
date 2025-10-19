using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB6 RID: 7862
	public class NotesTaskDescriptionShort : UIElement
	{
		// Token: 0x0600F244 RID: 62020 RVA: 0x005DA8F8 File Offset: 0x005D8AF8
		public void Show<TConditional, TController>(TConditional conditional, InventoryController inventoryController, TController conditionalController, IBackEndSession session) where TConditional : AbstractQuestClass<TConditional> where TController : GClass3999<TConditional>
		{
			NotesTaskDescriptionShort.Class3037<TConditional, TController> @class = new NotesTaskDescriptionShort.Class3037<TConditional, TController>();
			@class.notesTaskDescriptionShort_0 = this;
			@class.conditional = conditional;
			this.inventoryController_0 = inventoryController;
			base.ShowGameObject();
			this.method_0<TConditional>(@class.conditional, conditionalController, session);
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600F245 RID: 62021 RVA: 0x005DA954 File Offset: 0x005D8B54
		public void method_0<T>(T conditional, GClass3999<T> conditionalController, GInterface221 session) where T : AbstractQuestClass<T>
		{
			this._description.text = conditional.Description;
			if (conditional.Sprite == null)
			{
				this._image.enabled = false;
				this._loader.SetActive(true);
				CancellationToken cancellationToken = this.UI.CancellationToken;
				this.method_1<T>(conditional, session, cancellationToken).HandleExceptions();
			}
			else
			{
				this._loader.SetActive(false);
				this._image.sprite = conditional.Sprite;
			}
			this._objectivesView.Show<T>(conditionalController, this.inventoryController_0, conditional.Conditions[EQuestStatus.AvailableForFinish], conditional);
			if (!conditional.Rewards.IsNullOrEmpty<KeyValuePair<EQuestStatus, IReadOnlyList<QuestRewardDataClass>>>())
			{
				this.method_3<T>(conditional, this.method_2<T>(conditional, EQuestStatus.Started));
				this.method_4<T>(conditional, this.method_2<T>(conditional, EQuestStatus.Success));
			}
		}

		// Token: 0x0600F246 RID: 62022 RVA: 0x005DAA3C File Offset: 0x005D8C3C
		public Task method_1<T>(T conditional, GInterface221 session, CancellationToken cancellationToken) where T : AbstractQuestClass<T>
		{
			NotesTaskDescriptionShort.Struct1119<T> @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.notesTaskDescriptionShort_0 = this;
			@struct.conditional = conditional;
			@struct.session = session;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NotesTaskDescriptionShort.Struct1119<T>>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F247 RID: 62023 RVA: 0x005DAA98 File Offset: 0x005D8C98
		public bool method_2<T>(T conditional, EQuestStatus status) where T : AbstractQuestClass<T>
		{
			return !conditional.Rewards.IsNullOrEmpty<KeyValuePair<EQuestStatus, IReadOnlyList<QuestRewardDataClass>>>() && conditional.Rewards.ContainsKey(status) && conditional.Rewards[status].Count > 0;
		}

		// Token: 0x0600F248 RID: 62024 RVA: 0x005DAAE8 File Offset: 0x005D8CE8
		public void method_3<T>(T conditional, bool show) where T : AbstractQuestClass<T>
		{
			this._initialsContainer.DestroyAllChildren(true);
			this._initialsContainer.gameObject.SetActive(show);
			if (!show)
			{
				return;
			}
			this._initialsContainer.InstantiatePrefab(this._rewardListPrefab).Init("QuestInitialsEquipment".Localized(null), conditional.Rewards[EQuestStatus.Started], conditional.QuestStatus >= EQuestStatus.Started, null);
		}

		// Token: 0x0600F249 RID: 62025 RVA: 0x005DAB5C File Offset: 0x005D8D5C
		public void method_4<T>(T conditional, bool show) where T : AbstractQuestClass<T>
		{
			this._rewardsContainer.DestroyAllChildren(true);
			this._rewardsContainer.gameObject.SetActive(show);
			if (!show)
			{
				return;
			}
			this._rewardsContainer.InstantiatePrefab(this._rewardListPrefab).Init("QuestRewardsTitle".Localized(null), conditional.Rewards[EQuestStatus.Success], conditional.QuestStatus == EQuestStatus.AvailableForFinish || conditional.QuestStatus == EQuestStatus.Success, null);
			IReadOnlyList<QuestRewardDataClass> readOnlyList = conditional.Rewards[EQuestStatus.Fail];
			if (readOnlyList.Count <= 0)
			{
				return;
			}
			this._rewardsContainer.InstantiatePrefab(this._rewardListPrefab).Init("<color=red>" + "Penalties".Localized(null) + "</color>", readOnlyList, conditional.QuestStatus == EQuestStatus.AvailableForFinish || conditional.QuestStatus == EQuestStatus.Success, null);
		}

		// Token: 0x0600F24A RID: 62026 RVA: 0x0021ACE9 File Offset: 0x00218EE9
		public override void Close()
		{
			this._objectivesView.CloseView();
			base.Close();
		}

		// Token: 0x0400B902 RID: 47362
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400B903 RID: 47363
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B904 RID: 47364
		[SerializeField]
		private Image _image;

		// Token: 0x0400B905 RID: 47365
		[SerializeField]
		private GInterface487 _objectivesView;

		// Token: 0x0400B906 RID: 47366
		[SerializeField]
		private GameObject _initialsContainer;

		// Token: 0x0400B907 RID: 47367
		[SerializeField]
		private GameObject _rewardsContainer;

		// Token: 0x0400B908 RID: 47368
		[SerializeField]
		private GameObject _rewardListPrefab;

		// Token: 0x0400B909 RID: 47369
		private InventoryController inventoryController_0;

		// Token: 0x020035A9 RID: 13737
		[CompilerGenerated]
		public class Class3037<T, U> where T : AbstractQuestClass<T> where U : GClass3999<T>
		{
			// Token: 0x06014F4D RID: 85837 RVA: 0x0025B8DE File Offset: 0x00259ADE
			public void method_0()
			{
				this.notesTaskDescriptionShort_0.method_3<T>(this.conditional, false);
				this.notesTaskDescriptionShort_0.method_4<T>(this.conditional, false);
			}

			// Token: 0x04011AB2 RID: 72370
			public NotesTaskDescriptionShort notesTaskDescriptionShort_0;

			// Token: 0x04011AB3 RID: 72371
			public T conditional;
		}
	}
}
