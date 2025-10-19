using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000F09 RID: 3849
	[Serializable]
	public abstract class ItemLabelsBase : ChartSettingItemBase, ISerializationCallbackReceiver
	{
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060077D5 RID: 30677 RVA: 0x001C85FF File Offset: 0x001C67FF
		// (set) Token: 0x060077D6 RID: 30678 RVA: 0x001C8607 File Offset: 0x001C6807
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

		// Token: 0x060077D7 RID: 30679 RVA: 0x0045FC3C File Offset: 0x0045DE3C
		public ItemLabelsBase()
		{
			this.method_3();
		}

		// Token: 0x060077D8 RID: 30680 RVA: 0x001C8616 File Offset: 0x001C6816
		public void method_3()
		{
			if (this.textFormat != null)
			{
				base.AddInnerItem(this.textFormat);
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060077D9 RID: 30681 RVA: 0x001C862C File Offset: 0x001C682C
		// (set) Token: 0x060077DA RID: 30682 RVA: 0x001C8634 File Offset: 0x001C6834
		public TextFormatting TextFormat
		{
			get
			{
				return this.textFormat;
			}
			set
			{
				this.textFormat = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060077DB RID: 30683 RVA: 0x001C8643 File Offset: 0x001C6843
		// (set) Token: 0x060077DC RID: 30684 RVA: 0x001C864B File Offset: 0x001C684B
		public int FontSize
		{
			get
			{
				return this.fontSize;
			}
			set
			{
				this.fontSize = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060077DD RID: 30685 RVA: 0x001C865A File Offset: 0x001C685A
		// (set) Token: 0x060077DE RID: 30686 RVA: 0x001C8662 File Offset: 0x001C6862
		public float FontSharpness
		{
			get
			{
				return this.fontSharpness;
			}
			set
			{
				this.fontSharpness = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060077DF RID: 30687 RVA: 0x001C8671 File Offset: 0x001C6871
		// (set) Token: 0x060077E0 RID: 30688 RVA: 0x001C8679 File Offset: 0x001C6879
		public float Seperation
		{
			get
			{
				return this.seperation;
			}
			set
			{
				this.seperation = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x060077E1 RID: 30689 RVA: 0x001C8688 File Offset: 0x001C6888
		public virtual void ValidateProperties()
		{
			this.fontSize = Mathf.Max(this.fontSize, 0);
			this.fontSharpness = Mathf.Clamp(this.fontSharpness, 1f, 3f);
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060077E2 RID: 30690 RVA: 0x001C86B7 File Offset: 0x001C68B7
		// (set) Token: 0x060077E3 RID: 30691 RVA: 0x001C86BF File Offset: 0x001C68BF
		public ChartOrientedSize Location
		{
			get
			{
				return this.location;
			}
			set
			{
				this.location = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x060077E4 RID: 30692 RVA: 0x001C86CE File Offset: 0x001C68CE
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x060077E5 RID: 30693 RVA: 0x001C86D0 File Offset: 0x001C68D0
		public void OnAfterDeserialize()
		{
			this.method_3();
		}

		// Token: 0x04006598 RID: 26008
		[SerializeField]
		[Tooltip("This prefab will be used to create all the text associated with the chart. If the prefab is null no labels will be shown")]
		private Text textPrefab;

		// Token: 0x04006599 RID: 26009
		[SerializeField]
		[Tooltip(" determine the formatting of the label data. when the values are available , you can use the predefined macros : '\\n' for newline , '<?category>' for the current category and '<?group>' for the current group")]
		private TextFormatting textFormat = new TextFormatting();

		// Token: 0x0400659A RID: 26010
		[SerializeField]
		[Tooltip("the font size for the labels")]
		private int fontSize = 14;

		// Token: 0x0400659B RID: 26011
		[SerializeField]
		[Range(1f, 3f)]
		[Tooltip("adjusts the sharpness of the font")]
		private float fontSharpness = 1f;

		// Token: 0x0400659C RID: 26012
		[SerializeField]
		[Tooltip("the seperation of each label from it's origin")]
		private float seperation = 1f;

		// Token: 0x0400659D RID: 26013
		[SerializeField]
		[Tooltip("the location of the label relative to the item")]
		private ChartOrientedSize location = new ChartOrientedSize(0f, 0f);
	}
}
