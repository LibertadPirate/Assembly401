using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Console.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D5C RID: 7516
	public class ConsoleAutoCompletePanel : MonoBehaviour
	{
		// Token: 0x140003B8 RID: 952
		// (add) Token: 0x0600E5FE RID: 58878 RVA: 0x005AAF3C File Offset: 0x005A913C
		// (remove) Token: 0x0600E5FF RID: 58879 RVA: 0x005AAF74 File Offset: 0x005A9174
		public event Action<AutoCompleteItem> OnSelect
		{
			[CompilerGenerated]
			add
			{
				Action<AutoCompleteItem> action = this.action_0;
				Action<AutoCompleteItem> action2;
				do
				{
					action2 = action;
					Action<AutoCompleteItem> value2 = (Action<AutoCompleteItem>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AutoCompleteItem>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AutoCompleteItem> action = this.action_0;
				Action<AutoCompleteItem> action2;
				do
				{
					action2 = action;
					Action<AutoCompleteItem> value2 = (Action<AutoCompleteItem>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AutoCompleteItem>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600E600 RID: 58880 RVA: 0x00210FC3 File Offset: 0x0020F1C3
		public void Awake()
		{
			this._prefabItem.gameObject.SetActive(false);
			this._documentationContainer.gameObject.SetActive(false);
			this.list_0 = new List<ValueTuple<AutoCompleteItem, ConsoleAutoCompleteItem>>();
		}

		// Token: 0x0600E601 RID: 58881 RVA: 0x005AAFAC File Offset: 0x005A91AC
		public void UpdateList(AutoCompleteItem[] items)
		{
			foreach (object obj in this._container.transform)
			{
				Transform transform = (Transform)obj;
				if (!(transform.gameObject == this._prefabItem.gameObject))
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
			this.list_0.Clear();
			this.int_1 = 0;
			int num = 0;
			while (num < items.Length && num < 30)
			{
				ConsoleAutoCompleteItem consoleAutoCompleteItem = UnityEngine.Object.Instantiate<ConsoleAutoCompleteItem>(this._prefabItem, this._container.transform, false);
				consoleAutoCompleteItem.gameObject.SetActive(true);
				consoleAutoCompleteItem.IsSelected = false;
				consoleAutoCompleteItem.Setup(items[num]);
				this.list_0.Add(new ValueTuple<AutoCompleteItem, ConsoleAutoCompleteItem>(items[num], consoleAutoCompleteItem));
				num++;
			}
			this.method_0();
		}

		// Token: 0x0600E602 RID: 58882 RVA: 0x005AB0A8 File Offset: 0x005A92A8
		public void LateUpdate()
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				if (this.int_1 > 0)
				{
					this.int_1--;
				}
				this.method_0();
				return;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				if (this.int_1 < this.list_0.Count - 1)
				{
					this.int_1++;
				}
				this.method_0();
				return;
			}
			if (Input.GetKeyDown(KeyCode.Tab) && this.int_1 >= 0 && this.int_1 < this.list_0.Count)
			{
				Action<AutoCompleteItem> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this.list_0[this.int_1].Item1);
			}
		}

		// Token: 0x0600E603 RID: 58883 RVA: 0x005AB160 File Offset: 0x005A9360
		public void method_0()
		{
			if (this.list_0.Count == 0 && this._documentationContainer.activeSelf)
			{
				this._documentationContainer.SetActive(false);
			}
			else if (this.list_0.Count > 0 && !this._documentationContainer.activeSelf)
			{
				this._documentationContainer.SetActive(true);
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.list_0[i].Item2.IsSelected = (this.int_1 == i);
				if (this.list_0[i].Item2.IsSelected)
				{
					this._documentation.text = this.list_0[i].Item1.Description;
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this._documentationContainer.RectTransform());
		}

		// Token: 0x0400AE24 RID: 44580
		private const int int_0 = 30;

		// Token: 0x0400AE25 RID: 44581
		[SerializeField]
		private GameObject _container;

		// Token: 0x0400AE26 RID: 44582
		[SerializeField]
		private ConsoleAutoCompleteItem _prefabItem;

		// Token: 0x0400AE27 RID: 44583
		[SerializeField]
		private GameObject _documentationContainer;

		// Token: 0x0400AE28 RID: 44584
		[SerializeField]
		private TMP_Text _documentation;

		// Token: 0x0400AE29 RID: 44585
		[CompilerGenerated]
		private Action<AutoCompleteItem> action_0;

		// Token: 0x0400AE2A RID: 44586
		private int int_1;

		// Token: 0x0400AE2B RID: 44587
		private List<ValueTuple<AutoCompleteItem, ConsoleAutoCompleteItem>> list_0;
	}
}
