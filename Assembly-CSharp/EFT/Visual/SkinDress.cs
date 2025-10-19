using System;
using System.Collections.Generic;
using Diz.Skinning;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200134E RID: 4942
	public class SkinDress : Dress
	{
		// Token: 0x06009E78 RID: 40568 RVA: 0x004DD650 File Offset: 0x004DB850
		public override void Init(PlayerBody playerBody)
		{
			base.Init(playerBody);
			Skeleton skeletonRootJoint = playerBody.SkeletonRootJoint;
			foreach (AbstractSkin abstractSkin in this._lods)
			{
				Skin skin = abstractSkin as Skin;
				if (skin == null)
				{
					TorsoSkin torsoSkin = abstractSkin as TorsoSkin;
					if (torsoSkin == null)
					{
						BackpackSkin backpackSkin = abstractSkin as BackpackSkin;
						if (backpackSkin == null)
						{
							VestSkin vestSkin = abstractSkin as VestSkin;
							if (vestSkin == null)
							{
								HeadSkin headSkin = abstractSkin as HeadSkin;
								if (headSkin == null)
								{
									CustomItemSkin customItemSkin = abstractSkin as CustomItemSkin;
									if (customItemSkin != null)
									{
										customItemSkin.Init(skeletonRootJoint, playerBody);
									}
								}
								else
								{
									headSkin.Init(skeletonRootJoint, playerBody);
								}
							}
							else
							{
								vestSkin.Init(skeletonRootJoint, playerBody);
							}
						}
						else
						{
							backpackSkin.Init(skeletonRootJoint, playerBody);
						}
					}
					else
					{
						torsoSkin.Init(skeletonRootJoint, playerBody);
					}
				}
				else
				{
					skin.Init(skeletonRootJoint);
				}
			}
		}

		// Token: 0x06009E79 RID: 40569 RVA: 0x004DD714 File Offset: 0x004DB914
		public override void OnSkin(Transform playerTransform, Transform meshTransform)
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].ApplySkin();
			}
		}

		// Token: 0x06009E7A RID: 40570 RVA: 0x004DD740 File Offset: 0x004DB940
		public override void Unskin()
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].Unskin();
			}
			base.Unskin();
		}

		// Token: 0x06009E7B RID: 40571 RVA: 0x001E14A8 File Offset: 0x001DF6A8
		public override IEnumerable<Renderer> GetRenderers()
		{
			SkinDress.Class1853 @class = new SkinDress.Class1853(-2);
			@class.skinDress_0 = this;
			return @class;
		}

		// Token: 0x040080BD RID: 32957
		[SerializeField]
		private AbstractSkin[] _lods;
	}
}
