using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InputSystem
{
	// Token: 0x02001389 RID: 5001
	[Serializable]
	public class KeyGroup
	{
		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x06009FED RID: 40941 RVA: 0x001E25C4 File Offset: 0x001E07C4
		[JsonIgnore]
		public bool PressTypeAvailable
		{
			get
			{
				return this.variants.Any(new Func<InputSource, bool>(KeyGroup.Class1887.class1887_0.method_0));
			}
		}

		// Token: 0x06009FEE RID: 40942 RVA: 0x004E0A74 File Offset: 0x004DEC74
		public KeyGroup Clone()
		{
			KeyGroup keyGroup = new KeyGroup();
			keyGroup.keyName = this.keyName;
			keyGroup.variants = this.variants.ConvertAll<InputSource>(new Converter<InputSource, InputSource>(KeyGroup.Class1887.class1887_0.method_1));
			keyGroup.pressType = this.pressType;
			return keyGroup;
		}

		// Token: 0x06009FEF RID: 40943 RVA: 0x001E25F0 File Offset: 0x001E07F0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06009FF0 RID: 40944 RVA: 0x004E0AD0 File Offset: 0x004DECD0
		public override bool Equals(object obj)
		{
			KeyGroup keyGroup = obj as KeyGroup;
			return keyGroup != null && this.Equals(keyGroup);
		}

		// Token: 0x06009FF1 RID: 40945 RVA: 0x004E0AF0 File Offset: 0x004DECF0
		public bool Equals(KeyGroup other)
		{
			if (this.keyName != other.keyName || this.pressType != other.pressType || this.variants.Count != other.variants.Count)
			{
				return false;
			}
			for (int i = 0; i < this.variants.Count; i++)
			{
				if (!this.variants[i].Equals(other.variants[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06009FF2 RID: 40946 RVA: 0x001E25F8 File Offset: 0x001E07F8
		public static bool EqualityCheck(KeyGroup x, KeyGroup y)
		{
			return x.Equals(y);
		}

		// Token: 0x06009FF3 RID: 40947 RVA: 0x001E2601 File Offset: 0x001E0801
		public static KeyGroup CopyItem(KeyGroup item)
		{
			return item.Clone();
		}

		// Token: 0x06009FF4 RID: 40948 RVA: 0x004E0B70 File Offset: 0x004DED70
		public static KeyGroup Create(EGameKey gameKey, EPressType press, KeyCode main, KeyCode? alt = null)
		{
			List<InputSource> list = new List<InputSource>(2)
			{
				KeyGroup.smethod_0(main)
			};
			if (alt != null)
			{
				list.Add(KeyGroup.smethod_0(alt.Value));
			}
			return new KeyGroup
			{
				keyName = gameKey,
				pressType = press,
				variants = list
			};
		}

		// Token: 0x06009FF5 RID: 40949 RVA: 0x001E2609 File Offset: 0x001E0809
		public static KeyGroup CreateFrom(KeyGroup source, EGameKey gameKey, EPressType pressType, bool ignorePool)
		{
			KeyGroup keyGroup = source.Clone();
			keyGroup.keyName = gameKey;
			keyGroup.pressType = pressType;
			keyGroup.IgnorePool = ignorePool;
			return keyGroup;
		}

		// Token: 0x06009FF6 RID: 40950 RVA: 0x001E2626 File Offset: 0x001E0826
		public override string ToString()
		{
			return this.keyName.ToStringNoBox<EGameKey>() + " => [" + string.Join<InputSource>(", ", this.variants) + "]";
		}

		// Token: 0x06009FF8 RID: 40952 RVA: 0x004E0BC8 File Offset: 0x004DEDC8
		[CompilerGenerated]
		public static InputSource smethod_0(KeyCode keyCode)
		{
			return new InputSource
			{
				isAxis = false,
				keyCode = new List<KeyCode>
				{
					keyCode
				},
				axisName = null,
				positiveAxis = false,
				deadZone = 0f,
				sensitivity = 1f
			};
		}

		// Token: 0x040082BD RID: 33469
		public EGameKey keyName;

		// Token: 0x040082BE RID: 33470
		public List<InputSource> variants;

		// Token: 0x040082BF RID: 33471
		public EPressType pressType;

		// Token: 0x040082C0 RID: 33472
		[DefaultValue(true)]
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public bool pressAvailable = true;

		// Token: 0x040082C1 RID: 33473
		[NonSerialized]
		public bool IgnorePool;

		// Token: 0x02002D26 RID: 11558
		[CompilerGenerated]
		[Serializable]
		public class Class1887
		{
			// Token: 0x060132CB RID: 78539 RVA: 0x00248309 File Offset: 0x00246509
			public bool method_0(InputSource keyVariant)
			{
				return !keyVariant.IsEmpty;
			}

			// Token: 0x060132CC RID: 78540 RVA: 0x00248314 File Offset: 0x00246514
			public InputSource method_1(InputSource x)
			{
				return x.Clone();
			}

			// Token: 0x0400FC9F RID: 64671
			public static readonly KeyGroup.Class1887 class1887_0 = new KeyGroup.Class1887();

			// Token: 0x0400FCA0 RID: 64672
			public static Func<InputSource, bool> func_0;

			// Token: 0x0400FCA1 RID: 64673
			public static Converter<InputSource, InputSource> converter_0;
		}
	}
}
