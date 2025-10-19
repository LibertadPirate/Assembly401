using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D74 RID: 7540
	public class GrenadeSelector : UIInputNode
	{
		// Token: 0x170027CD RID: 10189
		// (get) Token: 0x0600E6BA RID: 59066 RVA: 0x002119A2 File Offset: 0x0020FBA2
		public bool IsShown
		{
			get
			{
				return this.taskCompletionSource_0 != null;
			}
		}

		// Token: 0x170027CE RID: 10190
		// (get) Token: 0x0600E6BB RID: 59067 RVA: 0x002119AD File Offset: 0x0020FBAD
		// (set) Token: 0x0600E6BC RID: 59068 RVA: 0x002119B5 File Offset: 0x0020FBB5
		public int Int32_0
		{
			get
			{
				return this.int_0;
			}
			set
			{
				if (value == this.int_0)
				{
					return;
				}
				this.method_2(this.int_0, value);
				this.int_0 = value;
			}
		}

		// Token: 0x0600E6BD RID: 59069 RVA: 0x002119D5 File Offset: 0x0020FBD5
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x0600E6BE RID: 59070 RVA: 0x005ADA18 File Offset: 0x005ABC18
		public Task<ThrowWeapItemClass> ShowGrenades(ThrowWeapItemClass priorityGrenade, InventoryController inventoryController, Vector2 screenPosition, InsuranceCompanyClass insurance)
		{
			if (GrenadeSelector.ienumerable_0.IsNullOrEmpty<MongoID>())
			{
				this.method_0();
			}
			this.ShowGameObject(false);
			base.transform.position = screenPosition + this._arrowOffset;
			this.sortedDictionary_0.Clear();
			this.list_2.Clear();
			foreach (ThrowWeapItemClass throwWeapItemClass in inventoryController.GetThrowablePriorityGrenadesList())
			{
				ValueTuple<ThrowWeapItemClass, int> valueTuple;
				if (this.sortedDictionary_0.TryGetValue(throwWeapItemClass.TemplateId, out valueTuple))
				{
					this.sortedDictionary_0[throwWeapItemClass.TemplateId] = new ValueTuple<ThrowWeapItemClass, int>(valueTuple.Item1, valueTuple.Item2 + 1);
				}
				else
				{
					this.sortedDictionary_0.Add(throwWeapItemClass.TemplateId, new ValueTuple<ThrowWeapItemClass, int>(throwWeapItemClass, 1));
				}
			}
			foreach (KeyValuePair<MongoID, ValueTuple<ThrowWeapItemClass, int>> keyValuePair in this.sortedDictionary_0)
			{
				MongoID mongoID;
				ValueTuple<ThrowWeapItemClass, int> valueTuple2;
				keyValuePair.Deconstruct(out mongoID, out valueTuple2);
				ValueTuple<ThrowWeapItemClass, int> valueTuple3 = valueTuple2;
				FastAccessGrenadeGridItemView view = FastAccessGrenadeGridItemView.Create(valueTuple3.Item1, new GClass3450(), ItemRotation.Horizontal, inventoryController, inventoryController, null, null, null, insurance, valueTuple3.Item2);
				this.method_6(view);
			}
			this._cancelView.gameObject.SetActive(true);
			this._cancelView.transform.SetAsLastSibling();
			this.Int32_0 = 0;
			this.method_2(this.Int32_0, 0);
			this.method_1(null);
			this.taskCompletionSource_0 = new TaskCompletionSource<ThrowWeapItemClass>();
			return this.taskCompletionSource_0.Task;
		}

		// Token: 0x0600E6BF RID: 59071 RVA: 0x005ADBCC File Offset: 0x005ABDCC
		[CanBeNull]
		public ThrowWeapItemClass GetGrenade()
		{
			if (this.Int32_0 >= this.sortedDictionary_0.Count)
			{
				return null;
			}
			return this.sortedDictionary_0.ElementAt(this.Int32_0).Value.Item1;
		}

		// Token: 0x0600E6C0 RID: 59072 RVA: 0x005ADC0C File Offset: 0x005ABE0C
		public void method_0()
		{
			List<ThrowWeapTemplateClass> list = Singleton<ItemFactoryClass>.Instance.ItemTemplates.Values.OfType<ThrowWeapTemplateClass>().ToList<ThrowWeapTemplateClass>();
			list.Sort(new Comparison<ThrowWeapTemplateClass>(GrenadeSelector.Class2753.class2753_0.method_0));
			GrenadeSelector.ienumerable_0 = list.Select(new Func<ThrowWeapTemplateClass, MongoID>(GrenadeSelector.Class2753.class2753_0.method_1));
		}

		// Token: 0x0600E6C1 RID: 59073 RVA: 0x002119DD File Offset: 0x0020FBDD
		public void method_1(ThrowWeapItemClass result)
		{
			TaskCompletionSource<ThrowWeapItemClass> taskCompletionSource = this.taskCompletionSource_0;
			if (taskCompletionSource != null)
			{
				taskCompletionSource.SetResult(result);
			}
			this.taskCompletionSource_0 = null;
		}

		// Token: 0x0600E6C2 RID: 59074 RVA: 0x005ADC80 File Offset: 0x005ABE80
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.ScrollNext))
			{
				this.method_5();
				return InputNode.ETranslateResult.Block;
			}
			if (command.IsCommand(ECommand.ScrollPrevious))
			{
				this.method_4();
				return InputNode.ETranslateResult.Block;
			}
			EBoundItem eboundItem;
			if (GClass3744.SlotByConfirmCommandDictionary.TryGetValue(command, out eboundItem))
			{
				this.method_1(this.GetGrenade());
				this.Close();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600E6C3 RID: 59075 RVA: 0x002119F8 File Offset: 0x0020FBF8
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E6C4 RID: 59076 RVA: 0x002119FA File Offset: 0x0020FBFA
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600E6C5 RID: 59077 RVA: 0x002119FD File Offset: 0x0020FBFD
		public void method_2(int prevSelectionIndex, int currentSelectionIndex)
		{
			this.method_3(prevSelectionIndex, false);
			this.method_3(currentSelectionIndex, true);
		}

		// Token: 0x0600E6C6 RID: 59078 RVA: 0x005ADCD8 File Offset: 0x005ABED8
		public void method_3(int index, bool isSelected)
		{
			if (index < this.list_1.Count)
			{
				this.list_1[index].Highlight(isSelected);
				return;
			}
			if (index == this.list_1.Count)
			{
				this._cancelBackground.color = (isSelected ? this._selectedCancelColor : this._normalCancelColor);
			}
		}

		// Token: 0x0600E6C7 RID: 59079 RVA: 0x005ADD30 File Offset: 0x005ABF30
		public void method_4()
		{
			int num = this.list_1.Count + 1;
			this.Int32_0 = (this.Int32_0 + 1) % num;
		}

		// Token: 0x0600E6C8 RID: 59080 RVA: 0x005ADD5C File Offset: 0x005ABF5C
		public void method_5()
		{
			int num = this.list_1.Count + 1;
			this.Int32_0 = (this.Int32_0 - 1 + num) % num;
		}

		// Token: 0x0600E6C9 RID: 59081 RVA: 0x005ADD8C File Offset: 0x005ABF8C
		public void method_6(FastAccessGrenadeGridItemView view)
		{
			LayoutElement layoutElement = view.gameObject.AddComponent<LayoutElement>();
			Vector2 sizeDelta = ((RectTransform)view.transform).sizeDelta;
			layoutElement.preferredWidth = sizeDelta.x;
			layoutElement.preferredHeight = sizeDelta.y;
			view.transform.SetParent(base.transform, false);
			view.transform.localScale = Vector3.one;
			this.list_1.Add(view);
		}

		// Token: 0x0600E6CA RID: 59082 RVA: 0x00211A0F File Offset: 0x0020FC0F
		public void method_7(int index)
		{
			GridItemView gridItemView = this.list_1[index];
			gridItemView.transform.SetParent(null);
			UnityEngine.Object.Destroy(gridItemView.gameObject.GetComponent<LayoutElement>());
			gridItemView.Kill();
			this.list_1.RemoveAt(index);
		}

		// Token: 0x0600E6CB RID: 59083 RVA: 0x005ADDFC File Offset: 0x005ABFFC
		public override void Close()
		{
			this.method_3(this.list_1.Count, false);
			for (int i = this.list_1.Count - 1; i >= 0; i--)
			{
				this.method_3(i, false);
				this.method_7(i);
			}
			this._cancelView.gameObject.SetActive(false);
			base.Close();
			this.method_1(null);
		}

		// Token: 0x0400AEB2 RID: 44722
		[SerializeField]
		private LayoutElement _cancelView;

		// Token: 0x0400AEB3 RID: 44723
		[SerializeField]
		private Image _cancelBackground;

		// Token: 0x0400AEB4 RID: 44724
		[SerializeField]
		private Vector2 _arrowOffset = new Vector2(-37f, -37f);

		// Token: 0x0400AEB5 RID: 44725
		[SerializeField]
		private Color _normalCancelColor;

		// Token: 0x0400AEB6 RID: 44726
		[SerializeField]
		private Color _selectedCancelColor;

		// Token: 0x0400AEB7 RID: 44727
		private readonly List<GridItemView> list_1 = new List<GridItemView>();

		// Token: 0x0400AEB8 RID: 44728
		private readonly SortedDictionary<MongoID, ValueTuple<ThrowWeapItemClass, int>> sortedDictionary_0 = new SortedDictionary<MongoID, ValueTuple<ThrowWeapItemClass, int>>(new GrenadeSelector.Class2752());

		// Token: 0x0400AEB9 RID: 44729
		private readonly List<CompoundItem> list_2 = new List<CompoundItem>();

		// Token: 0x0400AEBA RID: 44730
		private int int_0;

		// Token: 0x0400AEBB RID: 44731
		private TaskCompletionSource<ThrowWeapItemClass> taskCompletionSource_0;

		// Token: 0x0400AEBC RID: 44732
		private static IEnumerable<MongoID> ienumerable_0;

		// Token: 0x020033C0 RID: 13248
		public class Class2752 : Comparer<MongoID>
		{
			// Token: 0x06014950 RID: 84304 RVA: 0x006F3438 File Offset: 0x006F1638
			public override int Compare(MongoID grenadeOne, MongoID grenadeTwo)
			{
				int num = GrenadeSelector.ienumerable_0.IndexOf(grenadeOne);
				int value = GrenadeSelector.ienumerable_0.IndexOf(grenadeTwo);
				return num.CompareTo(value);
			}
		}

		// Token: 0x020033C1 RID: 13249
		[CompilerGenerated]
		[Serializable]
		public class Class2753
		{
			// Token: 0x06014954 RID: 84308 RVA: 0x0025777E File Offset: 0x0025597E
			public int method_0(ThrowWeapTemplateClass x, ThrowWeapTemplateClass y)
			{
				return x.ThrowType.CompareTo(y.ThrowType);
			}

			// Token: 0x06014955 RID: 84309 RVA: 0x0025779C File Offset: 0x0025599C
			public MongoID method_1(ThrowWeapTemplateClass grenade)
			{
				return grenade._id;
			}

			// Token: 0x040113F7 RID: 70647
			public static readonly GrenadeSelector.Class2753 class2753_0 = new GrenadeSelector.Class2753();

			// Token: 0x040113F8 RID: 70648
			public static Comparison<ThrowWeapTemplateClass> comparison_0;

			// Token: 0x040113F9 RID: 70649
			public static Func<ThrowWeapTemplateClass, MongoID> func_0;
		}
	}
}
