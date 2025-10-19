using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.ProfileEditor.UI
{
	// Token: 0x0200153C RID: 5436
	[UsedImplicitly]
	public class DressItemPanel : UIElement
	{
		// Token: 0x0600AC9C RID: 44188 RVA: 0x0050352C File Offset: 0x0050172C
		public void Show(EBodyModelPart part, ResourceKey current, GClass3677[] clothes, Action<GClass3677, ResourceKey> onPartChanged)
		{
			DressItemPanel.Class2085 @class = new DressItemPanel.Class2085();
			@class.dressItemPanel_0 = this;
			@class.onPartChanged = onPartChanged;
			base.ShowGameObject();
			this._caption.text = part.ToString() + ":";
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			@class.options = new List<ResourceKey>(clothes.Length);
			this.dictionary_0 = new Dictionary<ResourceKey, GClass3677>();
			foreach (GClass3677 gclass in clothes)
			{
				ResourceKey bundle = instance.GetBundle(gclass.Id);
				if (!(bundle == null))
				{
					@class.options.Add(bundle);
					this.dictionary_0[bundle] = gclass;
				}
			}
			@class.options = @class.options.Where(new Func<ResourceKey, bool>(DressItemPanel.Class2084.class2084_0.method_0)).OrderBy(new Func<ResourceKey, string>(DressItemPanel.Class2084.class2084_0.method_1)).ToList<ResourceKey>();
			@class.labels = @class.options.Select(new Func<ResourceKey, string>(DressItemPanel.Class2084.class2084_0.method_2)).ToArray<string>();
			this._dropDown.Show(@class.labels, null);
			this._dropDown.UpdateValue(Mathf.Max(@class.options.IndexOf(current), 0), true, null, null);
			this.inputField.onValueChanged.RemoveListener(new UnityAction<string>(@class.method_0));
			this.inputField.onValueChanged.AddListener(new UnityAction<string>(@class.method_0));
			this.UI.SubscribeEvent<int>(this._dropDown.OnValueChanged, new Action<int>(@class.method_1));
		}

		// Token: 0x0600AC9E RID: 44190 RVA: 0x001EAB66 File Offset: 0x001E8D66
		[CompilerGenerated]
		public static string smethod_0(string path)
		{
			return path.Substring(path.LastIndexOf('/') + 1).Replace(".bundle", "");
		}

		// Token: 0x04008AD5 RID: 35541
		[SerializeField]
		private DropDownBox _dropDown;

		// Token: 0x04008AD6 RID: 35542
		[SerializeField]
		private TMP_Text _caption;

		// Token: 0x04008AD7 RID: 35543
		[SerializeField]
		private ValidationInputField inputField;

		// Token: 0x04008AD8 RID: 35544
		private Dictionary<ResourceKey, GClass3677> dictionary_0;

		// Token: 0x02002ED2 RID: 11986
		[CompilerGenerated]
		[Serializable]
		public class Class2084
		{
			// Token: 0x0601375E RID: 79710 RVA: 0x0024B552 File Offset: 0x00249752
			public bool method_0(ResourceKey x)
			{
				return x != null;
			}

			// Token: 0x0601375F RID: 79711 RVA: 0x0024B55B File Offset: 0x0024975B
			public string method_1(ResourceKey x)
			{
				return DressItemPanel.smethod_0(x.path);
			}

			// Token: 0x06013760 RID: 79712 RVA: 0x0024B568 File Offset: 0x00249768
			public string method_2(ResourceKey x)
			{
				return DressItemPanel.smethod_0(x.path);
			}

			// Token: 0x04010340 RID: 66368
			public static readonly DressItemPanel.Class2084 class2084_0 = new DressItemPanel.Class2084();

			// Token: 0x04010341 RID: 66369
			public static Func<ResourceKey, bool> func_0;

			// Token: 0x04010342 RID: 66370
			public static Func<ResourceKey, string> func_1;

			// Token: 0x04010343 RID: 66371
			public static Func<ResourceKey, string> func_2;
		}

		// Token: 0x02002ED3 RID: 11987
		[CompilerGenerated]
		public class Class2085
		{
			// Token: 0x06013762 RID: 79714 RVA: 0x006CAFB8 File Offset: 0x006C91B8
			public void method_0(string search)
			{
				DressItemPanel.Class2086 @class = new DressItemPanel.Class2086();
				@class.search = search;
				string[] values = this.labels.Where(new Func<string, bool>(@class.method_0)).ToArray<string>();
				this.dressItemPanel_0._dropDown.Show(values, null);
				this.dressItemPanel_0._dropDown.SetState(false);
				this.dressItemPanel_0._dropDown.SetState(true);
			}

			// Token: 0x06013763 RID: 79715 RVA: 0x006CB024 File Offset: 0x006C9224
			public void method_1(int index)
			{
				GClass3677 arg;
				if (this.dressItemPanel_0.dictionary_0.TryGetValue(this.options[index], out arg))
				{
					this.onPartChanged(arg, this.options[index]);
				}
			}

			// Token: 0x04010344 RID: 66372
			public string[] labels;

			// Token: 0x04010345 RID: 66373
			public DressItemPanel dressItemPanel_0;

			// Token: 0x04010346 RID: 66374
			public List<ResourceKey> options;

			// Token: 0x04010347 RID: 66375
			public Action<GClass3677, ResourceKey> onPartChanged;
		}

		// Token: 0x02002ED4 RID: 11988
		[CompilerGenerated]
		public class Class2086
		{
			// Token: 0x06013765 RID: 79717 RVA: 0x0024B585 File Offset: 0x00249785
			public bool method_0(string x)
			{
				return x.ToLower().Contains(this.search.ToLower());
			}

			// Token: 0x04010348 RID: 66376
			public string search;
		}
	}
}
