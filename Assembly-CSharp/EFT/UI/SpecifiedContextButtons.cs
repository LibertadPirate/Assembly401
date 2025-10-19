using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E90 RID: 7824
	[Obsolete("Use SimpleSpecifiedContextButtons instead")]
	public class SpecifiedContextButtons : SerializedMonoBehaviour
	{
		// Token: 0x170028F0 RID: 10480
		// (get) Token: 0x0600F162 RID: 61794 RVA: 0x005D7864 File Offset: 0x005D5A64
		public Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate> Dictionary_0
		{
			get
			{
				Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate> result;
				if ((result = this.dictionary_0) == null)
				{
					List<Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate>> buttons = this._buttons;
					Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate> dictionary;
					if (buttons == null)
					{
						dictionary = null;
					}
					else
					{
						dictionary = buttons.SelectMany(new Func<Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate>, IEnumerable<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>>>(SpecifiedContextButtons.Class3013.class3013_0.method_0)).ToDictionary(new Func<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>, Enum>(SpecifiedContextButtons.Class3013.class3013_0.method_1), new Func<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>, SpecifiedContextButtons.ButtonTemplate>(SpecifiedContextButtons.Class3013.class3013_0.method_2));
					}
					result = (this.dictionary_0 = dictionary);
				}
				return result;
			}
		}

		// Token: 0x0600F163 RID: 61795 RVA: 0x005D78F8 File Offset: 0x005D5AF8
		[return: TupleElementNames(new string[]
		{
			"template",
			"container"
		})]
		public ValueTuple<SimpleContextMenuButton, RectTransform>? GetButton(Enum key)
		{
			SpecifiedContextButtons.ButtonTemplate buttonTemplate;
			if (this.Dictionary_0 != null && this.Dictionary_0.TryGetValue(key, out buttonTemplate))
			{
				return new ValueTuple<SimpleContextMenuButton, RectTransform>?(new ValueTuple<SimpleContextMenuButton, RectTransform>((buttonTemplate != null) ? buttonTemplate.Button : null, (buttonTemplate != null) ? buttonTemplate.Container : null));
			}
			return null;
		}

		// Token: 0x0400B816 RID: 47126
		[SerializeField]
		private List<Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate>> _buttons;

		// Token: 0x0400B817 RID: 47127
		private Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate> dictionary_0;

		// Token: 0x02003586 RID: 13702
		[Serializable]
		public class ButtonTemplate
		{
			// Token: 0x04011A2A RID: 72234
			public SimpleContextMenuButton Button;

			// Token: 0x04011A2B RID: 72235
			public RectTransform Container;
		}

		// Token: 0x02003587 RID: 13703
		[CompilerGenerated]
		[Serializable]
		public class Class3013
		{
			// Token: 0x06014EEF RID: 85743 RVA: 0x0025B457 File Offset: 0x00259657
			public IEnumerable<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>> method_0(Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate> dict)
			{
				return dict;
			}

			// Token: 0x06014EF0 RID: 85744 RVA: 0x0025B45A File Offset: 0x0025965A
			public Enum method_1(KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate> pair)
			{
				return pair.Key;
			}

			// Token: 0x06014EF1 RID: 85745 RVA: 0x0025B463 File Offset: 0x00259663
			public SpecifiedContextButtons.ButtonTemplate method_2(KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate> pair)
			{
				return pair.Value;
			}

			// Token: 0x04011A2C RID: 72236
			public static readonly SpecifiedContextButtons.Class3013 class3013_0 = new SpecifiedContextButtons.Class3013();

			// Token: 0x04011A2D RID: 72237
			public static Func<Dictionary<Enum, SpecifiedContextButtons.ButtonTemplate>, IEnumerable<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>>> func_0;

			// Token: 0x04011A2E RID: 72238
			public static Func<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>, Enum> func_1;

			// Token: 0x04011A2F RID: 72239
			public static Func<KeyValuePair<Enum, SpecifiedContextButtons.ButtonTemplate>, SpecifiedContextButtons.ButtonTemplate> func_2;
		}
	}
}
