using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001341 RID: 4929
	public class ArmBandView : Dress
	{
		// Token: 0x06009E2E RID: 40494 RVA: 0x004DCBF8 File Offset: 0x004DADF8
		public override void Init(PlayerBody playerBody)
		{
			base.Init(playerBody);
			Skin[] main = this._main;
			for (int i = 0; i < main.Length; i++)
			{
				main[i].Init(playerBody.SkeletonRootJoint);
			}
			this.dictionary_0 = this._customizationIdPair.ToDictionary(new Func<ArmBandView.MeshCustomizationIdPair, string>(ArmBandView.Class1850.class1850_0.method_0), new Func<ArmBandView.MeshCustomizationIdPair, Mesh[]>(ArmBandView.Class1850.class1850_0.method_1));
		}

		// Token: 0x06009E2F RID: 40495 RVA: 0x004DCC80 File Offset: 0x004DAE80
		public void SetBodyHandler(string bodyCustomizationId)
		{
			Mesh[] array;
			if (!this.dictionary_0.TryGetValue(bodyCustomizationId, out array))
			{
				Class393.Instance.LogError("ArmBandView.SetBodyHandler can't find meshed for bodyCustomizationId:" + bodyCustomizationId, Array.Empty<object>());
				array = this.dictionary_0.Values.First<Mesh[]>();
			}
			for (int i = 0; i < this._main.Length; i++)
			{
				this._main[i].SkinnedMeshRenderer.sharedMesh = array[i];
				this._main[i].ApplySkin();
			}
		}

		// Token: 0x06009E30 RID: 40496 RVA: 0x004DCD00 File Offset: 0x004DAF00
		public override void OnSkin(Transform playerTransform, Transform meshTransform)
		{
			this.CompositeDisposable.BindState<string>(this.PlayerBody.BodyCustomizationId, new Action<string>(this.SetBodyHandler));
			Skin[] main = this._main;
			for (int i = 0; i < main.Length; i++)
			{
				main[i].ApplySkin();
			}
		}

		// Token: 0x06009E31 RID: 40497 RVA: 0x004DCD4C File Offset: 0x004DAF4C
		public override void Unskin()
		{
			Skin[] main = this._main;
			for (int i = 0; i < main.Length; i++)
			{
				main[i].Unskin();
			}
			base.Unskin();
		}

		// Token: 0x06009E32 RID: 40498 RVA: 0x001E112E File Offset: 0x001DF32E
		public override IEnumerable<Renderer> GetRenderers()
		{
			ArmBandView.Class1851 @class = new ArmBandView.Class1851(-2);
			@class.armBandView_0 = this;
			return @class;
		}

		// Token: 0x04008091 RID: 32913
		[SerializeField]
		private ArmBandView.MeshCustomizationIdPair[] _customizationIdPair = Array.Empty<ArmBandView.MeshCustomizationIdPair>();

		// Token: 0x04008092 RID: 32914
		private Dictionary<string, Mesh[]> dictionary_0;

		// Token: 0x04008093 RID: 32915
		[SerializeField]
		private Skin[] _main;

		// Token: 0x02002CF2 RID: 11506
		[Serializable]
		public class MeshCustomizationIdPair
		{
			// Token: 0x0400FC36 RID: 64566
			public string CustomizationId;

			// Token: 0x0400FC37 RID: 64567
			public Mesh[] Meshes;
		}

		// Token: 0x02002CF3 RID: 11507
		[CompilerGenerated]
		[Serializable]
		public class Class1850
		{
			// Token: 0x06013243 RID: 78403 RVA: 0x00247ED6 File Offset: 0x002460D6
			public string method_0(ArmBandView.MeshCustomizationIdPair p)
			{
				return p.CustomizationId;
			}

			// Token: 0x06013244 RID: 78404 RVA: 0x00247EDE File Offset: 0x002460DE
			public Mesh[] method_1(ArmBandView.MeshCustomizationIdPair p)
			{
				return p.Meshes;
			}

			// Token: 0x0400FC38 RID: 64568
			public static readonly ArmBandView.Class1850 class1850_0 = new ArmBandView.Class1850();

			// Token: 0x0400FC39 RID: 64569
			public static Func<ArmBandView.MeshCustomizationIdPair, string> func_0;

			// Token: 0x0400FC3A RID: 64570
			public static Func<ArmBandView.MeshCustomizationIdPair, Mesh[]> func_1;
		}
	}
}
