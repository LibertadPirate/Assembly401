using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Map
{
	// Token: 0x020020D0 RID: 8400
	public class MapPointsManager : UIElement
	{
		// Token: 0x060106C3 RID: 67267 RVA: 0x0022AD51 File Offset: 0x00228F51
		public void Show(bool allowSelection, [CanBeNull] MapPoints mapPoints)
		{
			this.bool_0 = allowSelection;
			this.mapPoints_0 = mapPoints;
			base.ShowGameObject();
			this.Load();
		}

		// Token: 0x060106C4 RID: 67268 RVA: 0x0062B8AC File Offset: 0x00629AAC
		public void method_0(EntryPoint entryPoint)
		{
			if (!entryPoint.IsActive)
			{
				Debug.LogWarning("Point (" + entryPoint.Name + ") is not active.");
				return;
			}
			entryPoint.OnDisable += this.method_1;
			EntryPointView entryPointView = UnityEngine.Object.Instantiate<EntryPointView>(this._entryPointTemplate, this._pocketMap.transform);
			entryPointView.Show(this.bool_0, entryPoint, this._editPointPositions, new Action<EntryPoint>(this.method_6), new Action<EntryPoint>(this.method_7));
			this.dictionary_0.Add(entryPoint, entryPointView);
		}

		// Token: 0x060106C5 RID: 67269 RVA: 0x0022AD6D File Offset: 0x00228F6D
		public void method_1(EntryPoint entryPoint)
		{
			this.dictionary_0[entryPoint].gameObject.SetActive(false);
		}

		// Token: 0x060106C6 RID: 67270 RVA: 0x0062B940 File Offset: 0x00629B40
		public void method_2(ExtractionPoint extractionPoint)
		{
			ExtractionPointView extractionPointView = UnityEngine.Object.Instantiate<ExtractionPointView>(this._extractionPointTemplate, this._pocketMap.transform);
			extractionPointView.Show(extractionPoint, new Action<ExtractionPoint>(this.method_2));
			this.list_0.Add(extractionPointView);
		}

		// Token: 0x060106C7 RID: 67271 RVA: 0x0062B984 File Offset: 0x00629B84
		public IEnumerable<ExtractionPoint> method_3(EntryPoint entryPoint)
		{
			MapPointsManager.Class3506 @class = new MapPointsManager.Class3506();
			@class.entryPoint = entryPoint;
			return this.mapPoints_0.ExtractionPoints.Where(new Func<ExtractionPoint, bool>(@class.method_0));
		}

		// Token: 0x060106C8 RID: 67272 RVA: 0x0062B9BC File Offset: 0x00629BBC
		public int method_4(ExtractionPoint exfil)
		{
			MapPointsManager.Class3507 @class = new MapPointsManager.Class3507();
			@class.exfil = exfil;
			return this.dictionary_0.Count(new Func<KeyValuePair<EntryPoint, EntryPointView>, bool>(@class.method_0));
		}

		// Token: 0x060106C9 RID: 67273 RVA: 0x0062B9F0 File Offset: 0x00629BF0
		public void SelectPoint([CanBeNull] EntryPoint entryPoint)
		{
			if (!this.bool_0)
			{
				return;
			}
			if (entryPoint == null)
			{
				foreach (KeyValuePair<EntryPoint, EntryPointView> keyValuePair in this.dictionary_0)
				{
					keyValuePair.Value.Deselect();
				}
				foreach (ExtractionPointView extractionPointView in this.list_0)
				{
					extractionPointView.gameObject.SetActive(false);
				}
				return;
			}
			foreach (KeyValuePair<EntryPoint, EntryPointView> keyValuePair2 in this.dictionary_0)
			{
				keyValuePair2.Value.Deselect();
			}
			this.dictionary_0[entryPoint].Select();
			foreach (ExtractionPointView extractionPointView2 in this.list_0)
			{
				extractionPointView2.gameObject.SetActive(this.method_3(entryPoint).Select(new Func<ExtractionPoint, string>(MapPointsManager.Class3505.class3505_0.method_0)).Contains(extractionPointView2.ExtractionPoint.Name));
			}
		}

		// Token: 0x060106CA RID: 67274 RVA: 0x0062BB7C File Offset: 0x00629D7C
		public void Load()
		{
			this.method_5();
			for (int i = 0; i < this.mapPoints_0.EntryPoints.Count; i++)
			{
				EntryPoint entryPoint = this.mapPoints_0.EntryPoints[i];
				entryPoint.Index = i + 1;
				this.method_0(entryPoint);
			}
			foreach (ExtractionPoint extractionPoint in this.mapPoints_0.ExtractionPoints)
			{
				this.method_2(extractionPoint);
			}
			foreach (ExtractionPointView extractionPointView in this.list_0)
			{
				extractionPointView.gameObject.SetActive(false);
			}
			if (!this.bool_0)
			{
				foreach (ExtractionPointView extractionPointView2 in this.list_0)
				{
					int num = this.method_4(extractionPointView2.ExtractionPoint);
					foreach (KeyValuePair<EntryPoint, EntryPointView> keyValuePair in this.dictionary_0)
					{
						if (keyValuePair.Key.OpenExtractionPoints.Contains(extractionPointView2.ExtractionPoint.Name))
						{
							extractionPointView2.SetMainColor((num == 1) ? keyValuePair.Key.MainColor : new Color32(66, 66, 66, byte.MaxValue));
						}
					}
				}
			}
			if (this.bool_0)
			{
				return;
			}
			foreach (KeyValuePair<EntryPoint, EntryPointView> keyValuePair2 in this.dictionary_0)
			{
				keyValuePair2.Value.Select();
			}
			foreach (ExtractionPointView extractionPointView3 in this.list_0)
			{
				extractionPointView3.gameObject.SetActive(true);
			}
		}

		// Token: 0x060106CB RID: 67275 RVA: 0x0062BDE0 File Offset: 0x00629FE0
		public void method_5()
		{
			for (int i = this.dictionary_0.Count - 1; i >= 0; i--)
			{
				UnityEngine.Object.DestroyImmediate(this.dictionary_0.ElementAt(i).Value.gameObject);
				this.dictionary_0.ElementAt(i).Key.OnDisable -= this.method_1;
			}
			this.dictionary_0.Clear();
			for (int j = this.list_0.Count - 1; j >= 0; j--)
			{
				UnityEngine.Object.DestroyImmediate(this.list_0.ElementAt(j).gameObject);
			}
			this.list_0.Clear();
		}

		// Token: 0x060106CC RID: 67276 RVA: 0x0022AD86 File Offset: 0x00228F86
		public override void Close()
		{
			this.method_5();
			base.Close();
		}

		// Token: 0x060106CE RID: 67278 RVA: 0x0022ADB2 File Offset: 0x00228FB2
		[CompilerGenerated]
		public void method_6(EntryPoint arg)
		{
			this.SelectPoint(arg);
			this._entryPointPanel.Select(arg);
		}

		// Token: 0x060106CF RID: 67279 RVA: 0x0022ADC7 File Offset: 0x00228FC7
		[CompilerGenerated]
		public void method_7(EntryPoint arg)
		{
			arg.Index = this.dictionary_0.Count + 1;
			this.method_0(arg);
		}

		// Token: 0x0400CA82 RID: 51842
		[SerializeField]
		private SimplePocketMap _pocketMap;

		// Token: 0x0400CA83 RID: 51843
		[SerializeField]
		private SelectEntryPointPanel _entryPointPanel;

		// Token: 0x0400CA84 RID: 51844
		[SerializeField]
		private EntryPointView _entryPointTemplate;

		// Token: 0x0400CA85 RID: 51845
		[SerializeField]
		private ExtractionPointView _extractionPointTemplate;

		// Token: 0x0400CA86 RID: 51846
		[SerializeField]
		private bool _editPointPositions;

		// Token: 0x0400CA87 RID: 51847
		private bool bool_0;

		// Token: 0x0400CA88 RID: 51848
		private MapPoints mapPoints_0;

		// Token: 0x0400CA89 RID: 51849
		private readonly Dictionary<EntryPoint, EntryPointView> dictionary_0 = new Dictionary<EntryPoint, EntryPointView>();

		// Token: 0x0400CA8A RID: 51850
		private readonly List<ExtractionPointView> list_0 = new List<ExtractionPointView>();

		// Token: 0x02003846 RID: 14406
		[CompilerGenerated]
		[Serializable]
		public class Class3505
		{
			// Token: 0x06015765 RID: 87909 RVA: 0x0026194A File Offset: 0x0025FB4A
			public string method_0(ExtractionPoint x)
			{
				return x.Name;
			}

			// Token: 0x04012365 RID: 74597
			public static readonly MapPointsManager.Class3505 class3505_0 = new MapPointsManager.Class3505();

			// Token: 0x04012366 RID: 74598
			public static Func<ExtractionPoint, string> func_0;
		}

		// Token: 0x02003847 RID: 14407
		[CompilerGenerated]
		public class Class3506
		{
			// Token: 0x06015767 RID: 87911 RVA: 0x0026195A File Offset: 0x0025FB5A
			public bool method_0(ExtractionPoint extraction)
			{
				return this.entryPoint.OpenExtractionPoints.Contains(extraction.Name);
			}

			// Token: 0x04012367 RID: 74599
			public EntryPoint entryPoint;
		}

		// Token: 0x02003848 RID: 14408
		[CompilerGenerated]
		public class Class3507
		{
			// Token: 0x06015769 RID: 87913 RVA: 0x0026197A File Offset: 0x0025FB7A
			public bool method_0(KeyValuePair<EntryPoint, EntryPointView> x)
			{
				return x.Key.OpenExtractionPoints.Contains(this.exfil.Name);
			}

			// Token: 0x04012368 RID: 74600
			public ExtractionPoint exfil;
		}
	}
}
