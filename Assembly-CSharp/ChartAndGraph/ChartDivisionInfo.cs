using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000ED2 RID: 3794
	[Serializable]
	public class ChartDivisionInfo : IInternalSettings
	{
		// Token: 0x06007509 RID: 29961 RVA: 0x00455638 File Offset: 0x00453838
		public void ValidateProperites()
		{
			if (this.total < 0)
			{
				this.total = 0;
			}
			this.fontSharpness = Mathf.Clamp(this.fontSharpness, 1f, 3f);
			this.fontSize = Mathf.Max(this.fontSize, 0);
			this.fractionDigits = Mathf.Clamp(this.fractionDigits, 0, 7);
			this.markThickness = Mathf.Max(this.markThickness, 0f);
			this.materialTiling.TileFactor = Mathf.Max(this.materialTiling.TileFactor, 0f);
			this.textPrefix = ((this.textPrefix == null) ? "" : this.textPrefix);
			this.textSuffix = ((this.textSuffix == null) ? "" : this.textSuffix);
		}

		// Token: 0x0600750A RID: 29962 RVA: 0x001C6610 File Offset: 0x001C4810
		public virtual float ValidateTotal(float total)
		{
			return total;
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x0600750B RID: 29963 RVA: 0x001C6613 File Offset: 0x001C4813
		// (set) Token: 0x0600750C RID: 29964 RVA: 0x001C661B File Offset: 0x001C481B
		public int Total
		{
			get
			{
				return this.total;
			}
			set
			{
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x0600750D RID: 29965 RVA: 0x001C6623 File Offset: 0x001C4823
		// (set) Token: 0x0600750E RID: 29966 RVA: 0x001C662B File Offset: 0x001C482B
		public Material Material
		{
			get
			{
				return this.material;
			}
			set
			{
				this.material = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x0600750F RID: 29967 RVA: 0x001C663A File Offset: 0x001C483A
		// (set) Token: 0x06007510 RID: 29968 RVA: 0x001C6642 File Offset: 0x001C4842
		public MaterialTiling MaterialTiling
		{
			get
			{
				return this.materialTiling;
			}
			set
			{
				this.materialTiling = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06007511 RID: 29969 RVA: 0x001C6651 File Offset: 0x001C4851
		// (set) Token: 0x06007512 RID: 29970 RVA: 0x001C6659 File Offset: 0x001C4859
		public AutoFloat MarkBackLength
		{
			get
			{
				return this.markBackLength;
			}
			set
			{
				this.markBackLength = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06007513 RID: 29971 RVA: 0x001C6668 File Offset: 0x001C4868
		// (set) Token: 0x06007514 RID: 29972 RVA: 0x001C6670 File Offset: 0x001C4870
		public AutoFloat MarkLength
		{
			get
			{
				return this.markLength;
			}
			set
			{
				this.markLength = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06007515 RID: 29973 RVA: 0x001C667F File Offset: 0x001C487F
		// (set) Token: 0x06007516 RID: 29974 RVA: 0x001C6687 File Offset: 0x001C4887
		public AutoFloat MarkDepth
		{
			get
			{
				return this.markDepth;
			}
			set
			{
				this.markDepth = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06007517 RID: 29975 RVA: 0x001C6696 File Offset: 0x001C4896
		// (set) Token: 0x06007518 RID: 29976 RVA: 0x001C669E File Offset: 0x001C489E
		public float MarkThickness
		{
			get
			{
				return this.markThickness;
			}
			set
			{
				this.markThickness = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06007519 RID: 29977 RVA: 0x001C66AD File Offset: 0x001C48AD
		// (set) Token: 0x0600751A RID: 29978 RVA: 0x001C66B5 File Offset: 0x001C48B5
		public Text TextPrefab
		{
			get
			{
				return this.textPrefab;
			}
			set
			{
				this.textPrefab = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x0600751B RID: 29979 RVA: 0x001C66C4 File Offset: 0x001C48C4
		// (set) Token: 0x0600751C RID: 29980 RVA: 0x001C66CC File Offset: 0x001C48CC
		public string TextPrefix
		{
			get
			{
				return this.textPrefix;
			}
			set
			{
				this.textPrefix = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x0600751D RID: 29981 RVA: 0x001C66DB File Offset: 0x001C48DB
		// (set) Token: 0x0600751E RID: 29982 RVA: 0x001C66E3 File Offset: 0x001C48E3
		public string TextSuffix
		{
			get
			{
				return this.textSuffix;
			}
			set
			{
				this.textSuffix = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x0600751F RID: 29983 RVA: 0x001C66F2 File Offset: 0x001C48F2
		// (set) Token: 0x06007520 RID: 29984 RVA: 0x001C66FA File Offset: 0x001C48FA
		public int FractionDigits
		{
			get
			{
				return this.fractionDigits;
			}
			set
			{
				this.fractionDigits = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06007521 RID: 29985 RVA: 0x001C6709 File Offset: 0x001C4909
		// (set) Token: 0x06007522 RID: 29986 RVA: 0x001C6711 File Offset: 0x001C4911
		public int FontSize
		{
			get
			{
				return this.fontSize;
			}
			set
			{
				this.fontSize = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06007523 RID: 29987 RVA: 0x001C6720 File Offset: 0x001C4920
		// (set) Token: 0x06007524 RID: 29988 RVA: 0x001C6728 File Offset: 0x001C4928
		public float FontSharpness
		{
			get
			{
				return this.fontSharpness;
			}
			set
			{
				this.fontSharpness = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06007525 RID: 29989 RVA: 0x001C6737 File Offset: 0x001C4937
		// (set) Token: 0x06007526 RID: 29990 RVA: 0x001C673F File Offset: 0x001C493F
		public float TextDepth
		{
			get
			{
				return this.textDepth;
			}
			set
			{
				this.textDepth = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06007527 RID: 29991 RVA: 0x001C674E File Offset: 0x001C494E
		// (set) Token: 0x06007528 RID: 29992 RVA: 0x001C6756 File Offset: 0x001C4956
		public float TextSeperation
		{
			get
			{
				return this.textSeperation;
			}
			set
			{
				this.textSeperation = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06007529 RID: 29993 RVA: 0x001C6765 File Offset: 0x001C4965
		// (set) Token: 0x0600752A RID: 29994 RVA: 0x001C676D File Offset: 0x001C496D
		public ChartDivisionAligment Alignment
		{
			get
			{
				return this.alignment;
			}
			set
			{
				this.alignment = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x14000177 RID: 375
		// (add) Token: 0x0600752B RID: 29995 RVA: 0x00455704 File Offset: 0x00453904
		// (remove) Token: 0x0600752C RID: 29996 RVA: 0x0045573C File Offset: 0x0045393C
		public event EventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.OnDataUpdate;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataUpdate, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.OnDataUpdate;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataUpdate, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x14000178 RID: 376
		// (add) Token: 0x0600752D RID: 29997 RVA: 0x00455774 File Offset: 0x00453974
		// (remove) Token: 0x0600752E RID: 29998 RVA: 0x004557AC File Offset: 0x004539AC
		public event EventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.OnDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.OnDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x0600752F RID: 29999 RVA: 0x001C677C File Offset: 0x001C497C
		public virtual void RaiseOnChanged()
		{
			if (this.OnDataChanged != null)
			{
				this.OnDataChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x14000179 RID: 377
		// (add) Token: 0x06007530 RID: 30000 RVA: 0x001C6797 File Offset: 0x001C4997
		// (remove) Token: 0x06007531 RID: 30001 RVA: 0x001C67A0 File Offset: 0x001C49A0
		public event EventHandler InternalOnDataUpdate
		{
			add
			{
				this.Event_0 += value;
			}
			remove
			{
				this.Event_0 -= value;
			}
		}

		// Token: 0x1400017A RID: 378
		// (add) Token: 0x06007532 RID: 30002 RVA: 0x001C67A9 File Offset: 0x001C49A9
		// (remove) Token: 0x06007533 RID: 30003 RVA: 0x001C67B2 File Offset: 0x001C49B2
		public event EventHandler InternalOnDataChanged
		{
			add
			{
				this.Event_1 += value;
			}
			remove
			{
				this.Event_1 -= value;
			}
		}

		// Token: 0x0400648A RID: 25738
		[SerializeField]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("messure used to create divisions")]
		public ChartDivisionInfo.DivisionMessure messure;

		// Token: 0x0400648B RID: 25739
		[SerializeField]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("data units per division")]
		public float unitsPerDivision;

		// Token: 0x0400648C RID: 25740
		[SerializeField]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("total division lines")]
		public int total = 3;

		// Token: 0x0400648D RID: 25741
		[SerializeField]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("Material for the line of the division")]
		public Material material;

		// Token: 0x0400648E RID: 25742
		[SerializeField]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("Material tiling for the division lines. Use this to strech or tile the material along the line")]
		public MaterialTiling materialTiling = new MaterialTiling(false, 100f);

		// Token: 0x0400648F RID: 25743
		[SerializeField]
		[GAttribute23]
		[GAttribute22]
		[Tooltip("The length of the far side of the division lines. This is used only by 3d chart when MarkDepth >0")]
		public AutoFloat markBackLength = new AutoFloat(true, 0.5f);

		// Token: 0x04006490 RID: 25744
		[SerializeField]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("The length of the the division lines.")]
		public AutoFloat markLength = new AutoFloat(true, 0.5f);

		// Token: 0x04006491 RID: 25745
		[SerializeField]
		[GAttribute23]
		[GAttribute22]
		public AutoFloat markDepth = new AutoFloat(true, 0.5f);

		// Token: 0x04006492 RID: 25746
		[SerializeField]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("the thickness of the division lines")]
		public float markThickness = 0.1f;

		// Token: 0x04006493 RID: 25747
		[SerializeField]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("A prefab for the division labels")]
		public Text textPrefab;

		// Token: 0x04006494 RID: 25748
		[SerializeField]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("prefix for the axis labels")]
		public string textPrefix;

		// Token: 0x04006495 RID: 25749
		[SerializeField]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("suffix for the axis labels")]
		public string textSuffix;

		// Token: 0x04006496 RID: 25750
		[Range(0f, 7f)]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[SerializeField]
		[Tooltip("the number of fraction digits in text labels")]
		public int fractionDigits = 2;

		// Token: 0x04006497 RID: 25751
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[SerializeField]
		[Tooltip("Label font size")]
		public int fontSize = 12;

		// Token: 0x04006498 RID: 25752
		[Range(1f, 3f)]
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[Tooltip("makes the labels sharper if they are blurry")]
		[SerializeField]
		public float fontSharpness = 1f;

		// Token: 0x04006499 RID: 25753
		[GAttribute23]
		[GAttribute22]
		[SerializeField]
		[Tooltip("depth seperation the division lables")]
		public float textDepth;

		// Token: 0x0400649A RID: 25754
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[SerializeField]
		[Tooltip("breadth seperation for the division labels")]
		public float textSeperation;

		// Token: 0x0400649B RID: 25755
		[GAttribute23]
		[GAttribute21]
		[GAttribute22]
		[SerializeField]
		[Tooltip("Alignment of the division lables")]
		public ChartDivisionAligment alignment = ChartDivisionAligment.Standard;

		// Token: 0x0400649C RID: 25756
		[CompilerGenerated]
		private EventHandler OnDataUpdate;

		// Token: 0x0400649D RID: 25757
		[CompilerGenerated]
		private EventHandler OnDataChanged;

		// Token: 0x0200286C RID: 10348
		public enum DivisionMessure
		{
			// Token: 0x0400E84F RID: 59471
			TotalDivisions,
			// Token: 0x0400E850 RID: 59472
			DataUnits
		}
	}
}
