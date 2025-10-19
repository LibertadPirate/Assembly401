using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D70 RID: 7536
	public class TextGameStatsPanel : UIElement
	{
		// Token: 0x0600E690 RID: 59024 RVA: 0x005ACFE4 File Offset: 0x005AB1E4
		public void Show(GClass3619 dialogController)
		{
			this.gclass3619_0 = dialogController;
			base.ShowGameObject();
			this._groupTemplate.HideGameObject();
			this.gclass3619_0.OnDialogChanged += this.method_0;
			this.UI.AddDisposable(new Action(this.method_6));
			TextGameStatsPanel.smethod_0();
			this.method_2();
		}

		// Token: 0x0600E691 RID: 59025 RVA: 0x002117A2 File Offset: 0x0020F9A2
		public void method_0(GClass3620 dialog)
		{
			if (dialog != null && base.gameObject.activeInHierarchy)
			{
				if (this.method_1())
				{
					this.method_2();
				}
				return;
			}
		}

		// Token: 0x0600E692 RID: 59026 RVA: 0x005AD044 File Offset: 0x005AB244
		public bool method_1()
		{
			this.dictionary_1.Clear();
			int num = 0;
			foreach (StatGroup statGroup in TextGameStatsPanel.textGameStatsData_0.statGroups)
			{
				foreach (StatVariable statVariable in statGroup.variables)
				{
					int variableValue = this.gclass3619_0.GetVariableValue(statVariable.Id);
					if (statVariable.ShowIfZeroValue || variableValue != 0)
					{
						num++;
						this.dictionary_1[statVariable.Id] = variableValue;
					}
				}
			}
			if (num != this.dictionary_0.Count)
			{
				return true;
			}
			foreach (KeyValuePair<MongoID, int> keyValuePair in this.dictionary_1)
			{
				MongoID mongoID;
				int num2;
				keyValuePair.Deconstruct(out mongoID, out num2);
				MongoID key = mongoID;
				int num3 = num2;
				int num4;
				if (this.dictionary_0.TryGetValue(key, out num4))
				{
					if (num4 == num3)
					{
						continue;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600E693 RID: 59027 RVA: 0x002117C3 File Offset: 0x0020F9C3
		public static void smethod_0()
		{
			if (TextGameStatsPanel.textGameStatsData_0 != null)
			{
				return;
			}
			TextGameStatsPanel.textGameStatsData_0 = GClass3743.GetMockData();
		}

		// Token: 0x0600E694 RID: 59028 RVA: 0x002117D7 File Offset: 0x0020F9D7
		public void method_2()
		{
			this.method_3();
			this.method_4();
		}

		// Token: 0x0600E695 RID: 59029 RVA: 0x005AD198 File Offset: 0x005AB398
		public void method_3()
		{
			foreach (TextGameStatsGroupElement textGameStatsGroupElement in this.list_0)
			{
				if (!(textGameStatsGroupElement == null))
				{
					textGameStatsGroupElement.Close();
					this.queue_0.Enqueue(textGameStatsGroupElement);
				}
			}
			this.list_0.Clear();
		}

		// Token: 0x0600E696 RID: 59030 RVA: 0x005AD20C File Offset: 0x005AB40C
		public void method_4()
		{
			if (TextGameStatsPanel.textGameStatsData_0 == null)
			{
				return;
			}
			this.dictionary_0.Clear();
			foreach (StatGroup statGroup in TextGameStatsData.GetInitialData(TextGameStatsPanel.textGameStatsData_0, this.gclass3619_0).statGroups)
			{
				TextGameStatsGroupElement textGameStatsGroupElement = this.method_5(statGroup);
				if (textGameStatsGroupElement != null)
				{
					this.list_0.Add(textGameStatsGroupElement);
					foreach (StatVariable statVariable in statGroup.variables)
					{
						int variableValue = this.gclass3619_0.GetVariableValue(statVariable.Id);
						this.dictionary_0[statVariable.Id] = variableValue;
					}
				}
			}
		}

		// Token: 0x0600E697 RID: 59031 RVA: 0x005AD300 File Offset: 0x005AB500
		public TextGameStatsGroupElement method_5(StatGroup group)
		{
			if (!(this._groupTemplate == null) && !(this._groupsContainer == null))
			{
				TextGameStatsGroupElement textGameStatsGroupElement = (this.queue_0.Count > 0) ? this.queue_0.Dequeue() : UnityEngine.Object.Instantiate<TextGameStatsGroupElement>(this._groupTemplate, this._groupsContainer);
				if (textGameStatsGroupElement != null)
				{
					textGameStatsGroupElement.transform.SetAsLastSibling();
					textGameStatsGroupElement.SetupGroup(group, this.gclass3619_0);
				}
				return textGameStatsGroupElement;
			}
			return null;
		}

		// Token: 0x0600E699 RID: 59033 RVA: 0x00211819 File Offset: 0x0020FA19
		[CompilerGenerated]
		public void method_6()
		{
			this.gclass3619_0.OnDialogChanged -= this.method_0;
		}

		// Token: 0x0400AE96 RID: 44694
		[SerializeField]
		private Transform _groupsContainer;

		// Token: 0x0400AE97 RID: 44695
		[SerializeField]
		private TextGameStatsGroupElement _groupTemplate;

		// Token: 0x0400AE98 RID: 44696
		private static TextGameStatsData textGameStatsData_0;

		// Token: 0x0400AE99 RID: 44697
		private List<TextGameStatsGroupElement> list_0 = new List<TextGameStatsGroupElement>();

		// Token: 0x0400AE9A RID: 44698
		private Queue<TextGameStatsGroupElement> queue_0 = new Queue<TextGameStatsGroupElement>();

		// Token: 0x0400AE9B RID: 44699
		private GClass3619 gclass3619_0;

		// Token: 0x0400AE9C RID: 44700
		private readonly Dictionary<MongoID, int> dictionary_0 = new Dictionary<MongoID, int>();

		// Token: 0x0400AE9D RID: 44701
		private Dictionary<MongoID, int> dictionary_1 = new Dictionary<MongoID, int>();
	}
}
