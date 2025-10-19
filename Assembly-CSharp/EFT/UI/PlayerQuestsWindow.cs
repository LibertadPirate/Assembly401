using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F6D RID: 8045
	public class PlayerQuestsWindow : Window<GClass3834>
	{
		// Token: 0x0600F80B RID: 63499 RVA: 0x005EF234 File Offset: 0x005ED434
		public override void Awake()
		{
			this._defaultQuestsToggleSpawner.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_2));
			this._dailyQuestsToggleSpawner.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_3));
			base.Awake();
		}

		// Token: 0x0600F80C RID: 63500 RVA: 0x0021F55C File Offset: 0x0021D75C
		public GClass3834 Show(InventoryController inventoryController, ISession session, AbstractQuestControllerClass questController)
		{
			GClass3834 result = base.Show();
			this.func_0 = new Func<QuestClass, bool>(TasksScreen.IsRegularQuest);
			this._tasksPanel.Show(inventoryController, questController, session, this.func_0);
			return result;
		}

		// Token: 0x0600F80D RID: 63501 RVA: 0x0021F58A File Offset: 0x0021D78A
		public override void Close()
		{
			this._tasksPanel.Close();
			base.Close();
		}

		// Token: 0x0600F80F RID: 63503 RVA: 0x005EF28C File Offset: 0x005ED48C
		[CompilerGenerated]
		public void method_2(bool arg)
		{
			if (!arg)
			{
				return;
			}
			if (this.func_0 == new Func<QuestClass, bool>(TasksScreen.IsRegularQuest))
			{
				return;
			}
			this.func_0 = new Func<QuestClass, bool>(TasksScreen.IsRegularQuest);
			this._tasksPanel.ShowQuests(this.func_0);
		}

		// Token: 0x0600F810 RID: 63504 RVA: 0x005EF2DC File Offset: 0x005ED4DC
		[CompilerGenerated]
		public void method_3(bool arg)
		{
			if (!arg)
			{
				return;
			}
			if (this.func_0 == new Func<QuestClass, bool>(TasksScreen.IsDailyQuest))
			{
				return;
			}
			this.func_0 = new Func<QuestClass, bool>(TasksScreen.IsDailyQuest);
			this._tasksPanel.ShowQuests(this.func_0);
		}

		// Token: 0x0400BE18 RID: 48664
		[SerializeField]
		private UIAnimatedToggleSpawner _defaultQuestsToggleSpawner;

		// Token: 0x0400BE19 RID: 48665
		[SerializeField]
		private UIAnimatedToggleSpawner _dailyQuestsToggleSpawner;

		// Token: 0x0400BE1A RID: 48666
		[SerializeField]
		private TasksPanel _tasksPanel;

		// Token: 0x0400BE1B RID: 48667
		private Func<QuestClass, bool> func_0;
	}
}
