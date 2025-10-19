using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace EFT.Visual
{
	// Token: 0x0200134A RID: 4938
	public class LoddedSkin : MonoBehaviour
	{
		// Token: 0x06009E5B RID: 40539 RVA: 0x004DD1D8 File Offset: 0x004DB3D8
		public void Init(Skeleton skeleton, PlayerBody playerBody)
		{
			foreach (AbstractSkin abstractSkin in this._lods)
			{
				if (abstractSkin is Skin)
				{
					((Skin)abstractSkin).Init(skeleton);
				}
				else if (abstractSkin is TorsoSkin)
				{
					((TorsoSkin)abstractSkin).Init(skeleton, playerBody);
				}
				else
				{
					HeadSkin headSkin = abstractSkin as HeadSkin;
					if (headSkin != null)
					{
						headSkin.Init(skeleton, playerBody);
					}
				}
			}
			this.method_0();
		}

		// Token: 0x06009E5C RID: 40540 RVA: 0x004DD244 File Offset: 0x004DB444
		public void Skin()
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].ApplySkin();
			}
		}

		// Token: 0x06009E5D RID: 40541 RVA: 0x004DD270 File Offset: 0x004DB470
		public void Unskin()
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].Unskin();
			}
		}

		// Token: 0x06009E5E RID: 40542 RVA: 0x004DD29C File Offset: 0x004DB49C
		public void EnableRenderers(bool on)
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].SkinnedMeshRenderer.enabled = on;
			}
		}

		// Token: 0x06009E5F RID: 40543 RVA: 0x001E130E File Offset: 0x001DF50E
		public IEnumerable<Renderer> GetRenderers()
		{
			return this._lods.Select(new Func<AbstractSkin, Renderer>(LoddedSkin.Class1852.class1852_0.method_0));
		}

		// Token: 0x06009E60 RID: 40544 RVA: 0x004DD2CC File Offset: 0x004DB4CC
		public void SetShadowCastingMode(ShadowCastingMode shadowCastingMode)
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].SkinnedMeshRenderer.shadowCastingMode = shadowCastingMode;
			}
		}

		// Token: 0x06009E61 RID: 40545 RVA: 0x004DD2FC File Offset: 0x004DB4FC
		public bool IsVisible()
		{
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				if (lods[i].SkinnedMeshRenderer.isVisible)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06009E62 RID: 40546 RVA: 0x004DD330 File Offset: 0x004DB530
		public void SetLayer(int layer)
		{
			base.gameObject.layer = layer;
			AbstractSkin[] lods = this._lods;
			for (int i = 0; i < lods.Length; i++)
			{
				lods[i].gameObject.layer = layer;
			}
		}

		// Token: 0x06009E63 RID: 40547 RVA: 0x004DD36C File Offset: 0x004DB56C
		public void SetTemperature(float tempCelsio)
		{
			foreach (HotObject hotObject in this.list_0)
			{
				hotObject.TemperatureCelsio = tempCelsio;
				hotObject.SetTemperatureToRenderer();
			}
		}

		// Token: 0x06009E64 RID: 40548 RVA: 0x004DD3C4 File Offset: 0x004DB5C4
		public void method_0()
		{
			this.list_0.Clear();
			foreach (AbstractSkin abstractSkin in this._lods)
			{
				HotObject hotObject = abstractSkin.gameObject.GetComponent<HotObject>();
				if (hotObject == null)
				{
					hotObject = abstractSkin.gameObject.AddComponent<HotObject>();
					hotObject.IsApplyAllMaterials = true;
					hotObject.Temperature = new Vector3(0f, 1f, 2.5f);
				}
				hotObject.TemperatureCelsio = 36.6f;
				hotObject.SetTemperatureToRenderer();
				this.list_0.Add(hotObject);
			}
		}

		// Token: 0x040080AF RID: 32943
		[FormerlySerializedAs("Skins")]
		[SerializeField]
		private AbstractSkin[] _lods;

		// Token: 0x040080B0 RID: 32944
		private List<HotObject> list_0 = new List<HotObject>();

		// Token: 0x02002CF6 RID: 11510
		[CompilerGenerated]
		[Serializable]
		public class Class1852
		{
			// Token: 0x06013250 RID: 78416 RVA: 0x00247F3D File Offset: 0x0024613D
			public Renderer method_0(AbstractSkin x)
			{
				return x.SkinnedMeshRenderer;
			}

			// Token: 0x0400FC45 RID: 64581
			public static readonly LoddedSkin.Class1852 class1852_0 = new LoddedSkin.Class1852();

			// Token: 0x0400FC46 RID: 64582
			public static Func<AbstractSkin, Renderer> func_0;
		}
	}
}
