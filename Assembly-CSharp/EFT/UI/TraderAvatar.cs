using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F16 RID: 7958
	public class TraderAvatar : UIElement
	{
		// Token: 0x1700292E RID: 10542
		// (get) Token: 0x0600F4EE RID: 62702 RVA: 0x0021CE1C File Offset: 0x0021B01C
		public QuestBookClass QuestBookClass
		{
			get
			{
				return this.abstractQuestControllerClass.Quests;
			}
		}

		// Token: 0x0600F4EF RID: 62703 RVA: 0x005E621C File Offset: 0x005E441C
		public void Show(Profile.TraderInfo trader, AbstractQuestControllerClass questController)
		{
			base.ShowGameObject();
			this.traderInfo_0 = trader;
			this.abstractQuestControllerClass = questController;
			this.method_0();
			this.abstractQuestControllerClass.OnConditionalStatusChanged += this.method_0;
			this.UI.AddDisposable(new Action(this.method_2));
			this.method_1().HandleExceptions();
		}

		// Token: 0x0600F4F0 RID: 62704 RVA: 0x005E627C File Offset: 0x005E447C
		public void method_0()
		{
			if (!(base.gameObject == null) && base.gameObject.activeSelf)
			{
				bool flag = this.QuestBookClass.GetQuestsCount(this.traderInfo_0.Id, EQuestStatus.AvailableForStart) > 0;
				bool flag2 = this.QuestBookClass.GetQuestsCount(this.traderInfo_0.Id, EQuestStatus.AvailableForFinish) > 0;
				bool available = this.traderInfo_0.Available;
				this._availableToStartQuestsIcon.SetActive(available && flag);
				this._availableToFinishQuestsIcon.SetActive(available && flag2);
				return;
			}
		}

		// Token: 0x0600F4F1 RID: 62705 RVA: 0x005E6304 File Offset: 0x005E4504
		public Task method_1()
		{
			TraderAvatar.Struct1142 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.traderAvatar_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TraderAvatar.Struct1142>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F4F3 RID: 62707 RVA: 0x0021CE31 File Offset: 0x0021B031
		[CompilerGenerated]
		public void method_2()
		{
			this.abstractQuestControllerClass.OnConditionalStatusChanged -= this.method_0;
		}

		// Token: 0x0400BBC1 RID: 48065
		[SerializeField]
		private GameObject _availableToStartQuestsIcon;

		// Token: 0x0400BBC2 RID: 48066
		[SerializeField]
		private GameObject _availableToFinishQuestsIcon;

		// Token: 0x0400BBC3 RID: 48067
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400BBC4 RID: 48068
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400BBC5 RID: 48069
		private Profile.TraderInfo traderInfo_0;

		// Token: 0x0400BBC6 RID: 48070
		private AbstractQuestControllerClass abstractQuestControllerClass;
	}
}
