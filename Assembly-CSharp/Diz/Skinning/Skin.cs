using System;
using System.Collections.Generic;
using UnityEngine;

namespace Diz.Skinning
{
	// Token: 0x02000E73 RID: 3699
	public class Skin : AbstractSkin
	{
		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06007270 RID: 29296 RVA: 0x001C4CB8 File Offset: 0x001C2EB8
		public override SkinnedMeshRenderer SkinnedMeshRenderer
		{
			get
			{
				return this._skinnedMeshRenderer;
			}
		}

		// Token: 0x06007271 RID: 29297 RVA: 0x001C4CC0 File Offset: 0x001C2EC0
		public void Init(Skeleton skeleton)
		{
			this.skeleton_0 = skeleton;
		}

		// Token: 0x06007272 RID: 29298 RVA: 0x004500B0 File Offset: 0x0044E2B0
		public override void ApplySkin()
		{
			int num = this._bonePaths.Length;
			Transform[] array = new Transform[num];
			Dictionary<string, Transform> bones = this.skeleton_0.Bones;
			SkinnedMeshRenderer skinnedMeshRenderer = this._skinnedMeshRenderer;
			for (int i = 0; i < num; i++)
			{
				string text = this._bonePaths[i];
				Transform transform;
				if (!bones.TryGetValue(text, out transform))
				{
					throw new Exception(string.Format("no bone with name {0} found in {1}, for meshrenderer {2}", text, this.skeleton_0, this._skinnedMeshRenderer.name));
				}
				array[i] = transform;
			}
			skinnedMeshRenderer.rootBone = bones[this._rootBonePath];
			skinnedMeshRenderer.bones = array;
		}

		// Token: 0x06007273 RID: 29299 RVA: 0x001C4CC9 File Offset: 0x001C2EC9
		public override void Unskin()
		{
			SkinnedMeshRenderer skinnedMeshRenderer = this._skinnedMeshRenderer;
			skinnedMeshRenderer.bones = new Transform[this._bonePaths.Length];
			skinnedMeshRenderer.rootBone = null;
		}

		// Token: 0x04006361 RID: 25441
		[SerializeField]
		[HideInInspector]
		private SkinnedMeshRenderer _skinnedMeshRenderer;

		// Token: 0x04006362 RID: 25442
		[SerializeField]
		[HideInInspector]
		private string[] _bonePaths;

		// Token: 0x04006363 RID: 25443
		[SerializeField]
		[HideInInspector]
		private string _rootBonePath;

		// Token: 0x04006364 RID: 25444
		private Skeleton skeleton_0;
	}
}
