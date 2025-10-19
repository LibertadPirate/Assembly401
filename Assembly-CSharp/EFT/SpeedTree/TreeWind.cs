using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.SpeedTree
{
	// Token: 0x02001542 RID: 5442
	[ExecuteInEditMode]
	public class TreeWind : MonoBehaviour
	{
		// Token: 0x0600ACC8 RID: 44232 RVA: 0x00504B64 File Offset: 0x00502D64
		public void Init(MaterialPropertyBlock mpb)
		{
			this.materialPropertyBlock_0 = mpb;
			Tree component = base.GetComponent<Tree>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
				base.Invoke("SetParams", 0.5f);
				return;
			}
			this.SetParams();
		}

		// Token: 0x0600ACC9 RID: 44233 RVA: 0x00504BA8 File Offset: 0x00502DA8
		public void FillSettings()
		{
			this.settings = default(TreeWind.Settings);
			this.settings.BaseMinWindData = this.BaseMinWindData;
			this.settings.BaseMaxWindData = this.BaseMaxWindData;
			this.settings.MinWindData = this.MinWindData;
			this.settings.MaxWindData = this.MaxWindData;
		}

		// Token: 0x0600ACCA RID: 44234 RVA: 0x001EAD4C File Offset: 0x001E8F4C
		public void SetDrawMotionVectors(bool isEnable)
		{
			base.GetComponent<Renderer>().motionVectorGenerationMode = (isEnable ? MotionVectorGenerationMode.Object : MotionVectorGenerationMode.Camera);
		}

		// Token: 0x0600ACCB RID: 44235 RVA: 0x001EAD60 File Offset: 0x001E8F60
		[ContextMenu("SetParams")]
		public void SetParamsForce()
		{
			this.SetParams(TreeWind.CreateMaterialPropertyBlock(this.BaseMinWindData, this.BaseMaxWindData, this.MinWindData, this.MaxWindData, 0));
		}

		// Token: 0x0600ACCC RID: 44236 RVA: 0x001EAD86 File Offset: 0x001E8F86
		public void SetParams()
		{
			if (this.materialPropertyBlock_0 == null)
			{
				Debug.LogError("_mpb == null");
				this.SetParamsForce();
				return;
			}
			this.SetParams(this.materialPropertyBlock_0);
		}

		// Token: 0x0600ACCD RID: 44237 RVA: 0x00504C08 File Offset: 0x00502E08
		public void SetParams(MaterialPropertyBlock mpb)
		{
			Renderer renderer;
			if (base.TryGetComponent<Renderer>(out renderer))
			{
				renderer.SetPropertyBlock(mpb);
			}
		}

		// Token: 0x0600ACCE RID: 44238 RVA: 0x00504C28 File Offset: 0x00502E28
		public static MaterialPropertyBlock CreateMaterialPropertyBlock(TreeWind.BaseTreeData baseMinWindData, TreeWind.BaseTreeData baseMaxWindData, TreeWind.FactorTreeData minWindData, TreeWind.FactorTreeData maxWindData, int windId = 0)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetFloat(TreeWind.int_1, (baseMinWindData._ST_WindGlobal.magnitude > 0f) ? 1f : 0f);
			materialPropertyBlock.SetInt(TreeWind.int_0, windId);
			materialPropertyBlock.SetVector(TreeWind.int_2, baseMinWindData._ST_WindGlobal);
			materialPropertyBlock.SetVector(TreeWind.int_3, baseMinWindData._ST_WindBranch);
			materialPropertyBlock.SetVector(TreeWind.int_4, baseMinWindData._ST_WindBranchTwitch);
			materialPropertyBlock.SetVector(TreeWind.int_5, baseMinWindData._ST_WindBranchWhip);
			materialPropertyBlock.SetVector(TreeWind.int_6, baseMinWindData._ST_WindBranchAnchor);
			materialPropertyBlock.SetVector(TreeWind.int_7, baseMinWindData._ST_WindBranchAdherences);
			materialPropertyBlock.SetVector(TreeWind.int_8, baseMinWindData._ST_WindTurbulences);
			materialPropertyBlock.SetVector(TreeWind.int_9, baseMinWindData._ST_WindLeaf1Ripple);
			materialPropertyBlock.SetVector(TreeWind.int_10, baseMinWindData._ST_WindLeaf1Tumble);
			materialPropertyBlock.SetVector(TreeWind.int_11, baseMinWindData._ST_WindLeaf1Twitch);
			materialPropertyBlock.SetVector(TreeWind.int_12, baseMinWindData._ST_WindLeaf2Ripple);
			materialPropertyBlock.SetVector(TreeWind.int_13, baseMinWindData._ST_WindLeaf2Tumble);
			materialPropertyBlock.SetVector(TreeWind.int_14, baseMinWindData._ST_WindLeaf2Twitch);
			materialPropertyBlock.SetVector(TreeWind.int_15, baseMinWindData._ST_WindFrondRipple);
			materialPropertyBlock.SetVector(TreeWind.int_16, baseMaxWindData._ST_WindGlobal);
			materialPropertyBlock.SetVector(TreeWind.int_17, baseMaxWindData._ST_WindBranch);
			materialPropertyBlock.SetVector(TreeWind.int_18, baseMaxWindData._ST_WindBranchTwitch);
			materialPropertyBlock.SetVector(TreeWind.int_19, baseMaxWindData._ST_WindBranchWhip);
			materialPropertyBlock.SetVector(TreeWind.int_20, baseMaxWindData._ST_WindBranchAnchor);
			materialPropertyBlock.SetVector(TreeWind.int_21, baseMaxWindData._ST_WindBranchAdherences);
			materialPropertyBlock.SetVector(TreeWind.int_22, baseMaxWindData._ST_WindTurbulences);
			materialPropertyBlock.SetVector(TreeWind.int_23, baseMaxWindData._ST_WindLeaf1Ripple);
			materialPropertyBlock.SetVector(TreeWind.int_24, baseMaxWindData._ST_WindLeaf1Tumble);
			materialPropertyBlock.SetVector(TreeWind.int_25, baseMaxWindData._ST_WindLeaf1Twitch);
			materialPropertyBlock.SetVector(TreeWind.int_26, baseMaxWindData._ST_WindLeaf2Ripple);
			materialPropertyBlock.SetVector(TreeWind.int_27, baseMaxWindData._ST_WindLeaf2Tumble);
			materialPropertyBlock.SetVector(TreeWind.int_28, baseMaxWindData._ST_WindLeaf2Twitch);
			materialPropertyBlock.SetVector(TreeWind.int_29, baseMaxWindData._ST_WindFrondRipple);
			materialPropertyBlock.SetVector(TreeWind.int_30, maxWindData._ST_WindGlobal_B);
			materialPropertyBlock.SetVector(TreeWind.int_31, maxWindData._ST_WindBranch_B);
			materialPropertyBlock.SetVector(TreeWind.int_32, maxWindData._ST_WindLeaf1Ripple_B);
			materialPropertyBlock.SetVector(TreeWind.int_33, maxWindData._ST_WindLeaf1Tumble_B);
			materialPropertyBlock.SetVector(TreeWind.int_34, maxWindData._ST_WindLeaf1Twitch_B);
			materialPropertyBlock.SetVector(TreeWind.int_35, maxWindData._ST_WindLeaf2Ripple_B);
			materialPropertyBlock.SetVector(TreeWind.int_36, maxWindData._ST_WindLeaf2Tumble_B);
			materialPropertyBlock.SetVector(TreeWind.int_37, maxWindData._ST_WindLeaf2Twitch_B);
			materialPropertyBlock.SetVector(TreeWind.int_38, maxWindData._ST_WindFrondRipple_B);
			materialPropertyBlock.SetVector(TreeWind.int_39, minWindData._ST_WindGlobal_B);
			materialPropertyBlock.SetVector(TreeWind.int_40, minWindData._ST_WindBranch_B);
			materialPropertyBlock.SetVector(TreeWind.int_41, minWindData._ST_WindLeaf1Ripple_B);
			materialPropertyBlock.SetVector(TreeWind.int_42, minWindData._ST_WindLeaf1Tumble_B);
			materialPropertyBlock.SetVector(TreeWind.int_43, minWindData._ST_WindLeaf1Twitch_B);
			materialPropertyBlock.SetVector(TreeWind.int_44, minWindData._ST_WindLeaf2Ripple_B);
			materialPropertyBlock.SetVector(TreeWind.int_45, minWindData._ST_WindLeaf2Tumble_B);
			materialPropertyBlock.SetVector(TreeWind.int_46, minWindData._ST_WindLeaf2Twitch_B);
			materialPropertyBlock.SetVector(TreeWind.int_47, minWindData._ST_WindFrondRipple_B);
			return materialPropertyBlock;
		}

		// Token: 0x0600ACCF RID: 44239 RVA: 0x001EADAD File Offset: 0x001E8FAD
		[ContextMenu("Clear Wind")]
		public void SetClearWind()
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			this.SetParams(this.materialPropertyBlock_0);
		}

		// Token: 0x04008B03 RID: 35587
		public TreeWind.BaseTreeData BaseMinWindData;

		// Token: 0x04008B04 RID: 35588
		public TreeWind.BaseTreeData BaseMaxWindData;

		// Token: 0x04008B05 RID: 35589
		public TreeWind.FactorTreeData MinWindData;

		// Token: 0x04008B06 RID: 35590
		public TreeWind.FactorTreeData MaxWindData;

		// Token: 0x04008B07 RID: 35591
		[HideInInspector]
		public TreeWind.Settings settings;

		// Token: 0x04008B08 RID: 35592
		private MaterialPropertyBlock materialPropertyBlock_0;

		// Token: 0x04008B09 RID: 35593
		private static readonly int int_0 = Shader.PropertyToID("_WindId");

		// Token: 0x04008B0A RID: 35594
		private static readonly int int_1 = Shader.PropertyToID("_WindEnabled");

		// Token: 0x04008B0B RID: 35595
		private static readonly int int_2 = Shader.PropertyToID("_ST_WindGlobal");

		// Token: 0x04008B0C RID: 35596
		private static readonly int int_3 = Shader.PropertyToID("_ST_WindBranch");

		// Token: 0x04008B0D RID: 35597
		private static readonly int int_4 = Shader.PropertyToID("_ST_WindBranchTwitch");

		// Token: 0x04008B0E RID: 35598
		private static readonly int int_5 = Shader.PropertyToID("_ST_WindBranchWhip");

		// Token: 0x04008B0F RID: 35599
		private static readonly int int_6 = Shader.PropertyToID("_ST_WindBranchAnchor");

		// Token: 0x04008B10 RID: 35600
		private static readonly int int_7 = Shader.PropertyToID("_ST_WindBranchAdherences");

		// Token: 0x04008B11 RID: 35601
		private static readonly int int_8 = Shader.PropertyToID("_ST_WindTurbulences");

		// Token: 0x04008B12 RID: 35602
		private static readonly int int_9 = Shader.PropertyToID("_ST_WindLeaf1Ripple");

		// Token: 0x04008B13 RID: 35603
		private static readonly int int_10 = Shader.PropertyToID("_ST_WindLeaf1Tumble");

		// Token: 0x04008B14 RID: 35604
		private static readonly int int_11 = Shader.PropertyToID("_ST_WindLeaf1Twitch");

		// Token: 0x04008B15 RID: 35605
		private static readonly int int_12 = Shader.PropertyToID("_ST_WindLeaf2Ripple");

		// Token: 0x04008B16 RID: 35606
		private static readonly int int_13 = Shader.PropertyToID("_ST_WindLeaf2Tumble");

		// Token: 0x04008B17 RID: 35607
		private static readonly int int_14 = Shader.PropertyToID("_ST_WindLeaf2Twitch");

		// Token: 0x04008B18 RID: 35608
		private static readonly int int_15 = Shader.PropertyToID("_ST_WindFrondRipple");

		// Token: 0x04008B19 RID: 35609
		private static readonly int int_16 = Shader.PropertyToID("_ST_WindGlobal_A");

		// Token: 0x04008B1A RID: 35610
		private static readonly int int_17 = Shader.PropertyToID("_ST_WindBranch_A");

		// Token: 0x04008B1B RID: 35611
		private static readonly int int_18 = Shader.PropertyToID("_ST_WindBranchTwitch_A");

		// Token: 0x04008B1C RID: 35612
		private static readonly int int_19 = Shader.PropertyToID("_ST_WindBranchWhip_A");

		// Token: 0x04008B1D RID: 35613
		private static readonly int int_20 = Shader.PropertyToID("_ST_WindBranchAnchor_A");

		// Token: 0x04008B1E RID: 35614
		private static readonly int int_21 = Shader.PropertyToID("_ST_WindBranchAdherences_A");

		// Token: 0x04008B1F RID: 35615
		private static readonly int int_22 = Shader.PropertyToID("_ST_WindTurbulences_A");

		// Token: 0x04008B20 RID: 35616
		private static readonly int int_23 = Shader.PropertyToID("_ST_WindLeaf1Ripple_A");

		// Token: 0x04008B21 RID: 35617
		private static readonly int int_24 = Shader.PropertyToID("_ST_WindLeaf1Tumble_A");

		// Token: 0x04008B22 RID: 35618
		private static readonly int int_25 = Shader.PropertyToID("_ST_WindLeaf1Twitch_A");

		// Token: 0x04008B23 RID: 35619
		private static readonly int int_26 = Shader.PropertyToID("_ST_WindLeaf2Ripple_A");

		// Token: 0x04008B24 RID: 35620
		private static readonly int int_27 = Shader.PropertyToID("_ST_WindLeaf2Tumble_A");

		// Token: 0x04008B25 RID: 35621
		private static readonly int int_28 = Shader.PropertyToID("_ST_WindLeaf2Twitch_A");

		// Token: 0x04008B26 RID: 35622
		private static readonly int int_29 = Shader.PropertyToID("_ST_WindFrondRipple_A");

		// Token: 0x04008B27 RID: 35623
		private static readonly int int_30 = Shader.PropertyToID("_ST_WindGlobal_B");

		// Token: 0x04008B28 RID: 35624
		private static readonly int int_31 = Shader.PropertyToID("_ST_WindBranch_B");

		// Token: 0x04008B29 RID: 35625
		private static readonly int int_32 = Shader.PropertyToID("_ST_WindLeaf1Ripple_B");

		// Token: 0x04008B2A RID: 35626
		private static readonly int int_33 = Shader.PropertyToID("_ST_WindLeaf1Tumble_B");

		// Token: 0x04008B2B RID: 35627
		private static readonly int int_34 = Shader.PropertyToID("_ST_WindLeaf1Twitch_B");

		// Token: 0x04008B2C RID: 35628
		private static readonly int int_35 = Shader.PropertyToID("_ST_WindLeaf2Ripple_B");

		// Token: 0x04008B2D RID: 35629
		private static readonly int int_36 = Shader.PropertyToID("_ST_WindLeaf2Tumble_B");

		// Token: 0x04008B2E RID: 35630
		private static readonly int int_37 = Shader.PropertyToID("_ST_WindLeaf2Twitch_B");

		// Token: 0x04008B2F RID: 35631
		private static readonly int int_38 = Shader.PropertyToID("_ST_WindFrondRipple_B");

		// Token: 0x04008B30 RID: 35632
		private static readonly int int_39 = Shader.PropertyToID("_ST_WindGlobal_C");

		// Token: 0x04008B31 RID: 35633
		private static readonly int int_40 = Shader.PropertyToID("_ST_WindBranch_C");

		// Token: 0x04008B32 RID: 35634
		private static readonly int int_41 = Shader.PropertyToID("_ST_WindLeaf1Ripple_C");

		// Token: 0x04008B33 RID: 35635
		private static readonly int int_42 = Shader.PropertyToID("_ST_WindLeaf1Tumble_C");

		// Token: 0x04008B34 RID: 35636
		private static readonly int int_43 = Shader.PropertyToID("_ST_WindLeaf1Twitch_C");

		// Token: 0x04008B35 RID: 35637
		private static readonly int int_44 = Shader.PropertyToID("_ST_WindLeaf2Ripple_C");

		// Token: 0x04008B36 RID: 35638
		private static readonly int int_45 = Shader.PropertyToID("_ST_WindLeaf2Tumble_C");

		// Token: 0x04008B37 RID: 35639
		private static readonly int int_46 = Shader.PropertyToID("_ST_WindLeaf2Twitch_C");

		// Token: 0x04008B38 RID: 35640
		private static readonly int int_47 = Shader.PropertyToID("_ST_WindFrondRipple_C");

		// Token: 0x02002EDB RID: 11995
		[Serializable]
		public struct BaseTreeData
		{
			// Token: 0x0601377B RID: 79739 RVA: 0x006CB10C File Offset: 0x006C930C
			public bool Equals(TreeWind.BaseTreeData other)
			{
				return this._ST_WindGlobal.Equals(other._ST_WindGlobal) && this._ST_WindBranch.Equals(other._ST_WindBranch) && this._ST_WindBranchTwitch.Equals(other._ST_WindBranchTwitch) && this._ST_WindBranchWhip.Equals(other._ST_WindBranchWhip) && this._ST_WindBranchAnchor.Equals(other._ST_WindBranchAnchor) && this._ST_WindBranchAdherences.Equals(other._ST_WindBranchAdherences) && this._ST_WindTurbulences.Equals(other._ST_WindTurbulences) && this._ST_WindLeaf1Ripple.Equals(other._ST_WindLeaf1Ripple) && this._ST_WindLeaf1Tumble.Equals(other._ST_WindLeaf1Tumble) && this._ST_WindLeaf1Twitch.Equals(other._ST_WindLeaf1Twitch) && this._ST_WindLeaf2Ripple.Equals(other._ST_WindLeaf2Ripple) && this._ST_WindLeaf2Tumble.Equals(other._ST_WindLeaf2Tumble) && this._ST_WindLeaf2Twitch.Equals(other._ST_WindLeaf2Twitch) && this._ST_WindFrondRipple.Equals(other._ST_WindFrondRipple);
			}

			// Token: 0x0601377C RID: 79740 RVA: 0x006CB238 File Offset: 0x006C9438
			public override bool Equals(object obj)
			{
				if (obj is TreeWind.BaseTreeData)
				{
					TreeWind.BaseTreeData other = (TreeWind.BaseTreeData)obj;
					return this.Equals(other);
				}
				return false;
			}

			// Token: 0x0601377D RID: 79741 RVA: 0x006CB260 File Offset: 0x006C9460
			public override int GetHashCode()
			{
				return ((((((((((((this._ST_WindGlobal.GetHashCode() * 397 ^ this._ST_WindBranch.GetHashCode()) * 397 ^ this._ST_WindBranchTwitch.GetHashCode()) * 397 ^ this._ST_WindBranchWhip.GetHashCode()) * 397 ^ this._ST_WindBranchAnchor.GetHashCode()) * 397 ^ this._ST_WindBranchAdherences.GetHashCode()) * 397 ^ this._ST_WindTurbulences.GetHashCode()) * 397 ^ this._ST_WindLeaf1Ripple.GetHashCode()) * 397 ^ this._ST_WindLeaf1Tumble.GetHashCode()) * 397 ^ this._ST_WindLeaf1Twitch.GetHashCode()) * 397 ^ this._ST_WindLeaf2Ripple.GetHashCode()) * 397 ^ this._ST_WindLeaf2Tumble.GetHashCode()) * 397 ^ this._ST_WindLeaf2Twitch.GetHashCode()) * 397 ^ this._ST_WindFrondRipple.GetHashCode();
			}

			// Token: 0x0401035A RID: 66394
			public Vector4 _ST_WindGlobal;

			// Token: 0x0401035B RID: 66395
			public Vector4 _ST_WindBranch;

			// Token: 0x0401035C RID: 66396
			public Vector4 _ST_WindBranchTwitch;

			// Token: 0x0401035D RID: 66397
			public Vector4 _ST_WindBranchWhip;

			// Token: 0x0401035E RID: 66398
			public Vector4 _ST_WindBranchAnchor;

			// Token: 0x0401035F RID: 66399
			public Vector4 _ST_WindBranchAdherences;

			// Token: 0x04010360 RID: 66400
			public Vector4 _ST_WindTurbulences;

			// Token: 0x04010361 RID: 66401
			public Vector4 _ST_WindLeaf1Ripple;

			// Token: 0x04010362 RID: 66402
			public Vector4 _ST_WindLeaf1Tumble;

			// Token: 0x04010363 RID: 66403
			public Vector4 _ST_WindLeaf1Twitch;

			// Token: 0x04010364 RID: 66404
			public Vector4 _ST_WindLeaf2Ripple;

			// Token: 0x04010365 RID: 66405
			public Vector4 _ST_WindLeaf2Tumble;

			// Token: 0x04010366 RID: 66406
			public Vector4 _ST_WindLeaf2Twitch;

			// Token: 0x04010367 RID: 66407
			public Vector4 _ST_WindFrondRipple;
		}

		// Token: 0x02002EDC RID: 11996
		[Serializable]
		public struct FactorTreeData
		{
			// Token: 0x0601377E RID: 79742 RVA: 0x006CB3B8 File Offset: 0x006C95B8
			public bool Equals(TreeWind.FactorTreeData other)
			{
				return this._ST_WindGlobal_B.Equals(other._ST_WindGlobal_B) && this._ST_WindBranch_B.Equals(other._ST_WindBranch_B) && this._ST_WindLeaf1Ripple_B.Equals(other._ST_WindLeaf1Ripple_B) && this._ST_WindLeaf1Tumble_B.Equals(other._ST_WindLeaf1Tumble_B) && this._ST_WindLeaf1Twitch_B.Equals(other._ST_WindLeaf1Twitch_B) && this._ST_WindLeaf2Ripple_B.Equals(other._ST_WindLeaf2Ripple_B) && this._ST_WindLeaf2Tumble_B.Equals(other._ST_WindLeaf2Tumble_B) && this._ST_WindLeaf2Twitch_B.Equals(other._ST_WindLeaf2Twitch_B) && this._ST_WindFrondRipple_B.Equals(other._ST_WindFrondRipple_B);
			}

			// Token: 0x0601377F RID: 79743 RVA: 0x006CB478 File Offset: 0x006C9678
			public override bool Equals(object obj)
			{
				if (obj is TreeWind.FactorTreeData)
				{
					TreeWind.FactorTreeData other = (TreeWind.FactorTreeData)obj;
					return this.Equals(other);
				}
				return false;
			}

			// Token: 0x06013780 RID: 79744 RVA: 0x006CB4A0 File Offset: 0x006C96A0
			public override int GetHashCode()
			{
				return (((((((this._ST_WindGlobal_B.GetHashCode() * 397 ^ this._ST_WindBranch_B.GetHashCode()) * 397 ^ this._ST_WindLeaf1Ripple_B.GetHashCode()) * 397 ^ this._ST_WindLeaf1Tumble_B.GetHashCode()) * 397 ^ this._ST_WindLeaf1Twitch_B.GetHashCode()) * 397 ^ this._ST_WindLeaf2Ripple_B.GetHashCode()) * 397 ^ this._ST_WindLeaf2Tumble_B.GetHashCode()) * 397 ^ this._ST_WindLeaf2Twitch_B.GetHashCode()) * 397 ^ this._ST_WindFrondRipple_B.GetHashCode();
			}

			// Token: 0x04010368 RID: 66408
			public Vector4 _ST_WindGlobal_B;

			// Token: 0x04010369 RID: 66409
			public Vector4 _ST_WindBranch_B;

			// Token: 0x0401036A RID: 66410
			public Vector4 _ST_WindLeaf1Ripple_B;

			// Token: 0x0401036B RID: 66411
			public Vector4 _ST_WindLeaf1Tumble_B;

			// Token: 0x0401036C RID: 66412
			public Vector4 _ST_WindLeaf1Twitch_B;

			// Token: 0x0401036D RID: 66413
			public Vector4 _ST_WindLeaf2Ripple_B;

			// Token: 0x0401036E RID: 66414
			public Vector4 _ST_WindLeaf2Tumble_B;

			// Token: 0x0401036F RID: 66415
			public Vector4 _ST_WindLeaf2Twitch_B;

			// Token: 0x04010370 RID: 66416
			public Vector4 _ST_WindFrondRipple_B;
		}

		// Token: 0x02002EDD RID: 11997
		[Serializable]
		public struct Settings
		{
			// Token: 0x170030C5 RID: 12485
			// (get) Token: 0x06013781 RID: 79745 RVA: 0x0024B6C9 File Offset: 0x002498C9
			public static IEqualityComparer<TreeWind.Settings> SettingsComparer { get; } = new TreeWind.Settings.Class2093();

			// Token: 0x04010372 RID: 66418
			public TreeWind.BaseTreeData BaseMinWindData;

			// Token: 0x04010373 RID: 66419
			public TreeWind.BaseTreeData BaseMaxWindData;

			// Token: 0x04010374 RID: 66420
			public TreeWind.FactorTreeData MinWindData;

			// Token: 0x04010375 RID: 66421
			public TreeWind.FactorTreeData MaxWindData;

			// Token: 0x02003A89 RID: 14985
			public class Class2093 : IEqualityComparer<TreeWind.Settings>
			{
				// Token: 0x060160F3 RID: 90355 RVA: 0x00737ED4 File Offset: 0x007360D4
				public bool Equals(TreeWind.Settings x, TreeWind.Settings y)
				{
					return x.BaseMinWindData.Equals(y.BaseMinWindData) && x.BaseMaxWindData.Equals(y.BaseMaxWindData) && x.MinWindData.Equals(y.MinWindData) && x.MaxWindData.Equals(y.MaxWindData);
				}

				// Token: 0x060160F4 RID: 90356 RVA: 0x00737F34 File Offset: 0x00736134
				public int GetHashCode(TreeWind.Settings obj)
				{
					return ((obj.BaseMinWindData.GetHashCode() * 397 ^ obj.BaseMaxWindData.GetHashCode()) * 397 ^ obj.MinWindData.GetHashCode()) * 397 ^ obj.MaxWindData.GetHashCode();
				}
			}
		}
	}
}
