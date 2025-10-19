using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MultiFlare
{
	// Token: 0x020009A6 RID: 2470
	public class ProFlareAtlas : ScriptableObject
	{
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060050F3 RID: 20723 RVA: 0x001ADE68 File Offset: 0x001AC068
		public IEnumerable<ProFlareAtlas.Container> GetAll
		{
			get
			{
				return this._containers;
			}
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x001ADE70 File Offset: 0x001AC070
		public Rect GetUvRectByIndex(int index)
		{
			return this._containers[index].UvRect;
		}

		// Token: 0x040047A7 RID: 18343
		[SerializeField]
		[FormerlySerializedAs("elementsList")]
		private ProFlareAtlas.Container[] _containers;

		// Token: 0x0200260A RID: 9738
		[Serializable]
		public struct Container
		{
			// Token: 0x17002DDB RID: 11739
			// (get) Token: 0x06011881 RID: 71809 RVA: 0x002366E9 File Offset: 0x002348E9
			public string Name
			{
				get
				{
					return this._name;
				}
			}

			// Token: 0x17002DDC RID: 11740
			// (get) Token: 0x06011882 RID: 71810 RVA: 0x002366F1 File Offset: 0x002348F1
			public Rect UvRect
			{
				get
				{
					return this._rect;
				}
			}

			// Token: 0x0400DF1E RID: 57118
			[SerializeField]
			[FormerlySerializedAs("name")]
			public string _name;

			// Token: 0x0400DF1F RID: 57119
			[SerializeField]
			[FormerlySerializedAs("UV")]
			public Rect _rect;
		}
	}
}
