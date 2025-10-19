using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D52 RID: 7506
	[UsedImplicitly]
	public class DialogPlayerView : UIElement, GInterface460, GInterface461
	{
		// Token: 0x0600E5B8 RID: 58808 RVA: 0x005AA340 File Offset: 0x005A8540
		public void Show(GClass3665 dialog)
		{
			this.UI.Dispose();
			if (dialog == null)
			{
				return;
			}
			this.gclass3665_0 = dialog;
			this._closeButton.gameObject.SetActive(true);
			this.UI.SubscribeEvent(this._closeButton.onClick, new UnityAction(this.Close));
			this.UI.SubscribeEvent(this._resetTagsButton.onClick, new UnityAction(this.method_1));
			this.UI.SubscribeEvent(this._fromStartButton.onClick, new UnityAction(this.method_2));
			this.UI.AddDisposable(new Action(this.method_4));
			this.UI.AddDisposable(new Action(this.dictionary_0.Clear));
			this.method_0();
			base.ShowGameObject();
		}

		// Token: 0x0600E5B9 RID: 58809 RVA: 0x005AA41C File Offset: 0x005A861C
		public void method_0()
		{
			this.method_4();
			using (IEnumerator<GClass3666> enumerator = this.gclass3665_0.Lines.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DialogPlayerView.Class2738 @class = new DialogPlayerView.Class2738();
					@class.dialogPlayerView_0 = this;
					@class.line = enumerator.Current;
					try
					{
						if (!@class.line.Trigger.Test(this))
						{
							continue;
						}
					}
					catch (Exception arg)
					{
						Debug.LogError(string.Format("Error while testing line {0}: {1}", @class.line.Id, arg));
						continue;
					}
					DialogPlayerLineView dialogPlayerLineView = UnityEngine.Object.Instantiate<DialogPlayerLineView>(this._lineTemplate, this._linesContainer, false);
					dialogPlayerLineView.Show(@class.line);
					dialogPlayerLineView.AddDisposable(dialogPlayerLineView.OnClick.Subscribe(new Action(@class.method_0)));
					this.dictionary_1[@class.line] = dialogPlayerLineView;
				}
			}
		}

		// Token: 0x0600E5BA RID: 58810 RVA: 0x00210C81 File Offset: 0x0020EE81
		public void method_1()
		{
			this.dictionary_0.Clear();
			this.method_0();
		}

		// Token: 0x0600E5BB RID: 58811 RVA: 0x00210C94 File Offset: 0x0020EE94
		public void method_2()
		{
			this.dictionary_0[this.gclass3665_0.Id] = 0;
			this.method_0();
		}

		// Token: 0x0600E5BC RID: 58812 RVA: 0x005AA51C File Offset: 0x005A871C
		public void method_3(GClass3666 line)
		{
			foreach (GClass3647 gclass in line.Actions.OfType<GClass3647>())
			{
				this.method_5(gclass.Variable);
			}
			this.method_0();
		}

		// Token: 0x0600E5BD RID: 58813 RVA: 0x005AA57C File Offset: 0x005A877C
		public void method_4()
		{
			foreach (DialogPlayerLineView dialogPlayerLineView in this.dictionary_1.Values)
			{
				dialogPlayerLineView.Close();
				UnityEngine.Object.Destroy(dialogPlayerLineView.gameObject);
			}
			this.dictionary_1.Clear();
		}

		// Token: 0x170027B2 RID: 10162
		// (get) Token: 0x0600E5BE RID: 58814 RVA: 0x00210CB3 File Offset: 0x0020EEB3
		public Profile Profile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B3 RID: 10163
		// (get) Token: 0x0600E5BF RID: 58815 RVA: 0x00210CB6 File Offset: 0x0020EEB6
		public Dictionary<MongoID, Profile.TraderInfo> TradersInfo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B4 RID: 10164
		// (get) Token: 0x0600E5C0 RID: 58816 RVA: 0x00210CB9 File Offset: 0x0020EEB9
		public IReadOnlyDictionary<MongoID, TaskConditionCounterClass> TaskConditionCounters
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B5 RID: 10165
		// (get) Token: 0x0600E5C1 RID: 58817 RVA: 0x00210CBC File Offset: 0x0020EEBC
		public List<QuestDataClass> QuestsData
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B6 RID: 10166
		// (get) Token: 0x0600E5C2 RID: 58818 RVA: 0x00210CBF File Offset: 0x0020EEBF
		public Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData
		{
			get
			{
				return new Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData>();
			}
		}

		// Token: 0x170027B7 RID: 10167
		// (get) Token: 0x0600E5C3 RID: 58819 RVA: 0x00210CC6 File Offset: 0x0020EEC6
		public AbstractQuestControllerClass AbstractQuestControllerClass
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B8 RID: 10168
		// (get) Token: 0x0600E5C4 RID: 58820 RVA: 0x00210CC9 File Offset: 0x0020EEC9
		public InventoryController InventoryController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027B9 RID: 10169
		// (get) Token: 0x0600E5C5 RID: 58821 RVA: 0x00210CCC File Offset: 0x0020EECC
		public Profile.TraderInfo Trader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170027BA RID: 10170
		// (get) Token: 0x0600E5C6 RID: 58822 RVA: 0x00210CCF File Offset: 0x0020EECF
		public string SelectedQuestId
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170027BB RID: 10171
		// (get) Token: 0x0600E5C7 RID: 58823 RVA: 0x00210CD6 File Offset: 0x0020EED6
		public ETraderServiceType SelectedServiceType
		{
			get
			{
				return ETraderServiceType.None;
			}
		}

		// Token: 0x170027BC RID: 10172
		// (get) Token: 0x0600E5C8 RID: 58824 RVA: 0x00210CD9 File Offset: 0x0020EED9
		public string SelectedSubServiceId
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600E5C9 RID: 58825 RVA: 0x00210CE0 File Offset: 0x0020EEE0
		public void StartDialog(MongoID traderId, MongoID? entryDialogId = null, GInterface462 animationController = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E5CA RID: 58826 RVA: 0x00210CE7 File Offset: 0x0020EEE7
		public int GetVariableValue(MongoID variableId)
		{
			return this.dictionary_0.GetValueOrDefault(variableId, 0);
		}

		// Token: 0x0600E5CB RID: 58827 RVA: 0x00210CF6 File Offset: 0x0020EEF6
		public void method_5(GClass3647.GClass3650 saveData)
		{
			this.dictionary_0[saveData.VariableId] = saveData.Value;
		}

		// Token: 0x0600E5CC RID: 58828 RVA: 0x00210D0F File Offset: 0x0020EF0F
		public void SetVariableValue(GClass3647.GClass3650 saveData)
		{
			this.method_5(saveData);
		}

		// Token: 0x0600E5CD RID: 58829 RVA: 0x005AA5E8 File Offset: 0x005A87E8
		public int GetRandomValue(GClass3664 condition)
		{
			int num;
			if (this.dictionary_2.TryGetValue(condition.VariableName, out num))
			{
				return num;
			}
			num = UnityEngine.Random.Range(0, (int)(condition.MaxValue + 1U));
			this.dictionary_2[condition.VariableName] = num;
			return num;
		}

		// Token: 0x0400ADE7 RID: 44519
		[SerializeField]
		[UsedImplicitly]
		private RectTransform _linesContainer;

		// Token: 0x0400ADE8 RID: 44520
		[SerializeField]
		[UsedImplicitly]
		private DialogPlayerLineView _lineTemplate;

		// Token: 0x0400ADE9 RID: 44521
		[SerializeField]
		[UsedImplicitly]
		private Button _closeButton;

		// Token: 0x0400ADEA RID: 44522
		[SerializeField]
		[UsedImplicitly]
		private Button _resetTagsButton;

		// Token: 0x0400ADEB RID: 44523
		[SerializeField]
		[UsedImplicitly]
		private Button _fromStartButton;

		// Token: 0x0400ADEC RID: 44524
		private GClass3665 gclass3665_0;

		// Token: 0x0400ADED RID: 44525
		private readonly Dictionary<MongoID, int> dictionary_0 = new Dictionary<MongoID, int>();

		// Token: 0x0400ADEE RID: 44526
		private readonly Dictionary<GClass3666, DialogPlayerLineView> dictionary_1 = new Dictionary<GClass3666, DialogPlayerLineView>();

		// Token: 0x0400ADEF RID: 44527
		private readonly Dictionary<MongoID, int> dictionary_2 = new Dictionary<MongoID, int>();

		// Token: 0x020033A8 RID: 13224
		[CompilerGenerated]
		public class Class2738
		{
			// Token: 0x06014902 RID: 84226 RVA: 0x0025737A File Offset: 0x0025557A
			public void method_0()
			{
				this.dialogPlayerView_0.method_3(this.line);
			}

			// Token: 0x04011392 RID: 70546
			public GClass3666 line;

			// Token: 0x04011393 RID: 70547
			public DialogPlayerView dialogPlayerView_0;
		}
	}
}
