using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Map
{
	// Token: 0x020020D2 RID: 8402
	public class SelectEntryPointPanel : UIElement
	{
		// Token: 0x17002B6E RID: 11118
		// (get) Token: 0x060106D8 RID: 67288 RVA: 0x0022AE24 File Offset: 0x00229024
		public EntryPoint SelectedPoint
		{
			get
			{
				return this.gclass3957_0.SelectedPoint;
			}
		}

		// Token: 0x060106D9 RID: 67289 RVA: 0x0062C00C File Offset: 0x0062A20C
		public void Awake()
		{
			if (this._middleButton != null)
			{
				this._middleButton.onClick.AddListener(new UnityAction(this.method_1));
			}
			this._leftButton.onClick.AddListener(new UnityAction(this.method_0));
			this._rightButton.onClick.AddListener(new UnityAction(this.method_1));
		}

		// Token: 0x060106DA RID: 67290 RVA: 0x0062C07C File Offset: 0x0062A27C
		public void Show(bool allowSelection, EntryPoint[] points, Action<EntryPoint> onSelected = null)
		{
			base.ShowGameObject();
			this.gclass3957_0 = new GClass3957(allowSelection, points);
			this.action_0 = onSelected;
			this.Select(this.gclass3957_0.LastPoint);
			if (points.Length == 1)
			{
				this._entryPointIndex.text = string.Empty;
				this._entryPointLabel.text = "Random Entry point".Localized(null);
			}
			bool active = points.Length > 1 && onSelected != null;
			this._leftButton.gameObject.SetActive(active);
			this._rightButton.gameObject.SetActive(active);
			if (this._middleButton != null)
			{
				this._middleButton.gameObject.SetActive(active);
			}
			base.gameObject.SetActive(allowSelection);
		}

		// Token: 0x060106DB RID: 67291 RVA: 0x0062C13C File Offset: 0x0062A33C
		public void method_0()
		{
			this.gclass3957_0.SelectPrev();
			EntryPoint selectedPoint = this.gclass3957_0.SelectedPoint;
			this.method_2(selectedPoint);
			Action<EntryPoint> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(selectedPoint);
		}

		// Token: 0x060106DC RID: 67292 RVA: 0x0062C178 File Offset: 0x0062A378
		public void method_1()
		{
			this.gclass3957_0.SelectNext();
			EntryPoint selectedPoint = this.gclass3957_0.SelectedPoint;
			this.method_2(selectedPoint);
			Action<EntryPoint> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(selectedPoint);
		}

		// Token: 0x060106DD RID: 67293 RVA: 0x0022AE31 File Offset: 0x00229031
		public void Select(EntryPoint point)
		{
			this.gclass3957_0.Select(point);
			this.method_2(point);
			Action<EntryPoint> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(point);
		}

		// Token: 0x060106DE RID: 67294 RVA: 0x0062C1B4 File Offset: 0x0062A3B4
		public void method_2(EntryPoint point)
		{
			this._randomPointObject.SetActive(point == null);
			this._selectedPointObject.SetActive(point != null);
			this._entryPointIndex.text = ((point == null) ? string.Empty : point.Index.ToString());
			this._entryPointLabel.text = ((point == null) ? "Random Entry point".Localized(null) : point.Name.Localized(null));
		}

		// Token: 0x060106DF RID: 67295 RVA: 0x0022AE57 File Offset: 0x00229057
		public override void Close()
		{
			GClass3957 gclass = this.gclass3957_0;
			if (gclass != null)
			{
				gclass.Free();
			}
			this.gclass3957_0 = null;
			base.Close();
		}

		// Token: 0x0400CA8F RID: 51855
		[SerializeField]
		private GameObject _randomPointObject;

		// Token: 0x0400CA90 RID: 51856
		[SerializeField]
		private GameObject _selectedPointObject;

		// Token: 0x0400CA91 RID: 51857
		[SerializeField]
		private CustomTextMeshProUGUI _entryPointIndex;

		// Token: 0x0400CA92 RID: 51858
		[SerializeField]
		private CustomTextMeshProUGUI _entryPointLabel;

		// Token: 0x0400CA93 RID: 51859
		[SerializeField]
		private Button _middleButton;

		// Token: 0x0400CA94 RID: 51860
		[SerializeField]
		private Button _leftButton;

		// Token: 0x0400CA95 RID: 51861
		[SerializeField]
		private Button _rightButton;

		// Token: 0x0400CA96 RID: 51862
		private GClass3957 gclass3957_0;

		// Token: 0x0400CA97 RID: 51863
		private Action<EntryPoint> action_0;
	}
}
