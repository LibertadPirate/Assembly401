using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F44 RID: 8004
	[Serializable]
	public class SpriteMap
	{
		// Token: 0x17002966 RID: 10598
		[CanBeNull]
		public Sprite this[string key]
		{
			get
			{
				SpriteMap.Class3142 @class = new SpriteMap.Class3142();
				@class.key = key;
				return this._sprites.Where(new Func<SpriteMap.Data, bool>(@class.method_0)).Select(new Func<SpriteMap.Data, Sprite>(SpriteMap.Class3141.class3141_0.method_0)).FirstOrDefault<Sprite>();
			}
		}

		// Token: 0x17002967 RID: 10599
		[CanBeNull]
		public Sprite this[Enum key]
		{
			get
			{
				return this[key.ToString()];
			}
		}

		// Token: 0x0400BD2F RID: 48431
		[SerializeField]
		public SpriteMap.Data[] _sprites;

		// Token: 0x02003653 RID: 13907
		[Serializable]
		public class Data
		{
			// Token: 0x04011CFB RID: 72955
			public string Id;

			// Token: 0x04011CFC RID: 72956
			public Sprite Sprite;
		}

		// Token: 0x02003654 RID: 13908
		[CompilerGenerated]
		[Serializable]
		public class Class3141
		{
			// Token: 0x060150F7 RID: 86263 RVA: 0x0025CDB4 File Offset: 0x0025AFB4
			public Sprite method_0(SpriteMap.Data item)
			{
				return item.Sprite;
			}

			// Token: 0x04011CFD RID: 72957
			public static readonly SpriteMap.Class3141 class3141_0 = new SpriteMap.Class3141();

			// Token: 0x04011CFE RID: 72958
			public static Func<SpriteMap.Data, Sprite> func_0;
		}

		// Token: 0x02003655 RID: 13909
		[CompilerGenerated]
		public class Class3142
		{
			// Token: 0x060150F9 RID: 86265 RVA: 0x0025CDC4 File Offset: 0x0025AFC4
			public bool method_0(SpriteMap.Data item)
			{
				return item.Id == this.key;
			}

			// Token: 0x04011CFF RID: 72959
			public string key;
		}
	}
}
